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
	/// ZHYROS, O DRAGÃO PSIÔNICO — chefe da Corrupção Profunda.
	///
	/// Um dragão colossal de escamas escuras que flutua sobre o Vazio, com um
	/// NÚCLEO PSIÔNICO brilhando no peito. Ele não usa garras: a mente dele
	/// ATACA DIRETO — orbes que caçam o pensamento, cometas rasgando o céu,
	/// explosões que atingem a alma. Na metade da vida, a mente se ABRE:
	/// as asas se rasgam em energia, o corpo vaza psi e o dragão para de
	/// "brincar" (Fase 2 — ataques novos na sequência).
	///
	/// Linguagem de telegraph (regra da spec): NADA fere sem aviso — carga
	/// convergindo no núcleo + tremor antes de cada golpe; a COR da luz do
	/// núcleo anuncia qual ataque está vindo (assinatura Infernum/Golem).
	///
	/// Máquina de estados (NPC.ai[0]) — FASE 1:
	///   Orbes da Mente · Cometas do Vazio (+rift) · Explosão Telepática ·
	///   Olhar do Abismo · Campo de Distorção · Raio Psiônico.
	/// TRANSFORM (50%): a mente se abre — cinemática e Fase 2.
	/// </summary>
	[AutoloadBossHead]
	public class Zhyros : ModNPC
	{
		private const float Phase2LifeRatio = 0.5f;   // TRANSFORM → Fase 2 (a mente se abre)

		// Transformação: duração e o tick em que o visual vira (cinemática).
		private const float TransformDuration = 300f;
		private const float TransformVisualSwap = 220f;

		/// <summary>
		/// Multiplicador global de ritmo: Fase 2 acelera ~15% — dificuldade vem
		/// dos PADRÕES e do ritmo, nunca de dano (regra da spec).
		/// </summary>
		private float SpeedMult => NPC.life < NPC.lifeMax * Phase2LifeRatio ? 1.15f : 1f;

		// Estados da máquina de ataques (NPC.ai[0]).
		private const float StateChase = 0f;      // perseguição + escolha do próximo ataque
		private const float StateOrbs = 1f;       // Orbes da Mente
		private const float StateComets = 2f;     // Cometas do Vazio (+ rift)
		private const float StateExplosion = 3f;  // Explosão Telepática
		private const float StateGaze = 4f;       // Olhar do Abismo
		private const float StateField = 5f;      // Campo de Distorção
		private const float StateRay = 6f;        // Raio Psiônico
		private const float StateTransform = 7f;  // cerimônia da Fase 2 (50%)

		private ref float State => ref NPC.ai[0];
		private ref float Timer => ref NPC.ai[1];
		private ref float AttackCounter => ref NPC.ai[2];
		private ref float SubTimer => ref NPC.ai[3];

		// Texturas — o corpo usa a ANIMAÇÃO DE VOO (sheet horizontal 9 frames);
		// a Fase 2 usa o sprite estático da transformação (frames novos depois).
		private static Asset<Texture2D> _texVoo;
		private static Asset<Texture2D> _texFase1;
		private static Asset<Texture2D> _texFase2;

		// Frame atual da animação de voo (advança no AI — sincroniza em rede).
		private ref float WingFrame => ref NPC.localAI[0];

		public const int VooFrames = 9;           // Zhyros_Voo.png: 208x148 x9
		public const int VooFrameSize = 148;      // altura do frame (largura = 208)

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1; // desenho próprio: frames cortados na mão no PreDraw
			const string basePath = "EcosDoAbismo/Content/NPCs/Bosses/";
			_texVoo = ModContent.Request<Texture2D>(basePath + "Zhyros_Voo", AssetRequestMode.ImmediateLoad);
			_texFase1 = ModContent.Request<Texture2D>(basePath + "Zhyros_Fase1", AssetRequestMode.ImmediateLoad);
			_texFase2 = ModContent.Request<Texture2D>(basePath + "Zhyros_Fase2", AssetRequestMode.ImmediateLoad);

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				PortraitScale = 0.55f
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			// A mente do Zhyros não se confunde — e não dorme: ele é o Vazio olhando.
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			// Escala 1.6x sobre o sprite 208x148: o dragão DOMINA a tela, mas o
			// hitbox cobre só o TRONCO (a cauda e as asas são visuais).
			NPC.width = 190;
			NPC.height = 120;
			NPC.scale = 1.6f;
			NPC.aiStyle = -1; // IA própria

			NPC.damage = 120;
			NPC.defense = 60;
			NPC.lifeMax = 120000; // ficha: 120.000 (ajustável se a luta ficar longa)
			NPC.knockBackResist = 0f;

			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.noGravity = true;   // flutua sobre o Vazio
			NPC.noTileCollide = false;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = Item.buyPrice(gold: 25);

			Music = MusicID.Boss3;
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: true);
			Player player = Main.player[NPC.target];

			bool transforming = State == StateTransform;
			bool phase2 = NPC.life < NPC.lifeMax * Phase2LifeRatio && !transforming;

			// Invulnerabilidade: um único lugar decide (regra da spec).
			NPC.dontTakeDamage = false;

			// Animação de voo: ~7 ticks por frame de asa (advança no servidor e
			// nos clientes; localAI do NPC sincroniza só em spawn, então o frame
			// é derivado do relógio do JOGO — determinístico em rede).
			WingFrame = (int)(Main.GameUpdateCount / 7f) % VooFrames;

			// BRILHO DO NÚCLEO + COR POR ATAQUE: a luz do peito é o PRIMEIRO
			// telegraph — o jogador aprende a ler a cor do golpe que vem.
			if (Main.netMode != NetmodeID.Server) {
				float pulse = (float)System.Math.Sin(Main.GameUpdateCount * 0.12f) * 0.12f;
				float coreGlow = 0.55f + pulse;
				Vector3 coreColor = new Vector3(0.55f, 0.18f, 1.1f); // repouso: psi do dragão

				switch (State) {
					case StateOrbs:
						coreGlow = 0.9f + pulse;
						coreColor = new Vector3(1.2f, 0.5f, 1.3f); // MAGENTA — os orbes
						break;
					case StateComets:
						coreGlow = 1.0f + pulse;
						coreColor = new Vector3(0.75f, 0.25f, 1.35f); // VIOLETA — o céu rasga
						break;
					case StateExplosion:
						coreGlow = 1.05f + pulse;
						coreColor = new Vector3(1.35f, 0.85f, 1.4f); // BRANCO-ROSA — a mente estoura
						break;
					case StateGaze:
						coreGlow = 1.0f + pulse;
						coreColor = new Vector3(0.4f, 1.3f, 0.75f); // VERDE-ABISMO — o olhar
						break;
					case StateField:
						coreGlow = 0.95f + pulse;
						coreColor = new Vector3(0.9f, 0.35f, 1.25f); // LILÁS — a distorção
						break;
					case StateRay:
						coreGlow = 1.1f + pulse;
						coreColor = new Vector3(1.4f, 0.35f, 0.9f); // PINK — o raio
						break;
					case StateTransform:
						coreGlow = 0.7f + 0.5f * System.Math.Min(Timer / TransformDuration, 1f);
						coreColor = new Vector3(1.15f, 1.0f, 1.3f); // BRANCO crescente — a mente se abre
						break;
				}

				Vector2 coreLight = NPC.Center + new Vector2(0f, 6f * NPC.scale);
				Lighting.AddLight(coreLight, coreColor.X * coreGlow, coreColor.Y * coreGlow, coreColor.Z * coreGlow);
			}

			// Gatilho da transformação (50%): TRAVA em localAI[1] — a cerimônia
			// acontece UMA vez (mesmo mecanismo do Guardião).
			if (!transforming && NPC.localAI[1] == 0f && NPC.life < NPC.lifeMax * Phase2LifeRatio) {
				SetState(StateTransform);
				transforming = true;
			}

			// Se o alvo morreu, o dragão perde o interesse e o Vazio o reclama.
			if (player.dead || !player.active) {
				NPC.dontTakeDamage = false;
				NPC.velocity.X *= 0.95f;
				NPC.velocity.Y += 0.25f;
				NPC.timeLeft = 10;
				return;
			}

			// Aura constante: fragmentos de psi soltos do corpo + luz do voo.
			if (Main.netMode != NetmodeID.Server && Main.GameUpdateCount % 3 == 0) {
				float ang = Main.GameUpdateCount * 0.025f;
				Vector2 orbit = NPC.Center + new Vector2(
					(float)System.Math.Cos(ang) * 95f, (float)System.Math.Sin(ang) * 55f);
				Dust d = Dust.NewDustPerfect(orbit, DustID.PurpleCrystalShard,
					new Vector2(0f, Main.rand.NextFloat(-0.6f, -0.1f)), 110, default, Main.rand.NextFloat(0.9f, 1.4f));
				d.noGravity = true;

				if (Main.rand.NextBool(6)) {
					// Psi escorrendo das bordas do corpo (a energia não cabe nele).
					Vector2 leak = NPC.position + new Vector2(
						Main.rand.NextFloat(10f, NPC.width - 10f), Main.rand.NextFloat(10f, NPC.height - 10f));
					Dust d2 = Dust.NewDustPerfect(leak, DustID.Shadowflame,
						new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), Main.rand.NextFloat(-1.6f, -0.8f)), 130, default, 1.1f);
					d2.noGravity = true;
				}
			}

			float glow = 0.55f + 0.15f * (float)System.Math.Sin(Main.GameUpdateCount * 0.08f);
			if (phase2)
				Lighting.AddLight(NPC.Center, 0.3f * glow, 0.1f * glow, 0.65f * glow * 1.5f);
			else
				Lighting.AddLight(NPC.Center, 0.14f * glow, 0.06f * glow, 0.28f * glow);

			Timer++;
			NPC.spriteDirection = NPC.direction;

			switch (State) {
				case StateChase:
					ChaseState(player, phase2);
					break;
				case StateOrbs:
					OrbsState(player, phase2);
					break;
				case StateComets:
					CometsState(player, phase2);
					break;
				case StateExplosion:
					ExplosionState(player);
					break;
				case StateGaze:
					GazeState(player);
					break;
				case StateField:
					FieldState(player);
					break;
				case StateRay:
					RayState(player);
					break;
				case StateTransform:
					TransformState();
					break;
			}
		}

		/// <summary>
		/// Voo: persegue o jogador e paira num arco amplo (o dragão nunca fica
		/// parado — o psi dele "empurra" o ar). Escolhe o próximo ataque.
		/// </summary>
		private void ChaseState(Player player, bool phase2) {
			float dir = player.Center.X > NPC.Center.X ? 1f : -1f;
			float speed = phase2 ? 6.5f : 4.8f;

			NPC.velocity.X += (dir * speed - NPC.velocity.X) * 0.06f;
			// Paira ACIMA do jogador num arco amplo: o dragão governa o espaço aéreo.
			float hoverY = player.Center.Y - 130f + (float)System.Math.Sin(Main.GameUpdateCount * 0.03f) * 24f;
			NPC.velocity.Y += ((hoverY - NPC.Center.Y) * 0.02f - NPC.velocity.Y) * 0.07f;

			if (NPC.collideX && System.Math.Abs(NPC.velocity.Y) < 2f)
				NPC.velocity.Y = -5f;

			// Cooldown entre ataques: Fase 1 legível; Fase 2 encurta (ritmo, não dano).
			float chaseDuration = phase2 ? 150f * SpeedMult : 260f;
			if (Timer < chaseDuration)
				return;

			// Sorteio ANTI-REPETIÇÃO (nunca repete os 2 últimos — histórico
			// empacotado em AttackCounter, como no Guardião).
			int cur = AttackCounter >= 1000f ? (int)(AttackCounter / 1000f) : -1;
			int prev = AttackCounter >= 1000f ? (int)AttackCounter % 1000 : -1;

			int chosen;
			do {
				chosen = Main.rand.Next(6);
			} while (chosen == cur || chosen == prev);
			AttackCounter = chosen * 1000f + cur;

			switch (chosen) {
				case 0: SetState(StateOrbs); break;
				case 1: SetState(StateComets); break;
				case 2: SetState(StateExplosion); break;
				case 3: SetState(StateGaze); break;
				case 4: SetState(StateField); break;
				default: SetState(StateRay); break;
			}
		}

		/// <summary>
		/// ORBES DA MENTE: o núcleo carrega (energia converge, sheet de carga
		/// pisca) e cospe salvas de orbes que perseguem o pensamento do jogador.
		/// </summary>
		private void OrbsState(Player player, bool phase2) {
			NPC.velocity.X *= 0.9f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.15f;

			// Carga: psi convergindo para o núcleo entre as salvas.
			if (Timer > 8f && Main.netMode != NetmodeID.Server) {
				Vector2 core = NPC.Center + new Vector2(0f, 6f * NPC.scale);
				Vector2 rim = core + Main.rand.NextVector2Circular(80f, 80f);
				Dust d = Dust.NewDustPerfect(rim, DustID.PurpleCrystalShard, (core - rim) * 0.06f, 90, default, 1.2f);
				d.noGravity = true;
			}

			if (Timer >= 40f) {
				Timer = 0f;
				SubTimer++;

				Vector2 muzzle = NPC.Center + new Vector2(0f, 6f * NPC.scale);
				Fx.Ring(muzzle, 44f, 12, DustID.PurpleCrystalShard, 1.6f);
				Fx.Shake(2f);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					int fan = phase2 ? 4 : 3;
					for (int i = 0; i < fan; i++) {
						float spread = (i - (fan - 1) / 2f) * 0.28f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), muzzle,
							aim.RotatedBy(spread) * 6.5f,
							ModContent.ProjectileType<OrbeMente>(), 90, 1f, Main.myPlayer);
					}
				}
				SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
			}

			if (SubTimer >= (phase2 ? 4f : 3f))
				SetState(StateChase);
		}

		/// <summary>
		/// COMETAS DO VAZIO: o céu RASGA — portais se abrem acima da arena e
		/// cometas de Vazio caem em leque (o ponto de abertura é telegrafado
		/// pelo portal pulsando 1s antes da primeira pedra).
		/// </summary>
		private void CometsState(Player player, bool phase2) {
			NPC.velocity.X *= 0.88f;
			NPC.velocity.Y *= 0.92f;

			if (Timer % 30f == 0f && Timer > 0f) {
				SubTimer++;
				int waves = phase2 ? 4 : 3;

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					// Cada onda abre UM portal teleguiado ao jogador e chove 4 cometas.
					float dx = Main.rand.NextFloat(-220f, 220f);
					Vector2 riftAt = player.Center + new Vector2(dx, -320f);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), riftAt, Vector2.Zero,
						ModContent.ProjectileType<PortalVazio>(), 0, 0f, Main.myPlayer);

					for (int i = 0; i < 4; i++) {
						float spread = (i - 1.5f) * 90f;
						Vector2 spawnAt = riftAt + new Vector2(spread, -40f);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), spawnAt,
							new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), 7.5f),
							ModContent.ProjectileType<CometaVazio>(), 100, 1.5f, Main.myPlayer);
					}
					SoundEngine.PlaySound(SoundID.Item111, NPC.Center);
				}

				if (SubTimer >= waves)
					SetState(StateChase);
			}
		}

		/// <summary>
		/// EXPLOSÃO TELEPÁTICA: o dragão COMPRIME a mente (anéis fechando, tremor
		/// crescendo) e estoura num anel radial — a leitura é "fuja do raio
		/// antes de estourar".
		/// </summary>
		private void ExplosionState(Player player) {
			NPC.velocity.X *= 0.8f;
			NPC.velocity.Y *= 0.9f;

			if (SubTimer == 0f) {
				float carga = Timer / 80f;
				Fx.Ring(NPC.Center, 130f - (Timer * 1.2f) % 100f, 12, DustID.Shadowflame, 0f);
				Fx.Shake(0.5f + 3.5f * carga);

				// A mente SUGA: energia puxada para dentro (compressão).
				if (Main.rand.NextBool(5)) {
					Vector2 rim = NPC.Center + Main.rand.NextVector2Circular(120f, 120f);
					Dust d = Dust.NewDustPerfect(rim, DustID.PurpleCrystalShard,
						Vector2.Normalize(NPC.Center - rim) * 3.5f, 120, default, 1.5f);
					d.noGravity = true;
				}

				if (Timer >= 80f) {
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			else {
				// Explosão: sprite 96x96 expandindo + anel duplo de orbes rápidos.
				Fx.Burst(NPC.Center, 120f, 34, DustID.PurpleCrystalShard, 5.5f);
				Fx.Ring(NPC.Center, 100f, 24, DustID.Shadowflame, 2.2f);
				Fx.Shake(11f);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
						ModContent.ProjectileType<ExplosaoTelepatica>(), 110, 2f, Main.myPlayer);

					int count = 12;
					for (int i = 0; i < count; i++) {
						Vector2 vel = (i / (float)count * MathHelper.TwoPi).ToRotationVector2() * 7f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<OrbeMente>(), 80, 1f, Main.myPlayer);
					}
				}

				SetState(StateChase);
			}
		}

		/// <summary>
		/// OLHAR DO ABISMO: dois olhos se desprendem da sombra do dragão, CACAM
		/// o jogador com uma linha de mira pulsante e disparam rajadas curtas de
		/// raios psi. A coreografia vive nos olhos (OlhoAbismo.cs).
		/// </summary>
		private void GazeState(Player player) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.12f;

			// Spawna os olhos uma única vez (Sub 0 → 1).
			if (SubTimer == 0f && Timer >= 10f) {
				SubTimer = 1f;
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 2; i++) {
						Vector2 side = new Vector2(i == 0 ? -110f : 110f, -30f);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + side, Vector2.Zero,
							ModContent.ProjectileType<OlhoAbismo>(), 0, 0f, Main.myPlayer, i, NPC.whoAmI);
					}
				}
				Fx.Ring(NPC.Center, 80f, 12, DustID.Shadowflame, 1.2f);
			}

			if (Timer >= 260f)
				SetState(StateChase);
		}

		/// <summary>
		/// CAMPO DE DISTORÇÃO: o dragão finca um campo de psi NO CHÃO do jogador
		/// (telegrafado por anel 1s antes) — a área distorce e fere quem ficar.
		/// </summary>
		private void FieldState(Player player) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;

			if (Timer >= 40f) {
				// O campo nasce onde o jogador ESTÁ (com anel de aviso) — sair é
				// simples: andar para fora durante a abertura.
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Projectile.NewProjectile(NPC.GetSource_FromAI(),
						player.Center + new Vector2(0f, 40f), Vector2.Zero,
						ModContent.ProjectileType<CampoDistorsao>(), 70, 0.5f, Main.myPlayer);
				}
				Fx.Ring(player.Center, 120f, 16, DustID.Shadowflame, 1.8f);
				Fx.Shake(3f);
				SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
				SetState(StateChase);
			}
		}

		/// <summary>
		/// RAIO PSIÔNICO: o núcleo carrega 1s (energia convergindo + EIXO de mira
		/// telegrafado por linha pulsante) e o dragão cospe 5 lancetas rápidas em
		/// sequência — mover PERPENDICULAR ao eixo, nunca pular no lugar.
		/// </summary>
		private void RayState(Player player) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;

			if (SubTimer == 0f) {
				// Carga: psi convergindo para a boca.
				if (Timer % 6f == 0f && Main.netMode != NetmodeID.Server) {
					Vector2 core = NPC.Center + new Vector2(0f, 6f * NPC.scale);
					Vector2 rim = core + Main.rand.NextVector2Circular(130f, 130f);
					Dust d = Dust.NewDustPerfect(rim, DustID.PurpleCrystalShard, (core - rim) * 0.05f, 90, default, 1.4f);
					d.noGravity = true;
				}
				if (Timer % 15f == 0f)
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.4f, Pitch = -0.5f }, NPC.Center);

				// Meio da carga: o EIXO aparece (mesma linguagem do Beam/Rasgo).
				if (Timer >= 20f && Timer % 4f == 0f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					for (float dst = 50f; dst < 700f; dst += 36f) {
						float wave = 1f + 0.35f * (float)System.Math.Sin(Main.GameUpdateCount * 0.4f + dst * 0.06f);
						Dust dust = Dust.NewDustPerfect(NPC.Center + aim * dst, DustID.PurpleCrystalShard,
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
					Vector2 muzzle = NPC.Center + new Vector2(0f, 6f * NPC.scale);
					Fx.Ring(muzzle, 42f, 10, DustID.PurpleCrystalShard, 1.4f);
					Fx.Shake(2.5f);

					if (Main.netMode != NetmodeID.MultiplayerClient) {
						Projectile.NewProjectile(NPC.GetSource_FromAI(), muzzle + aim * 40f,
							aim * 22f * SpeedMult,
							ModContent.ProjectileType<RaioPsionico>(), 100, 1f, Main.myPlayer);
					}
					SoundEngine.PlaySound(SoundID.Item12, NPC.Center);
				}

				if (Timer >= 35f)
					SetState(StateChase);
			}

			if (Timer > 200f)
				SetState(StateChase);
		}

		// ================================================================
		// TRANSFORMAÇÃO (50%) — A MENTE SE ABRE
		// O dragão para no ar, o psi vaza por todas as escamas, o núcleo
		// incandesce — e as asas SE RASGAM em energia pura (troca visual).
		// ================================================================
		private void TransformState() {
			float intensity = System.Math.Min(Timer / TransformDuration, 1f);

			// O corpo trava no ar e a mente carrega.
			NPC.dontTakeDamage = true;
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.9f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.3f) * 0.2f; // tremor crescente

			// 1) PULSO DO NÚCLEO: intervalo encurta, raio cresce.
			float pulseInterval = 50f - 42f * intensity;
			if (Timer % pulseInterval < 1f) {
				Fx.Ring(NPC.Center, 30f + 70f * intensity, 10 + (int)(8 * intensity),
					Timer > TransformVisualSwap ? DustID.Shadowflame : DustID.PurpleCrystalShard, 1.3f * intensity);
			}

			// 2) PSI VAZANDO: a energia escapa do corpo em jatos.
			if (Timer % 8f == 0f && intensity > 0.25f && Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < 2; i++) {
					Vector2 leak = NPC.position + new Vector2(
						Main.rand.NextFloat(10f, NPC.width - 10f), Main.rand.NextFloat(10f, NPC.height - 10f));
					Dust d = Dust.NewDustPerfect(leak, DustID.Shadowflame,
						new Vector2(Main.rand.NextFloat(-1.2f, 1.2f), Main.rand.NextFloat(-2.8f, -1.2f)), 130, default, Main.rand.NextFloat(1.2f, 1.8f));
					d.noGravity = true;
				}
			}

			// 3) FRAGMENTOS: pedaços de psi orbitam cada vez mais perto.
			if (Timer % 20f == 0f && intensity > 0.2f) {
				float ang = Main.GameUpdateCount * 0.15f;
				for (int i = 0; i < 5; i++) {
					Vector2 orbit = NPC.Center + ((ang + i / 5f * MathHelper.TwoPi).ToRotationVector2() * (110f - 50f * intensity));
					Dust d = Dust.NewDustPerfect(orbit, DustID.PurpleCrystalShard, Vector2.Zero, 120, default, 1.4f);
					d.noGravity = true;
				}
			}

			// 4) PRECURSORAS: duas ondas lentas antes da ruptura.
			if (Timer == 120f || Timer == 200f) {
				Fx.Shake(5f + 3f * intensity);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
			}

			// 5) RUPTURA: a mente se abre — Fase 2.
			if (Timer >= TransformDuration) {
				Fx.Burst(NPC.Center, 160f, 42, DustID.PurpleCrystalShard, 6.5f);
				Fx.Ring(NPC.Center, 150f, 28, DustID.Shadowflame, 3f);
				Fx.Shake(12f);
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);

				// O estouro empurra o jogador (leitura de escala).
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 knock = Main.player[NPC.target].Center - NPC.Center;
					float side = knock.X != 0f ? knock.X / System.Math.Abs(knock.X) : 0f;
					Main.player[NPC.target].velocity += new Vector2(side * 4f, -5f);
				}

				NPC.localAI[1] = 1f; // trava: a cerimônia não repete
				NPC.dontTakeDamage = false;
				SetState(StateChase);
				return;
			}

			// Fail-safe.
			if (Timer > TransformDuration + 200f) {
				NPC.localAI[1] = 1f;
				NPC.dontTakeDamage = false;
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
		// DESENHO: Fase 1 usa a animação de voo (9 frames); a partir da
		// ruptura usa o sprite da Fase 2 (asas em energia).
		// ================================================================
		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			bool transforming = State == StateTransform;
			bool useFase2 = transforming
				? Timer > TransformVisualSwap
				: NPC.life < NPC.lifeMax * Phase2LifeRatio;

			Texture2D tex = useFase2 ? _texFase2.Value : _texVoo.Value;
			Rectangle src;
			if (useFase2) {
				src = tex.Bounds; // sprite único (frames novos virão com a Fase 2)
			}
			else {
				int frame = (int)WingFrame % VooFrames;
				src = new Rectangle(frame * 208, 0, 208, VooFrameSize);
			}

			SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
			// Bob de voo: o dragão "respira" no ar (mais forte na cerimônia).
			float bob = (float)System.Math.Sin(Main.GameUpdateCount * 0.05f) * 5f;
			if (transforming)
				bob += (float)System.Math.Sin(Main.GameUpdateCount * 0.35f) * 2.5f;
			Vector2 pos = NPC.Center + new Vector2(0f, NPC.gfxOffY + bob) - screenPos;

			// Brilho extra do núcleo desenhado atrás do corpo (glow do peito).
			Vector2 corePos = pos + new Vector2(0f, 10f * NPC.scale);
			Color coreGlow = new Color(160, 80, 255) * (0.25f + 0.1f * (float)System.Math.Sin(Main.GameUpdateCount * 0.12f));
			spriteBatch.Draw(_texFase1.Value, corePos, null, coreGlow, 0f,
				new Vector2(_texFase1.Width(), _texFase1.Height()) * 0.5f, NPC.scale * 1.15f, effects, 0f);

			spriteBatch.Draw(tex, pos, src, drawColor, NPC.rotation,
				new Vector2(src.Width, src.Height) * 0.5f, NPC.scale, effects, 0f);
			return false; // desenha por conta própria
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			// Fragmentos do Vazio: material base do mod (o psi do dragão se
			// condensa neles). Saco de tesouro e drops próprios na sequência.
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 25, 40));
		}

		public override void OnKill() {
			DownedBossSystem.downedZhyros = true;

			string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.ZhyrosDowned");
			var color = Palette.BossDowned;

			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
			else
				Main.NewText(text, color);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			// Golpe: psi salpicando; Morte: a mente se desfaz em fragmentos.
			int psiCount = NPC.life > 0 ? 4 : 30;
			int voidCount = NPC.life > 0 ? 2 : 20;

			for (int i = 0; i < psiCount; i++) {
				Dust d = Dust.NewDustPerfect(
					NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)),
					DustID.PurpleCrystalShard, new Vector2(hit.HitDirection, Main.rand.NextFloat(-1.5f, 0.5f)), 120, default, 1.3f);
				d.noGravity = true;
			}
			for (int i = 0; i < voidCount; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame,
					hit.HitDirection * 1.5f, Main.rand.NextFloat(-2f, 0f), 120, default, 1.2f);
			}
		}
	}
}