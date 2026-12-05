using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.BossItems;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Projectiles.Hostile;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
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
	/// O Colosso Abissal — terceiro chefe de "Ecos do Abismo" (fim do mid-game).
	///
	/// Construção gigante despertada no fundo do Abismo, irmã maior do Guardião.
	/// Máquina de estados:
	///   - Marcha: avança sobre o jogador, saltando obstáculos;
	///   - Pisão: salta e cai sobre o alvo — ondas de choque + chover de pedras;
	///   - Arremesso: arremessa rochedos em arco (PedraLancada);
	///   - Feixe: carrega o olho (anel de telegrafe) e dispara leque de feixes;
	///   - Investida (fase 2): atravessa o terreno em linha reta.
	///
	/// Abaixo de 50% entra na fase 2: marchas mais curtas, pisões duplos.
	/// </summary>
	[AutoloadBossHead]
	public class ColossoAbissal : ModNPC
	{
		private const float Phase2LifeRatio = 0.5f;

		private const float StateMarch = 0f;
		private const float StateStomp = 1f;
		private const float StateThrow = 2f;
		private const float StateBeam = 3f;
		private const float StateDash = 4f;

		private ref float State => ref NPC.ai[0];
		private ref float Timer => ref NPC.ai[1];
		private ref float AttackCounter => ref NPC.ai[2];
		private ref float SubTimer => ref NPC.ai[3];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1;

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				PortraitScale = 0.5f,
				PortraitPositionXOverride = 0,
				PortraitPositionYOverride = 0
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 140;
			NPC.height = 176;
			NPC.aiStyle = -1; // IA própria

			NPC.damage = 82;
			NPC.defense = 40;
			NPC.lifeMax = 34000;
			NPC.knockBackResist = 0f;

			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.noGravity = false;
			NPC.noTileCollide = false;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = Item.buyPrice(gold: 15);

			Music = MusicID.Boss5;
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: true);
			Player player = Main.player[NPC.target];

			bool phase2 = NPC.life < NPC.lifeMax * Phase2LifeRatio;

			if (player.dead || !player.active) {
				NPC.velocity.X *= 0.95f;
				NPC.velocity.Y += 0.3f;
				NPC.timeLeft = 10;
				return;
			}

			bool grounded = NPC.velocity.Y == 0f;

			Timer++;
			NPC.spriteDirection = NPC.direction;

			switch (State) {
				case StateMarch:
					MarchState(player, grounded, phase2);
					break;

				case StateStomp:
					StompState(player, grounded, phase2);
					break;

				case StateThrow:
					ThrowState(player);
					break;

				case StateBeam:
					BeamState(player);
					break;

				case StateDash:
					DashState(player);
					break;
			}

			if (NPC.velocity.Y > 12f)
				NPC.velocity.Y = 12f;
		}

		/// <summary>Marcha do gigante; distribui os ataques pelo contador.</summary>
		private void MarchState(Player player, bool grounded, bool phase2) {
			float dir = player.Center.X > NPC.Center.X ? 1f : -1f;
			float speed = phase2 ? 6f : 4.2f;

			NPC.velocity.X += (dir * speed - NPC.velocity.X) * 0.08f;
			NPC.velocity.Y += 0.35f;

			if (grounded && NPC.collideX)
				NPC.velocity.Y = -13f;

			float duration = phase2 ? 210f : 300f;
			if (Timer < duration)
				return;

			// Ciclo fase 1: Pisão -> Arremesso -> Feixe.
			// Ciclo fase 2: Pisão -> Arremesso -> Feixe -> Investida.
			float pattern = AttackCounter % (phase2 ? 4f : 3f);
			AttackCounter++;

			if (pattern == 0f) {
				SetState(StateStomp);
			}
			else if (pattern == 1f) {
				SetState(StateThrow);
			}
			else if (pattern == 2f) {
				SetState(StateBeam);
			}
			else {
				SetState(StateDash);
			}
		}

		/// <summary>Salto de esmagamento: ondas de choque + chuva de pedras.</summary>
		private void StompState(Player player, bool grounded, bool phase2) {
			if (SubTimer == 0f) {
				NPC.velocity.X *= 0.85f;
				NPC.velocity.Y += 0.35f;

				if (Main.rand.NextBool(5))
					Dust.NewDust(NPC.Bottom - new Vector2(110f, 20f), 220, 20, DustID.Stone, 0f, -2f);

				if (Timer >= 45f && grounded) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					NPC.velocity.X = aim.X * 11f;
					NPC.velocity.Y = -17f;
					SubTimer = 1f;
					NPC.netUpdate = true;
				}
			}
			else if (SubTimer == 1f) {
				NPC.velocity.Y += 0.6f;

				if (grounded) {
					SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
					Fx.Burst(NPC.Bottom, 100f, 24, DustID.Stone, 4.5f);
					Fx.Shake(8f);

					if (Main.netMode != NetmodeID.MultiplayerClient) {
						// Ondas de choque em ambas as direções (herança do Guardião).
						Projectile.NewProjectile(NPC.GetSource_FromAI(),
							new Vector2(NPC.Center.X - 55f, NPC.Center.Y), new Vector2(-8f, 0f),
							ModContent.ProjectileType<OndaDeChoque>(), 56, 2f, Main.myPlayer);

						Projectile.NewProjectile(NPC.GetSource_FromAI(),
							new Vector2(NPC.Center.X + 55f, NPC.Center.Y), new Vector2(8f, 0f),
							ModContent.ProjectileType<OndaDeChoque>(), 56, 2f, Main.myPlayer);

						// Chuva de pedras sobre a cabeça do jogador.
						int rain = phase2 ? 6 : 4;
						for (int i = 0; i < rain; i++) {
							int x = (int)player.Center.X + Main.rand.Next(-220, 220);
							int y = (int)player.Center.Y - Main.rand.Next(380, 520);
							Vector2 fall = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), 2f);
							Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(x, y), fall,
								ModContent.ProjectileType<PedraLancada>(), 52, 1.5f, Main.myPlayer);
						}
					}

					SetState(StateMarch);
				}
			}

			if (Timer > 420f)
				SetState(StateMarch);
		}

		/// <summary>Arremessa rochedos em arco sobre o jogador.</summary>
		private void ThrowState(Player player) {
			NPC.velocity.X *= 0.9f;
			NPC.velocity.Y += 0.35f;

			if (Timer >= 45f) {
				Timer = 0f;
				SubTimer++;

				Fx.Ring(NPC.Center, 46f, 12, DustID.Stone, 1f);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					// Arco: ângulo alto, a gravidade da PedraLancada faz o resto.
					Vector2 aim = player.Center - NPC.Center;
					Vector2 arc = Vector2.Normalize(aim + new Vector2(0f, -160f)) * 11f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Top, arc,
						ModContent.ProjectileType<PedraLancada>(), 58, 1.5f, Main.myPlayer);
				}

				SoundEngine.PlaySound(SoundID.NPCHit42, NPC.Center);
			}

			if (SubTimer >= 3f)
				SetState(StateMarch);
		}

		/// <summary>Carrega o olho (telegrafe em anéis) e dispara leque de feixes.</summary>
		private void BeamState(Player player) {
			NPC.velocity.X *= 0.88f;
			NPC.velocity.Y += 0.35f;

			if (Timer < 60f) {
				// Telegrafe: anéis convergem para o olho.
				if (Timer % 12f == 0f)
					Fx.Ring(NPC.Center + new Vector2(NPC.spriteDirection * 40f, -50f), 60f - Timer * 0.6f, 12, DustID.Torch, 0.8f);

				if (Timer == 30f)
					SoundEngine.PlaySound(SoundID.Item15, NPC.Center);

				return;
			}

			if (Timer % 30f == 0f && SubTimer < 2f) {
				SubTimer++;

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					for (int i = -1; i <= 1; i++) {
						Vector2 vel = aim.RotatedBy(i * 0.2f) * 13f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<FeixeDoColosso>(), 60, 1.5f, Main.myPlayer);
					}
				}

				SoundEngine.PlaySound(SoundID.Item12, NPC.Center);
			}

			if (Timer >= 130f)
				SetState(StateMarch);
		}

		/// <summary>Investida travessia-terreno (apenas fase 2).</summary>
		private void DashState(Player player) {
			if (SubTimer == 0f) {
				NPC.velocity.X *= 0.8f;
				NPC.velocity.Y += 0.35f;

				if (Main.rand.NextBool(3))
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone,
						Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-2f, -0.5f));

				if (Timer % 10f == 0f)
					Fx.Ring(NPC.Center, 110f - (Timer * 1.4f) % 70f, 10, DustID.Torch, 0f);

				if (Timer >= 55f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					NPC.velocity = aim * 17f;
					NPC.noTileCollide = true;
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			else if (SubTimer == 1f) {
				if (Main.rand.NextBool(2))
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone,
						0f, 0f, 100, default, 1.3f);

				if (Timer >= 60f) {
					NPC.noTileCollide = false;
					NPC.velocity *= 0.3f;
					SetState(StateMarch);
				}
			}
		}

		private void SetState(float newState) {
			State = newState;
			Timer = 0f;
			SubTimer = 0f;
			NPC.netUpdate = true;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 30, 42));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SedaDoVazio>(), 1, 12, 18));

			// Primeiro acesso ao material endgame do mod.
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaOrigem>(), 1, 2, 4));

			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDoColosso>()));
		}

		public override void OnKill() {
			DownedBossSystem.downedColosso = true;

			string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.ColossoDowned");
			string chegadaText = Language.GetTextValue("Mods.EcosDoAbismo.Misc.ChegadaStart");
			var color = Palette.BossDowned;

			if (Main.netMode == NetmodeID.Server) {
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(chegadaText), Palette.UiAmber);
			}
			else {
				Main.NewText(text, color);
				Main.NewText(chegadaText, Palette.UiAmber);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int dustCount = NPC.life > 0 ? 7 : 45;

			for (int i = 0; i < dustCount; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone,
					hit.HitDirection * 2f, Main.rand.NextFloat(-2f, 2f), 0, default, 1.5f);
			}
		}
	}
}