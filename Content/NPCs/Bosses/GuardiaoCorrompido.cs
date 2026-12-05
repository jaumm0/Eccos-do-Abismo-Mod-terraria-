using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.NPCs;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.Accessories;
using EcosDoAbismo.Content.Items.BossItems;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles.Hostile;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Guardião Corrompido — MINI-CHEFE do Núcleo do Abismo (MOD_ROADMAP §6.1).
	///
	/// É o próprio Guardião Esquecido depois que o Vazio comeu a ressonância dele:
	/// a mesma silhueta, a pedra drenada para violeta-frio, a aregalia de ouro
	/// virou CRISTAL CIANO e o losango do peito queima MAGENTA (ver
	/// tools/recolor_minibosses.py — arte recolorida, nada redesenhado).
	///
	/// Por isso o kit de golpes é o do irmão maior, em escala menor:
	///   • RONDA  — paira fora de alcance e encara (nunca cola no jogador).
	///   • RAJADA — o núcleo acende e dispara um leque de estilhaços ressonantes.
	///   • ESMAGAMENTO — sobe, marca a coluna do jogador e desce; no impacto
	///     erupciona Espinhos do Vazio no chão (o espinho avisa antes de furar).
	///
	/// FOME (< 45% de vida): mais rápido, leque maior, mais espinhos. Não é um
	/// estado novo — é um multiplicador —, então a luta não muda de forma, só
	/// aperta.
	///
	/// NÃO tem item de invocação: ele é um encontro NATURAL do fundo do Abismo,
	/// e só aparece depois que o Guardião vivo caiu (a corrupção se muda para o
	/// Núcleo vazio). Sem um dos dois presentes, nada acontece — leia
	/// <see cref="SpawnChance"/>.
	/// </summary>
	public class GuardiaoCorrompido : BossTemplate
	{
		// ---- Estados (BState = ai[0]) ------------------------------------------
		private const float StateWatch = 0f;   // ronda: paira e encara
		private const float StateVolley = 1f;  // rajada do núcleo
		private const float StateRise = 2f;    // sobe para o esmagamento
		private const float StateSlam = 3f;    // desce em coluna

		/// <summary>Vida abaixo da qual a fome acelera tudo.</summary>
		private const float HungerLifeRatio = 0.45f;

		/// <summary>Quanto tempo o núcleo carrega antes de largar o leque.</summary>
		private const int ChargeTicks = 34;

		/// <summary>Profundidade mínima do Núcleo do Abismo (85% do mundo).</summary>
		private const float NucleoDepthRatio = 0.85f;

		private bool Hungry => NPC.life < NPC.lifeMax * HungerLifeRatio;

		private static Asset<Texture2D> _tex;

		/// <summary>X marcado no início do mergulho: a coluna desce ALI.</summary>
		private ref float DiveX => ref NPC.localAI[0];

		/// <summary>0..1 — o quanto o núcleo está aceso (usado no desenho).</summary>
		private ref float CoreGlow => ref NPC.localAI[1];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1; // sprite único; o corpo é desenhado no PreDraw
			_tex = ModContent.Request<Texture2D>(
				"EcosDoAbismo/Content/NPCs/Bosses/GuardiaoCorrompido",
				AssetRequestMode.ImmediateLoad);

			NPCID.Sets.NPCBestiaryDrawModifiers modifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				PortraitScale = 0.7f,
				PortraitPositionXOverride = 0,
				PortraitPositionYOverride = 0
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, modifiers);

			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 90;
			NPC.height = 120;
			NPC.scale = 1.35f;  // visual ~148x189: menor que o Guardião (2.2x), maior que um inimigo
			NPC.aiStyle = -1;   // IA própria (BossTemplate)

			NPC.damage = 34;
			NPC.defense = 16;
			NPC.lifeMax = 4200;
			NPC.knockBackResist = 0f;

			NPC.boss = true;
			NPC.npcSlots = 3f;
			NPC.noGravity = true;    // paira; o mergulho é velocidade posta na mão
			NPC.noTileCollide = false;

			NPC.HitSound = SoundID.NPCHit41;   // pedra oca: o mesmo material do irmão
			NPC.DeathSound = SoundID.NPCDeath43;
			NPC.value = Item.buyPrice(gold: 4);

			// Música de chefe "menor": o Colosso e o Guardião usam Boss2.
			Music = MusicID.Boss1;
		}

		/// <summary>Encontro natural do Núcleo: raro, um por vez, pós-Guilherme vivo.</summary>
		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			// A corrupção só se muda para o Núcleo depois que o Guardião caiu.
			if (!DownedBossSystem.downedGuardiao)
				return 0f;

			if (!spawnInfo.Player.GetModPlayer<AbyssPlayer>().ZoneAbyss)
				return 0f;

			// Só no NÚCLEO (85%+ da altura do mundo) — a casa do Guardião vivo.
			if (spawnInfo.SpawnTileY < Main.maxTilesY * NucleoDepthRatio)
				return 0f;

			// Um por vez: o Núcleo não comporta dois.
			if (NPC.AnyNPCs(Type))
				return 0f;

			// Derrotado, ele continua voltando — mas mais devagar (a ressonância
			// se esgota). Assim o mini-chefe segue refarmável sem virar praga.
			return DownedBossSystem.downedGuardiaoCorrompido ? 0.03f : 0.07f;
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: false);
			Player player = Main.player[NPC.target];

			if (TryRetreatWhenTargetDead(player))
				return;

			// Despawn de distância: se o jogador fugir de vez, a criatura volta a
			// dormir. Sem isto um encontro NATURAL despawnaria sozinho em 5s
			// (timeLeft padrão) e o mini-chefe evaporaria no meio da luta.
			float dist = Vector2.Distance(NPC.Center, player.Center);
			if (dist > 3200f)
				NPC.timeLeft = 10;
			else if (NPC.timeLeft < 1800)
				NPC.timeLeft = 1800;

			BTimer++;

			switch (BState) {
				case StateWatch: Watch(player); break;
				case StateVolley: Volley(player); break;
				case StateRise: Rise(player); break;
				case StateSlam: Slam(); break;
			}

			// O núcleo nunca apaga: é a fome do Vazio. Acende mais na carga e na fome.
			if (Main.netMode != NetmodeID.Server) {
				float forca = (Hungry ? 0.7f : 0.45f) + CoreGlow * 0.5f;
				Lighting.AddLight(CoreWorld, 0.85f * forca, 0.16f * forca, 0.42f * forca);
			}
		}

		// ---- RONDA ---------------------------------------------------------------
		private void Watch(Player player) {
			CoreGlow = MathHelper.Lerp(CoreGlow, Hungry ? 0.35f : 0.15f, 0.05f);

			float velocidade = Hungry ? 1.35f : 1f;

			// Posição de guarda: acima e AO LADO — o mini-chefe não cola no jogador
			// (o contato machuca; colar vira dano grátis sem leitura).
			float lado = player.Center.X < NPC.Center.X ? 1f : -1f;
			Vector2 alvo = player.Center + new Vector2(240f * lado, -110f);
			Vector2 direcao = alvo - NPC.Center;

			Vector2 desejada = direcao.SafeNormalize(Vector2.Zero)
				* MathHelper.Min(direcao.Length() * 0.06f, 5.2f * velocidade);
			NPC.velocity = Vector2.Lerp(NPC.velocity, desejada, 0.08f);

			// Respiração: o corpo flutua de leve.
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.05f + NPC.whoAmI) * 0.05f;

			// Rondou o bastante: escolhe o próximo golpe (alternado, nunca o mesmo duas vezes).
			if (BTimer > 100f) {
				BCounter++;
				ChangeState((int)BCounter % 2 == 0 ? StateVolley : StateRise);
			}
		}

		// ---- RAJADA -------------------------------------------------------------
		private void Volley(Player player) {
			// Carga: o núcleo acende e a poeira converge — o tiro é anunciado.
			if (BTimer < ChargeTicks) {
				CoreGlow = MathHelper.Lerp(CoreGlow, 1f, 0.12f);
				NPC.velocity *= 0.9f;

				if (BTimer % 4f < 2f)
					Fx.Ring(CoreWorld, 26f + CoreGlow * 22f, 6, DustID.BlueCrystalShard, 1.4f);
				return;
			}

			if (BTimer == ChargeTicks) {
				NPC.velocity = Vector2.Zero;

				int tiros = Hungry ? 5 : 3;
				Vector2 origem = CoreWorld;
				Vector2 mira = (player.Center - origem).SafeNormalize(Vector2.UnitX);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < tiros; i++) {
						float spread = (i - (tiros - 1) / 2f) * 0.22f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), origem,
							mira.RotatedBy(spread) * 8.2f,
							ModContent.ProjectileType<EstilhacoRessonante>(),
							22, 1f, Main.myPlayer);
					}
				}

				SoundEngine.PlaySound(SoundID.Item72 with { Pitch = 0.1f }, origem);
				Fx.Burst(origem, 34f, 12, DustID.BlueCrystalShard, 3.2f);
				CoreGlow = 1f;
			}

			CoreGlow = MathHelper.Lerp(CoreGlow, 0.15f, 0.06f);
			NPC.velocity *= 0.94f;

			GuardStall(StateWatch, ChargeTicks + 30);
		}

		// ---- SOBE PARA O ESMAGAMENTO --------------------------------------------
		private void Rise(Player player) {
			CoreGlow = MathHelper.Lerp(CoreGlow, 0.6f, 0.08f);

			Vector2 alvo = new Vector2(player.Center.X, player.Center.Y - 340f);
			Vector2 direcao = alvo - NPC.Center;
			Vector2 desejada = direcao.SafeNormalize(Vector2.Zero)
				* MathHelper.Min(direcao.Length() * 0.08f, 9f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, desejada, 0.14f);

			// Telegraph contínuo, mas espaçado: um anel por tick seria chuva de dust.
			if (BTimer % 5f < 2f)
				TelegraphCharge(DustID.PurpleCrystalShard, 14, 76f);

			if (BTimer > 55f) {
				DiveX = player.Center.X;   // a coluna desce ALI, não atrás do jogador
				NPC.velocity = new Vector2(0f, 22f);
				SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.3f, Volume = 0.8f }, NPC.Center);
				ChangeState(StateSlam);
			}
		}

		// ---- ESMAGAMENTO --------------------------------------------------------
		private void Slam() {
			CoreGlow = MathHelper.Lerp(CoreGlow, 0.9f, 0.1f);

			// Ajusta o X devagar em direção à marca (a coluna é honesta, mas
			// persegue um pouco para não ser trivial andar de lado).
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, (DiveX - NPC.Center.X) * 0.05f, 0.3f);
			if (NPC.velocity.Y < 22f)
				NPC.velocity.Y = 22f;

			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(
					NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.5f, NPC.height * 0.4f),
					DustID.PurpleCrystalShard, new Vector2(0f, -2f), 120, default, 1.2f);
				d.noGravity = true;
			}

			float groundY = GuardiaoEsquecido.GroundYUnder(NPC.Bottom);
			bool noChao = groundY > 0f && NPC.Bottom.Y >= groundY - 4f;

			if (noChao || BTimer > 90f) {
				Impacto();
				ChangeState(StateWatch);
			}
		}

		/// <summary>Pouso do esmagamento: tremor, estouro e o leque de espinhos.</summary>
		private void Impacto() {
			NPC.velocity = Vector2.Zero;

			Vector2 basePouso = new Vector2(NPC.Center.X, NPC.Bottom.Y);
			Fx.Shake(6f);
			Fx.Burst(basePouso, 74f, 22, DustID.Stone, 5f);
			Fx.Ring(basePouso, 56f, 16, DustID.PurpleCrystalShard, 2.5f);
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.2f }, NPC.Center);

			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			// Espinhos do Vazio: cada um ACENDE antes de erupcionar, então o leque
			// é lido pelo jogador e não é dano surpresa.
			int espinhos = Hungry ? 7 : 5;
			for (int i = 0; i < espinhos; i++) {
				float dx = (i - (espinhos - 1) / 2f) * 74f;
				float x = NPC.Center.X + dx;
				float gy = GuardiaoEsquecido.GroundYUnder(new Vector2(x, NPC.Center.Y));
				if (gy <= 0f)
					continue;   // sem chão aqui: melhor não espinhar o vazio

				Projectile.NewProjectile(NPC.GetSource_FromAI(),
					new Vector2(x, gy - 24f), Vector2.Zero,
					ModContent.ProjectileType<EspinhoDoVazio>(), 26, 1f, Main.myPlayer);
			}
		}

		// ---- Desenho -------------------------------------------------------------
		/// <summary>O losango do peito no espaço do sprite 110x140.</summary>
		private static readonly Vector2 NucleoLocal = new Vector2(56f, 77f);

		/// <summary>O losango do peito, recortado do próprio sprite (fonte do bloom).</summary>
		private static readonly Rectangle FonteNucleo = new Rectangle(39, 61, 34, 32);

		/// <summary>O núcleo no espaço do mundo (centro do sprite → centro do NPC).</summary>
		private Vector2 CoreWorld {
			get {
				Vector2 offset = (NucleoLocal - _tex.Value.Size() * 0.5f) * NPC.scale;
				return NPC.Center + offset;
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			Texture2D tex = _tex.Value;
			Vector2 pos = NPC.Center - screenPos;

			// Bloom do núcleo: desenhamos os PIXELS DA PRÓPRIA GEMA esticados e
			// tingidos de magenta atrás do corpo. É o telegraph do leque — o
			// jogador vê o peito acender antes de levar, sem precisar de textura
			// nova (o brilho nasce do que já está no sprite).
			if (CoreGlow > 0.02f) {
				float pulso = 1f + 0.1f * (float)System.Math.Sin(Main.GameUpdateCount * 0.5f);
				Vector2 origem = new Vector2(FonteNucleo.Width * 0.5f, FonteNucleo.Height * 0.5f);
				Vector2 noMundo = NPC.Center - screenPos
					+ (NucleoLocal - tex.Size() * 0.5f) * NPC.scale;

				Color cor = new Color(255, 120, 190) * (0.4f * CoreGlow);
				spriteBatch.Draw(tex, noMundo, FonteNucleo, cor, 0f, origem,
					NPC.scale * 3.4f * pulso, SpriteEffects.None, 0f);
			}

			spriteBatch.Draw(tex, pos, null, drawColor, 0f, tex.Size() * 0.5f,
				NPC.scale, SpriteEffects.None, 0f);
			return false;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int pedra = NPC.life > 0 ? 4 : 24;
			int cristal = NPC.life > 0 ? 3 : 18;

			for (int i = 0; i < pedra; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone,
					hit.HitDirection * 2f, Main.rand.NextFloat(-2f, 2f), 0, default, 1.4f);
			}
			for (int i = 0; i < cristal; i++) {
				Dust d = Dust.NewDustPerfect(
					NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)),
					DustID.BlueCrystalShard,
					new Vector2(hit.HitDirection, Main.rand.NextFloat(-1.5f, 0.5f)), 120, default, 1.2f);
				d.noGravity = true;
			}
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			// Mini-chefe: menos material que o irmão maior (8 a 14 contra 15 a 25).
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 8, 14));

			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDoCorrompido>()));

			// O coração que ele largou: 1 em 5.
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CoracaoDoVazio>(), 5));
		}

		public override void OnKill() {
			DownedBossSystem.downedGuardiaoCorrompido = true;

			string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.GuardiaoCorrompidoDowned");
			var color = Palette.BossDowned;

			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
			else
				Main.NewText(text, color);
		}
	}
}
