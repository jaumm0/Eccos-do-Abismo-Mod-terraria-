using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Selo do Vazio — pilar-selo invocado pelo Guardião Esquecido.
	///
	/// Dois modos (ai[0]):
	///   • SealModeShield — mecânica dos 75%: cai do céu, FINCA no chão
	///     e canaliza arcos de energia até o cristal do corpo. Enquanto
	///     existir um, o boss fica INVULNERÁVEL (o corpo lê a contagem
	///     via GuardiaoEsquecido.CountShieldSeals). O jogador precisa
	///     destruir todos — cada um quebra com estouro roxo, som e o
	///     texto com o restante; o último dispara o quebra-escudo.
	///   • SealModeRain — Chuva de Selos (fase 2): cai rápido e só é
	///     hostil enquanto cai (evitar "parede de dano parada"); depois
	///     fica plantado como obstáculo destrutível e some sozinho.
	///
	/// ai[0] = modo · ai[1] = whoAmI do corpo-pai.
	/// localAI[0] = fincado (0 caindo / 1 fincado) · localAI[1] = timer local.
	/// </summary>
	public class SeloVazio : ModNPC
	{
		public const float SealModeShield = 0f;
		public const float SealModeRain = 1f;

		private const float FallSpeed = 9f;
		private const int RainLifetime = 800;  // chuva: dissolve sozinho depois disso
		private const int FallFailsafe = 480;  // chão não encontrado: finca mesmo assim

		private ref float Mode => ref NPC.ai[0];
		private ref float ParentIndex => ref NPC.ai[1];
		private ref float Cravado => ref NPC.localAI[0];
		private ref float Timer => ref NPC.localAI[1];

		/// <summary>Quantidade de selos-escudo de um dado boss ainda de pé.</summary>
		public static int CountShieldSeals(int parentIndex) {
			int count = 0;
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC n = Main.npc[i];
				if (n.active && n.type == ModContent.NPCType<SeloVazio>()
					&& n.ai[0] == SealModeShield && n.ai[1] == parentIndex)
					count++;
			}
			return count;
		}

		public override void SetStaticDefaults() {
			// SeloVazio.png: 24x72, frame único (1x redimensionado do 48x144 do PixelLab).
			Main.npcFrameCount[Type] = 1;

			// Parte do boss: não aparece no bestiário como criatura própria.
			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPCID.Sets.ImmuneToAllBuffs[Type] = true;
		}

		public override void SetDefaults() {
			NPC.width = 24;
			NPC.height = 66;
			NPC.scale = 1.5f; // visuals 36x108; hitbox menor = alvo justo
			NPC.aiStyle = -1;

			NPC.damage = 0; // setado por modo/tick no AI (hostil só caindo na chuva)
			NPC.defense = 10;
			NPC.lifeMax = 100; // o spawner sobrescreve: ShieldSealLife / RainSealLife
			NPC.knockBackResist = 0f;

			NPC.noGravity = true;   // queda controlada no AI
			NPC.noTileCollide = true; // finca na posição do GroundYUnder
			NPC.npcSlots = 0f;
			NPC.value = 0;
			NPC.immortal = false;
			NPC.HitSound = SoundID.NPCHit41;  // pedra oca
			NPC.DeathSound = SoundID.NPCDeath43; // estilhaço
		}

		public override void AI() {
			NPC.velocity = Vector2.Zero;
			Timer++;

			int p = (int)ParentIndex;
			bool parentValid = p >= 0 && p < Main.maxNPCs && Main.npc[p].active
				&& Main.npc[p].type == ModContent.NPCType<GuardiaoEsquecido>();

			// ---- Regras por modo -------------------------------------------
			if (Mode == SealModeShield) {
				// O boss saiu da mecânica (quebra de escudo / morto): o selo se desdobra.
				if (!parentValid || parentValid && Main.npc[p].ai[0] != GuardiaoEsquecido.StateSeals) {
					Dissolve(true);
					return;
				}
				NPC.damage = 0; // nunca fere o jogador (regra 7: sem dano na fase dos selos)
			}
			else {
				// Chuva: hostil somente na queda (parede de dano parada é injusta).
				NPC.damage = Cravado == 0f ? GuardiaoEsquecido.RainSealDamage : 0;
				if (Timer > RainLifetime) {
					Dissolve(false);
					return;
				}
			}

			// ---- Queda → fincada -------------------------------------------
			if (Cravado == 0f) {
				NPC.Center += new Vector2(0f, FallSpeed);

				// Chão detectado pelo corpo (80 tiles; falha = finca no failsafe).
				float groundY = GuardiaoEsquecido.GroundYUnder(NPC.Bottom);
				bool hitGround = groundY > 0f && NPC.Bottom.Y >= groundY - 4f;

				if (hitGround || Timer > FallFailsafe) {
					Cravado = 1f;
					Timer = 0f;
					// Impacto de pouso: poeira + leve tremor + rachado.
					Fx.Shake(2f);
					if (Main.netMode != NetmodeID.Server) {
						Fx.Ring(new Vector2(NPC.Center.X, NPC.Bottom.Y), 22f, 8,
							DustID.PurpleCrystalShard, 1.5f);
						SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
					}
				}

				// Rastro de queda (cliente) + telegraph do ponto de pouso.
				if (Main.netMode != NetmodeID.Server) {
					if (Main.rand.NextBool(2) && Mode == SealModeRain) {
						Dust d = Dust.NewDustPerfect(NPC.Center + new Vector2(0f, NPC.height * 0.4f),
							DustID.PurpleCrystalShard, new Vector2(0f, -1.5f), 120, default, 1.2f);
						d.noGravity = true;
					}
					if (Main.GameUpdateCount % 6 > 0)
						return;
					float landY = groundY > 0f ? groundY : NPC.Bottom.Y + 200f;
					for (int i = 0; i < 3; i++) {
						Dust d = Dust.NewDustPerfect(new Vector2(
							NPC.Center.X + Main.rand.NextFloat(-16f, 16f), landY),
							DustID.Shadowflame, Vector2.Zero, 130, default, 1f);
						d.noGravity = true;
					}
				}
			}
			// ---- Fincada ----------------------------------------------------
			else {
				if (Mode == SealModeShield) {
					// Arcos de energia selo→cristal: o sinal visual de que o
					// selo mantém o boss invulnerável (jogador lê a regra).
					if (parentValid && Main.netMode != NetmodeID.Server && Timer % 3f < 1f) {
						NPC seloPai = Main.npc[p];
						Vector2 destino = seloPai.Center + new Vector2(0f, -8f * seloPai.scale);
						Vector2 origem = NPC.Center + new Vector2(0f, -NPC.height * NPC.scale * 0.45f);
						Vector2 mid = Vector2.Lerp(origem, destino, 0.5f) + new Vector2(0f, -40f); // arco para cima
						for (int i = 0; i <= 6; i++) {
							float t = i / 6f;
							Vector2 a = Vector2.Lerp(Vector2.Lerp(origem, mid, t), Vector2.Lerp(mid, destino, t), t);
							Dust d = Dust.NewDustPerfect(a, DustID.PurpleCrystalShard,
								Main.rand.NextVector2Circular(0.4f, 0.4f), 160, default, 0.9f);
							d.noGravity = true;
						}
					}
					Lighting.AddLight(NPC.Center, 0.55f * NPC.life / NPC.lifeMax, 0.15f * NPC.life / NPC.lifeMax, 0.85f * NPC.life / NPC.lifeMax);
				}
				else if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(20)) {
					Dust d = Dust.NewDustPerfect(NPC.Top, DustID.Shadowflame, new Vector2(0f, -0.6f), 150, default, 0.9f);
					d.noGravity = true;
				}
			}
		}

		public override void OnKill() {
			// Estouro roxo + som pequeno; escudo informa quantos restam.
			Fx.Burst(NPC.Center, 30f, 14, DustID.PurpleCrystalShard, 3.5f);
			Fx.Ring(NPC.Center, 36f, 10, DustID.Shadowflame, 2f);
			Fx.Shake(2.5f);
			SoundEngine.PlaySound(SoundID.NPCDeath43, NPC.Center);

			if (Mode == SealModeShield) {
				// Conta os OUTROS selos-escudo do mesmo pai ainda de pé.
				int restantes = 0;
				for (int i = 0; i < Main.maxNPCs; i++) {
					NPC n = Main.npc[i];
					if (n.active && i != NPC.whoAmI && n.type == Type
						&& n.ai[0] == SealModeShield && n.ai[1] == ParentIndex)
						restantes++;
				}
				if (restantes > 0) {
					string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.GuardiaoSealsLeft", restantes);
					CombatText.NewText(NPC.Hitbox, new Color(190, 130, 250), text, dramatic: false);
				}
			}
		}

		private void Dissolve(bool escudo) {
			// Sair de cena sem dropar loot: poeira roxa + som pequeno.
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame,
					Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-2f, 0f), 120, default, 1f);
			}
			if (escudo)
				SoundEngine.PlaySound(SoundID.NPCDeath43, NPC.Center);
			NPC.active = false;
			NPC.netUpdate = true;
		}
	}
}