using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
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
	/// BUDA CELESTIAL — a serenidade que julga. Uma entidade divina de ouro,
	/// sentada sobre um lótus, de múltiplos braços e halo-mandala. Ele não se
	/// irrita: ILUMINA. Fase 1 (Iluminação) ensina os padrões; na metade da fé
	/// ele DESPERTA (Fase 2 — Multiplicação, Chuva de Luz, Mãos); no fim,
	/// o Despertar Celestial abre o Círculo da Purificação (Fase 3).
	///
	/// Ficha (referência): Vida 60.000 · Dano 80 · Defesa 40 · 3 fases.
	/// Recompensas: Fragmento da Iluminação, Amuleto da Compaixão,
	/// Alma do Buda Celestial.
	///
	/// Linguagem de telegraph (regra da spec): luz convergindo + pulso dourado
	/// antes de cada golpe; a INTENSIDADE do halo anuncia o ataque.
	///
	/// Máquina de estados (NPC.ai[0]) — FASE 1:
	///   Esferas da Iluminação · Raio da Sabedoria · Mandala Giratória.
	/// TRANSFORM (60%): o Despertar — cinemática e Fase 2.
	/// FASE 2: Multiplicação (cópias espirituais) · Chuva de Luz ·
	///   Mãos da Iluminação (mais Esferas e Raio no rodízio).
	/// TRANSFORM (25%): Despertar Celestial — Fase 3.
	/// FASE 3: tudo, mais rápido, + Círculo da Purificação.
	/// </summary>
	[AutoloadBossHead]
	public class BudaCelestial : ModNPC
	{
		private const float Phase2LifeRatio = 0.6f;  // DESPERTAR → Fase 2
		private const float Phase3LifeRatio = 0.25f; // Despertar Celestial → Fase 3

		// Transformações: duração e o tick em que o visual vira (cinemática).
		private const float TransformDuration = 300f;
		private const float TransformVisualSwap = 220f;

		/// <summary>
		/// Multiplicador global de ritmo: cada fase acelera ~12% — dificuldade
		/// vem dos PADRÕES e do ritmo, nunca de dano (regra da spec).
		/// </summary>
		private float SpeedMult {
			get {
				if (NPC.life < NPC.lifeMax * Phase3LifeRatio)
					return 1.35f;
				if (NPC.life < NPC.lifeMax * Phase2LifeRatio)
					return 1.18f;
				return 1f;
			}
		}

		// Estados da máquina de ataques (NPC.ai[0]).
		private const float StateChase = 0f;          // pairar + escolher próximo ataque
		private const float StateEsferas = 1f;        // Esferas da Iluminação
		private const float StateRaio = 2f;           // Raio da Sabedoria
		private const float StateMandala = 3f;        // Mandala Giratória
		private const float StateTransform2 = 4f;     // cerimônia do Despertar (60%)
		private const float StateMultiplicacao = 5f;  // cópias espirituais
		private const float StateChuva = 6f;          // Chuva de Luz
		private const float StateMaos = 7f;           // Mãos da Iluminação
		private const float StateTransform3 = 8f;     // Despertar Celestial (25%)
		private const float StateCirculo = 9f;        // Círculo da Purificação

		private ref float State => ref NPC.ai[0];
		private ref float Timer => ref NPC.ai[1];
		private ref float AttackCounter => ref NPC.ai[2];
		private ref float SubTimer => ref NPC.ai[3];

		// Texturas — a Fase 1 usa a ANIMAÇÃO DE IDLE (sheet horizontal 8 frames);
		// a Fase 2 (Desperto) também tem animação de idle própria e usa o sprite
		// estático apenas durante as cinemáticas de transformação.
		private static Asset<Texture2D> _texIdleSheet;
		private static Asset<Texture2D> _texFase2;
		private static Asset<Texture2D> _texFase2Sheet;
		private static Asset<Texture2D> _texFase3;

		public const int IdleFrames = 8;       // BudaCelestial_IdleSheet.png: 256x256 x8
		public const int IdleFrameSize = 256;
		public const int Fase2Frames = 8;      // BudaCelestial_Fase2Sheet.png: 256x256 x8
		public const int Fase2FrameSize = 256;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1; // desenho próprio: frames cortados na mão no PreDraw
			const string basePath = "EcosDoAbismo/Content/NPCs/Bosses/";
			_texIdleSheet = ModContent.Request<Texture2D>(basePath + "BudaCelestial_IdleSheet", AssetRequestMode.ImmediateLoad);
			_texFase2 = ModContent.Request<Texture2D>(basePath + "BudaCelestial_Fase2", AssetRequestMode.ImmediateLoad);
			_texFase2Sheet = ModContent.Request<Texture2D>(basePath + "BudaCelestial_Fase2Sheet", AssetRequestMode.ImmediateLoad);
			_texFase3 = ModContent.Request<Texture2D>(basePath + "BudaCelestial_Fase3", AssetRequestMode.ImmediateLoad);

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				PortraitScale = 0.5f
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			// A serenidade não se confunde — e não dorme: ele já despertou.
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			// Hitbox cobre o TRONCO (o halo e o lótus são visuais); o desenho
			// é ampliado no PreDraw (~2x sobre os frames de 256px).
			NPC.width = 170;
			NPC.height = 160;
			NPC.scale = 1f;
			NPC.aiStyle = -1; // IA própria

			NPC.damage = 80;
			NPC.defense = 40;
			NPC.lifeMax = 60000; // ficha: 60.000
			NPC.knockBackResist = 0f;

			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.noGravity = true;   // paira sobre o lótus
			NPC.noTileCollide = false;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = Item.buyPrice(gold: 30);

			Music = MusicID.LunarBoss;
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: true);
			Player player = Main.player[NPC.target];

			bool transforming = State == StateTransform2 || State == StateTransform3;
			bool fase2 = NPC.life < NPC.lifeMax * Phase2LifeRatio && !transforming;
			bool fase3 = NPC.life < NPC.lifeMax * Phase3LifeRatio && !transforming;

			// Invulnerabilidade: um único lugar decide (regra da spec).
			NPC.dontTakeDamage = false;

			// BRILHO DO HALO + INTENSIDADE POR ATAQUE: o halo é o PRIMEIRO
			// telegraph — o jogador aprende a ler o brilho do golpe que vem.
			if (Main.netMode != NetmodeID.Server) {
				float pulse = (float)System.Math.Sin(Main.GameUpdateCount * 0.1f) * 0.12f;
				float haloGlow = 0.55f + pulse;
				Vector3 haloColor = new Vector3(1.0f, 0.8f, 0.35f); // repouso: ouro sereno

				switch (State) {
					case StateEsferas:
						haloGlow = 0.9f + pulse;
						haloColor = new Vector3(1.2f, 0.9f, 0.4f); // OURO CLARO — as esferas
						break;
					case StateRaio:
						haloGlow = 1.05f + pulse;
						haloColor = new Vector3(1.35f, 1.1f, 0.5f); // BRANCO-OURO — o raio
						break;
					case StateMandala:
						haloGlow = 1.0f + pulse;
						haloColor = new Vector3(1.1f, 0.75f, 0.3f); // ÂMBAR — a roda
						break;
					case StateMultiplicacao:
						haloGlow = 1.1f + pulse;
						haloColor = new Vector3(1.3f, 1.15f, 0.75f); // LUZ LEITOSA — a multiplicação
						break;
					case StateChuva:
						haloGlow = 1.15f + pulse;
						haloColor = new Vector3(1.4f, 1.25f, 0.6f); // SOL — o céu cai
						break;
					case StateMaos:
						haloGlow = 1.0f + pulse;
						haloColor = new Vector3(1.2f, 0.85f, 0.45f); // ÂMBAR QUENTE — as mãos
						break;
					case StateTransform2:
					case StateTransform3:
						haloGlow = 0.7f + 0.5f * System.Math.Min(Timer / TransformDuration, 1f);
						haloColor = new Vector3(1.3f, 1.2f, 0.9f); // BRANCO crescente — o despertar
						break;
					case StateCirculo:
						haloGlow = 1.3f + pulse;
						haloColor = new Vector3(1.5f, 1.35f, 0.8f); // PURIFICAÇÃO — tudo brilha
						break;
				}

				Vector2 haloLight = NPC.Center + new Vector2(0f, -60f);
				Lighting.AddLight(haloLight, haloColor.X * haloGlow, haloColor.Y * haloGlow, haloColor.Z * haloGlow);
			}

			// Gatilhos de fase: TRAVAM em localAI[1]/[2] — cada cerimônia
			// acontece UMA vez (mesmo mecanismo do Zhyros/Guardião).
			if (!transforming && NPC.localAI[1] == 0f && NPC.life < NPC.lifeMax * Phase2LifeRatio) {
				SetState(StateTransform2);
				transforming = true;
			}
			if (!transforming && NPC.localAI[1] == 1f && NPC.localAI[2] == 0f
				&& NPC.life < NPC.lifeMax * Phase3LifeRatio) {
				SetState(StateTransform3);
				transforming = true;
			}

			// Se o alvo morreu, o Buda perde o interesse — a luz se recolhe.
			if (player.dead || !player.active) {
				NPC.dontTakeDamage = false;
				NPC.velocity.X *= 0.95f;
				NPC.velocity.Y += 0.2f;
				NPC.timeLeft = 10;
				return;
			}

			// Aura constante: pétalas de luz soltas + brilho do lótus.
			if (Main.netMode != NetmodeID.Server && Main.GameUpdateCount % 3 == 0) {
				float ang = Main.GameUpdateCount * 0.02f;
				Vector2 orbit = NPC.Center + new Vector2(
					(float)System.Math.Cos(ang) * 90f, (float)System.Math.Sin(ang) * 60f);
				Dust d = Dust.NewDustPerfect(orbit, DustID.GoldCoin,
					new Vector2(0f, Main.rand.NextFloat(-0.6f, -0.1f)), 110, default, Main.rand.NextFloat(0.9f, 1.4f));
				d.noGravity = true;

				if (Main.rand.NextBool(6)) {
					Vector2 leak = NPC.position + new Vector2(
						Main.rand.NextFloat(20f, NPC.width - 20f), Main.rand.NextFloat(10f, NPC.height - 10f));
					Dust d2 = Dust.NewDustPerfect(leak, DustID.AmberBolt,
						new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), Main.rand.NextFloat(-1.6f, -0.8f)), 130, default, 1.1f);
					d2.noGravity = true;
				}
			}

			Timer++;
			NPC.spriteDirection = NPC.direction;

			switch (State) {
				case StateChase:
					ChaseState(player, fase2, fase3);
					break;
				case StateEsferas:
					EsferasState(player, fase2, fase3);
					break;
				case StateRaio:
					RaioState(player);
					break;
				case StateMandala:
					MandalaState(fase2, fase3);
					break;
				case StateTransform2:
					TransformState(player, fase2: true);
					break;
				case StateMultiplicacao:
					MultiplicacaoState();
					break;
				case StateChuva:
					ChuvaState(player, fase3);
					break;
				case StateMaos:
					MaosState();
					break;
				case StateTransform3:
					TransformState(player, fase2: false);
					break;
				case StateCirculo:
					CirculoState(player);
					break;
			}
		}

		/// <summary>
		/// Pairar: o Buda desliza serenamente num arco amplo acima do jogador —
		/// nunca fica parado, nunca corre. Escolhe o próximo ataque.
		/// </summary>
		private void ChaseState(Player player, bool fase2, bool fase3) {
			float dir = player.Center.X > NPC.Center.X ? 1f : -1f;
			float speed = 4.2f * SpeedMult;
			if (fase3)
				speed = 5.6f;

			NPC.velocity.X += (dir * speed - NPC.velocity.X) * 0.05f;
			float hoverY = player.Center.Y - 170f + (float)System.Math.Sin(Main.GameUpdateCount * 0.025f) * 28f;
			NPC.velocity.Y += ((hoverY - NPC.Center.Y) * 0.018f - NPC.velocity.Y) * 0.06f;

			if (NPC.collideX && System.Math.Abs(NPC.velocity.Y) < 2f)
				NPC.velocity.Y = -4.5f;

			// Cooldown entre ataques: Fase 1 legível; as fases encurtam (ritmo, não dano).
			float chaseDuration = fase3 ? 90f : fase2 ? 130f : 220f;
			if (Timer < chaseDuration)
				return;

			// Rodízio por fase (sorteio ANTI-REPETIÇÃO — histórico em AttackCounter).
			int maxAttacks = fase2 || fase3 ? 6 : 3;
			int cur = AttackCounter >= 1000f ? (int)(AttackCounter / 1000f) : -1;
			int prev = AttackCounter >= 1000f ? (int)AttackCounter % 1000 : -1;

			int chosen;
			do {
				chosen = Main.rand.Next(maxAttacks);
			} while (chosen == cur || chosen == prev);
			AttackCounter = chosen * 1000f + cur;

			switch (chosen) {
				case 0: SetState(StateEsferas); break;
				case 1: SetState(StateRaio); break;
				case 2: SetState(StateMandala); break;
				case 3: SetState(StateMultiplicacao); break;
				case 4: SetState(StateChuva); break;
				default: SetState(StateMaos); break;
			}
		}

		/// <summary>
		/// ESFERAS DA ILUMINAÇÃO: luz converge para as mãos e o Buda cospe
		/// leques de esferas teleguiadas — "corte a curva" com movimento lateral.
		/// </summary>
		private void EsferasState(Player player, bool fase2, bool fase3) {
			NPC.velocity.X *= 0.9f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.04f) * 0.14f;

			// Carga: luz convergindo para as mãos entre as salvas.
			if (Timer > 8f && Main.netMode != NetmodeID.Server) {
				Vector2 core = NPC.Center + new Vector2(0f, -20f);
				Vector2 rim = core + Main.rand.NextVector2Circular(80f, 80f);
				Dust d = Dust.NewDustPerfect(rim, DustID.GoldCoin, (core - rim) * 0.06f, 90, default, 1.2f);
				d.noGravity = true;
			}

			if (Timer >= 40f) {
				Timer = 0f;
				SubTimer++;

				Vector2 muzzle = NPC.Center + new Vector2(0f, -20f);
				Fx.Ring(muzzle, 44f, 12, DustID.GoldCoin, 1.6f);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					int fan = fase3 ? 5 : fase2 ? 4 : 3;
					for (int i = 0; i < fan; i++) {
						float spread = (i - (fan - 1) / 2f) * 0.26f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), muzzle,
							aim.RotatedBy(spread) * 6.2f,
							ModContent.ProjectileType<EsferaDaIluminacao>(), 75, 1f, Main.myPlayer);
					}
				}
				SoundEngine.PlaySound(SoundID.Item20 with { Pitch = 0.25f }, NPC.Center);
			}

			if (SubTimer >= (fase3 ? 4f : fase2 ? 4f : 3f))
				SetState(StateChase);
		}

		/// <summary>
		/// RAIO DA SABEDORIA: as mãos carregam 1s (EIXO de mira telegrafado por
		/// linha de luz) e o Buda cospe 5 lancetas rápidas, re-mirando cada tiro.
		/// </summary>
		private void RaioState(Player player) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;

			if (SubTimer == 0f) {
				// Carga: luz convergindo para as mãos.
				if (Timer % 6f == 0f && Main.netMode != NetmodeID.Server) {
					Vector2 core = NPC.Center + new Vector2(0f, -20f);
					Vector2 rim = core + Main.rand.NextVector2Circular(130f, 130f);
					Dust d = Dust.NewDustPerfect(rim, DustID.GoldCoin, (core - rim) * 0.05f, 90, default, 1.4f);
					d.noGravity = true;
				}
				if (Timer % 15f == 0f)
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.4f, Pitch = -0.3f }, NPC.Center);

				// Meio da carga: o EIXO aparece (mesma linguagem do Raio Psiônico).
				if (Timer >= 20f && Timer % 4f == 0f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					for (float dst = 50f; dst < 700f; dst += 36f) {
						float wave = 1f + 0.35f * (float)System.Math.Sin(Main.GameUpdateCount * 0.4f + dst * 0.06f);
						Dust dust = Dust.NewDustPerfect(NPC.Center + aim * dst, DustID.AmberBolt,
							Vector2.Zero, 140, default, wave);
						dust.noGravity = true;
					}
				}

				if (Timer >= 55f) {
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			else {
				// Disparo: 5 lancetas, 7 ticks entre cada, re-mirando cada tiro.
				if (Timer % 7f == 0f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					Vector2 muzzle = NPC.Center + new Vector2(0f, -20f);
					Fx.Ring(muzzle, 42f, 10, DustID.GoldCoin, 1.4f);

					if (Main.netMode != NetmodeID.MultiplayerClient) {
						Projectile.NewProjectile(NPC.GetSource_FromAI(), muzzle + aim * 40f,
							aim * 20f * SpeedMult,
							ModContent.ProjectileType<RaioDaSabedoria>(), 85, 1f, Main.myPlayer);
					}
					SoundEngine.PlaySound(SoundID.Item12 with { Pitch = 0.3f }, NPC.Center);
				}

				if (Timer >= 35f)
					SetState(StateChase);
			}

			if (Timer > 200f)
				SetState(StateChase);
		}

		/// <summary>
		/// MANDALA GIRATÓRIA: rodas da lei nascem girando ao redor do Buda e
		/// ESPIRAM para fora — siga o vão entre as rodas.
		/// </summary>
		private void MandalaState(bool fase2, bool fase3) {
			NPC.velocity.X *= 0.9f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.04f) * 0.12f;

			if (Timer >= 55f && Timer % 30f == 0f) {
				SubTimer++;
				int waves = fase3 ? 4 : fase2 ? 3 : 2;

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int count = fase2 || fase3 ? 3 : 2;
					for (int i = 0; i < count; i++) {
						float ang = (i / (float)count + SubTimer * 0.37f) * MathHelper.TwoPi;
						Vector2 spawnAt = NPC.Center + ang.ToRotationVector2() * 130f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), spawnAt,
							ang.ToRotationVector2() * 2.5f,
							ModContent.ProjectileType<MandalaGiratoria>(), 90, 1f, Main.myPlayer, 0f, NPC.whoAmI);
					}
				}
				SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.2f }, NPC.Center);

				if (SubTimer >= waves)
					SetState(StateChase);
			}
		}

		// ================================================================
		// TRANSFORMAÇÕES — O DESPERTAR (60%) e O DESPERTAR CELESTIAL (25%)
		// O Buda para no ar, o halo incandesce, pétalas de luz orbitam —
		// e a forma se abre (troca visual no tick da cinemática).
		// ================================================================
		private void TransformState(Player player, bool fase2) {
			float intensity = System.Math.Min(Timer / TransformDuration, 1f);

			// O corpo trava no ar e a luz carrega.
			NPC.dontTakeDamage = true;
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.9f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.3f) * 0.2f;

			// 1) PULSO DO HALO: intervalo encurta, raio cresce.
			float pulseInterval = 50f - 42f * intensity;
			if (Timer % pulseInterval < 1f) {
				Fx.Ring(NPC.Center + new Vector2(0f, -60f), 30f + 80f * intensity,
					10 + (int)(8 * intensity), DustID.GoldCoin, 1.3f * intensity);
			}

			// 2) LUZ VAZANDO: a energia escapa do corpo em jatos dourados.
			if (Timer % 8f == 0f && intensity > 0.25f && Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < 2; i++) {
					Vector2 leak = NPC.position + new Vector2(
						Main.rand.NextFloat(20f, NPC.width - 20f), Main.rand.NextFloat(10f, NPC.height - 10f));
					Dust d = Dust.NewDustPerfect(leak, DustID.AmberBolt,
						new Vector2(Main.rand.NextFloat(-1.2f, 1.2f), Main.rand.NextFloat(-2.8f, -1.2f)), 130, default, Main.rand.NextFloat(1.2f, 1.8f));
					d.noGravity = true;
				}
			}

			// 3) PÉTALAS: fragmentos de luz orbitam cada vez mais perto.
			if (Timer % 20f == 0f && intensity > 0.2f) {
				float ang = Main.GameUpdateCount * 0.15f;
				for (int i = 0; i < 5; i++) {
					Vector2 orbit = NPC.Center + ((ang + i / 5f * MathHelper.TwoPi).ToRotationVector2() * (120f - 60f * intensity));
					Dust d = Dust.NewDustPerfect(orbit, DustID.GoldCoin, Vector2.Zero, 120, default, 1.4f);
					d.noGravity = true;
				}
			}

			// 4) PRECURSORAS: duas ondas lentas antes da ruptura.
			if (Timer == 120f || Timer == 200f) {
				Fx.Shake(5f + 3f * intensity);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
			}

			// 5) RUPTURA: a forma desperta.
			if (Timer >= TransformDuration) {
				Fx.Burst(NPC.Center, 170f, 42, DustID.GoldCoin, 6.5f);
				Fx.Ring(NPC.Center, 150f, 28, DustID.AmberBolt, 3f);
				Fx.Shake(12f);
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
						ModContent.ProjectileType<ExplosaoDivina>(), 0, 0f, Main.myPlayer);

					// O estouro empurra o jogador (leitura de escala).
					Vector2 knock = player.Center - NPC.Center;
					float side = knock.X != 0f ? knock.X / System.Math.Abs(knock.X) : 0f;
					player.velocity += new Vector2(side * 4f, -5f);
				}

				if (fase2)
					NPC.localAI[1] = 1f; // trava: o Despertar não repete
				else {
					NPC.localAI[2] = 1f; // trava: o Despertar Celestial não repete
					// Fase 3 abre com o Círculo: a purificação vem logo.
					SetState(StateCirculo);
					return;
				}
				NPC.dontTakeDamage = false;
				SetState(StateChase);
				return;
			}

			// Fail-safe.
			if (Timer > TransformDuration + 200f) {
				if (fase2)
					NPC.localAI[1] = 1f;
				else
					NPC.localAI[2] = 1f;
				NPC.dontTakeDamage = false;
				SetState(StateChase);
			}
		}

		/// <summary>
		/// MULTIPLICAÇÃO: duas cópias espirituais se desprendem do Buda e
		/// cospe esferas por um tempo — mate o foco mantendo movimento.
		/// </summary>
		private void MultiplicacaoState() {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.03f) * 0.12f;

			// Spawna as cópias uma única vez (Sub 0 → 1).
			if (SubTimer == 0f && Timer >= 10f) {
				SubTimer = 1f;
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 2; i++) {
						Vector2 side = new Vector2(i == 0 ? -190f : 190f, -60f);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + side, Vector2.Zero,
							ModContent.ProjectileType<CopiaEspiritual>(), 0, 0f, Main.myPlayer,
							i == 0 ? -1f : 1f, NPC.whoAmI);
					}
				}
				Fx.Ring(NPC.Center, 110f, 16, DustID.GoldCoin, 1.8f);
				Fx.Shake(3f);
				SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
			}

			if (Timer >= 300f)
				SetState(StateChase);
		}

		/// <summary>
		/// CHUVA DE LUZ: colunas de luz TELEGRAPADAS caem em série sobre o
		/// jogador — cada aviso dura 1s, o feixe fere quem ficou.
		/// </summary>
		private void ChuvaState(Player player, bool fase3) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.04f) * 0.1f;

			// Uma coluna a cada 26 ticks (mais cerrada na Fase 3: 18).
			float interval = fase3 ? 18f : 26f;
			if (Timer > 20f && Timer % interval == 0f) {
				// Cada coluna mira onde o jogador ESTÁ — sair do aviso é simples.
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 at = player.Center + Main.rand.NextVector2Circular(30f, 0f);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero,
						ModContent.ProjectileType<FeixeDeLuz>(), 95, 0.6f, Main.myPlayer);
				}
				if (Main.rand.NextBool(2))
					SoundEngine.PlaySound(SoundID.Item111 with { Volume = 0.4f, Pitch = 0.2f }, NPC.Center);
			}

			// Total de colunas: 8 (Fase 3: 11).
			if (Timer >= (fase3 ? 200f : 210f))
				SetState(StateChase);
		}

		/// <summary>
		/// MÃOS DA ILUMINAÇÃO: três palmas de luz se adensam ao redor do Buda,
		/// carregam e então CAÇAM o jogador — ao terminar, explodem em esferas.
		/// </summary>
		private void MaosState() {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;

			// Spawna as mãos uma única vez (Sub 0 → 1).
			if (SubTimer == 0f && Timer >= 15f) {
				SubTimer = 1f;
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 3; i++) {
						float ang = (i / 3f) * MathHelper.TwoPi + Main.GameUpdateCount * 0.01f;
						Vector2 at = NPC.Center + new Vector2((float)System.Math.Cos(ang) * 150f, (float)System.Math.Sin(ang) * 90f - 40f);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero,
							ModContent.ProjectileType<MaoDaIluminacao>(), 100, 1f, Main.myPlayer);
					}
				}
				Fx.Ring(NPC.Center, 120f, 14, DustID.AmberBolt, 1.6f);
				SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.2f }, NPC.Center);
			}

			if (Timer >= 260f)
				SetState(StateChase);
		}

		/// <summary>
		/// CÍRCULO DA PURIFICAÇÃO (golpe final da Fase 3): o Buda ergue as mãos,
		/// o mundo DOURA (tremor + brilho crescente) e um CÍRCULO de colunas de
		/// luz fecha ao redor do jogador, quebrando para dentro com esferas e
		/// uma Explosão Divina no centro.
		/// </summary>
		private void CirculoState(Player player) {
			NPC.velocity.X *= 0.8f;
			NPC.velocity.Y *= 0.9f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.25f) * 0.15f;

			if (SubTimer == 0f) {
				// Carga: o mundo doura — anéis fechando + tremor crescente.
				float carga = Timer / 100f;
				Fx.Ring(NPC.Center, 150f - (Timer * 1.1f) % 110f, 12, DustID.GoldCoin, 0f);
				Fx.Shake(0.5f + 3f * carga);

				if (Main.rand.NextBool(4)) {
					Vector2 rim = player.Center + Main.rand.NextVector2Circular(240f, 240f);
					Dust d = Dust.NewDustPerfect(rim, DustID.GoldCoin,
						Vector2.Normalize(player.Center - rim) * 3f, 120, default, 1.5f);
					d.noGravity = true;
				}

				if (Timer >= 100f) {
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			else {
				// O círculo fecha: 10 colunas em anel ao redor do jogador + núcleo.
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int count = 10;
					for (int i = 0; i < count; i++) {
						float ang = i / (float)count * MathHelper.TwoPi;
						Vector2 at = player.Center + ang.ToRotationVector2() * 220f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero,
							ModContent.ProjectileType<FeixeDeLuz>(), 100, 0.6f, Main.myPlayer);
					}

					// Fechamento: esferas para dentro + Explosão Divina central.
					int spheres = 12;
					for (int i = 0; i < spheres; i++) {
						float ang = i / (float)spheres * MathHelper.TwoPi;
						Vector2 at = player.Center + ang.ToRotationVector2() * 320f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), at,
							-ang.ToRotationVector2() * 5f,
							ModContent.ProjectileType<EsferaDaIluminacao>(), 80, 1f, Main.myPlayer, 1f);
					}
					Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero,
						ModContent.ProjectileType<ExplosaoDivina>(), 105, 2f, Main.myPlayer);
				}

				Fx.Burst(player.Center, 200f, 40, DustID.GoldCoin, 6f);
				Fx.Ring(player.Center, 180f, 26, DustID.AmberBolt, 2.6f);
				Fx.Shake(12f);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
				SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.3f }, NPC.Center);

				SetState(StateChase);
			}
		}

		private void SetState(float newState) {
			State = newState;
			Timer = 0f;
			SubTimer = 0f;
			NPC.netUpdate = true;
		}

		// ================================================================
		// DESENHO: Fase 1 usa a animação de idle (8 frames); o Despertar
		// troca o visual no tick da cinemática; Fase 3 usa o sprite Celestial.
		// ================================================================
		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			bool transforming2 = State == StateTransform2;
			bool transforming3 = State == StateTransform3;

			bool useFase2, useFase3;
			if (transforming2) {
				useFase2 = Timer > TransformVisualSwap;
				useFase3 = false;
			}
			else if (transforming3) {
				useFase2 = true;
				useFase3 = Timer > TransformVisualSwap;
			}
			else {
				useFase3 = NPC.life < NPC.lifeMax * Phase3LifeRatio;
				useFase2 = NPC.life < NPC.lifeMax * Phase2LifeRatio && !useFase3;
			}

			// Bob de meditação: o Buda "respira" no ar (mais forte na cerimônia).
			float bob = (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 6f;
			if (transforming2 || transforming3)
				bob += (float)System.Math.Sin(Main.GameUpdateCount * 0.35f) * 2.5f;
			Vector2 pos = NPC.Center + new Vector2(0f, NPC.gfxOffY + bob) - screenPos;

			SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

			if (useFase3) {
				// Fase 3: sprite 396px — desenho ~1.35x para casar com as outras.
				float scale = 1.35f * (1f + 0.02f * (float)System.Math.Sin(Main.GameUpdateCount * 0.06f));
				DrawHalo(spriteBatch, pos, scale);
				spriteBatch.Draw(_texFase3.Value, pos, null, drawColor, 0f,
					_texFase3.Size() * 0.5f, scale, effects, 0f);
			}
			else if (useFase2) {
				// Fase 2: sprite 256px — desenho ~2.0x. Fora das cinemáticas usa a
				// animação de idle da Fase 2 (8 frames); nas cinemáticas mantém o
				// sprite estático (a troca visual é um único momento congelado).
				float scale = 2f;
				DrawHalo(spriteBatch, pos, scale);
				if (transforming2 || transforming3) {
					spriteBatch.Draw(_texFase2.Value, pos, null, drawColor, 0f,
						_texFase2.Size() * 0.5f, scale, effects, 0f);
				}
				else {
					int frame2 = (int)(Main.GameUpdateCount / 7.5f) % Fase2Frames;
					Rectangle src2 = new Rectangle(frame2 * Fase2FrameSize, 0, Fase2FrameSize, Fase2FrameSize);
					spriteBatch.Draw(_texFase2Sheet.Value, pos, src2, drawColor, 0f,
						new Vector2(Fase2FrameSize, Fase2FrameSize) * 0.5f, scale, effects, 0f);
				}
			}
			else {
				// Fase 1: animação de idle — frame derivado do relógio do JOGO
				// (determinístico em rede, como o voo do Zhyros).
				int frame = (int)(Main.GameUpdateCount / 9f) % IdleFrames;
				Rectangle src = new Rectangle(frame * IdleFrameSize, 0, IdleFrameSize, IdleFrameSize);
				float scale = 2f;
				DrawHalo(spriteBatch, pos, scale);
				spriteBatch.Draw(_texIdleSheet.Value, pos, src, drawColor, 0f,
					new Vector2(IdleFrameSize, IdleFrameSize) * 0.5f, scale, effects, 0f);
			}
			return false; // desenha por conta própria
		}

		/// <summary>Halo de luz desenhado atrás do corpo (glow da mandala).</summary>
		private void DrawHalo(SpriteBatch spriteBatch, Vector2 pos, float scale) {
			float pulse = 0.22f + 0.08f * (float)System.Math.Sin(Main.GameUpdateCount * 0.1f);
			Color haloGlow = new Color(255, 215, 110) * pulse;
			spriteBatch.Draw(_texIdleSheet.Value, pos, new Rectangle(0, 0, IdleFrameSize, IdleFrameSize),
				haloGlow, Main.GameUpdateCount * 0.002f % MathHelper.TwoPi,
				new Vector2(IdleFrameSize, IdleFrameSize) * 0.5f, scale * 1.3f, SpriteEffects.None, 0f);
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			// Fragmento da Iluminação: material dourado do mod. Saco de tesouro
			// e drops próprios na sequência.
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaIluminacao>(), 1, 25, 40));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EssenciaDeLuz>(), 1, 3, 6));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LotoEterno>(), 1, 1, 3));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDoBuda>()));
		}

		public override void OnKill() {
			DownedBossSystem.downedBudaCelestial = true;

			string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.BudaDowned");
			var color = Palette.BossDowned;

			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
			else
				Main.NewText(text, color);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			// Golpe: luz salpicando; Morte: o Buda se desfaz em pétalas de ouro.
			int goldCount = NPC.life > 0 ? 4 : 30;
			int amberCount = NPC.life > 0 ? 2 : 20;

			for (int i = 0; i < goldCount; i++) {
				Dust d = Dust.NewDustPerfect(
					NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)),
					DustID.GoldCoin, new Vector2(hit.HitDirection, Main.rand.NextFloat(-1.5f, 0.5f)), 120, default, 1.3f);
				d.noGravity = true;
			}
			for (int i = 0; i < amberCount; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.AmberBolt,
					hit.HitDirection * 1.5f, Main.rand.NextFloat(-2f, 0f), 120, default, 1.2f);
			}
		}
	}
}