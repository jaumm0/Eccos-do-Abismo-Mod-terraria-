using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.BossItems;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.NPCs.Enemies;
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
	/// A Rainha do Vazio — segundo chefe de "Ecos do Abismo" (mid-game).
	///
	/// Mãe dos parasitas, voa entre funduras e tratos Vazios. Máquina de
	/// estados:
	///   - Pairar: orbita o jogador soltando esporos com homing fraco;
	///   - Investida aérea: congela, telegrafa e mergulha na direção do alvo;
	///   - Desova: conjura Parasitas Negros (limite de 4 vivos);
	///   - Espiral (fase 2): anéis giratórios de esporos em leque.
	///
	/// Abaixo de 55% entra na fase 2: mais veloz, espiral e investidas duplas.
	/// </summary>
	[AutoloadBossHead]
	public class RainhaDoVazio : ModNPC
	{
		private const float Phase2LifeRatio = 0.55f;

		private const float StateHover = 0f;
		private const float StateSwoop = 1f;
		private const float StateBrood = 2f;
		private const float StateSpiral = 3f;

		private ref float State => ref NPC.ai[0];
		private ref float Timer => ref NPC.ai[1];
		private ref float AttackCounter => ref NPC.ai[2];
		private ref float SubTimer => ref NPC.ai[3];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 5;

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				PortraitScale = 0.9f,
				PortraitPositionXOverride = 0,
				PortraitPositionYOverride = 0
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 76;
			NPC.height = 84;
			NPC.aiStyle = -1; // IA própria

			NPC.damage = 64;
			NPC.defense = 26;
			NPC.lifeMax = 24000;
			NPC.knockBackResist = 0f;

			NPC.boss = true;
			NPC.npcSlots = 8f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath26;
			NPC.value = Item.buyPrice(gold: 10);

			Music = MusicID.Boss3;
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: true);
			Player player = Main.player[NPC.target];

			bool phase2 = NPC.life < NPC.lifeMax * Phase2LifeRatio;

			if (player.dead || !player.active) {
				NPC.velocity *= 0.92f;
				NPC.velocity.Y -= 0.2f;
				NPC.timeLeft = 10;
				return;
			}

			Timer++;
			NPC.spriteDirection = NPC.direction;

			// Asas em movimento contínuo (5 frames em carrossel).
			NPC.frameCounter++;
			if (NPC.frameCounter >= 6.0) {
				NPC.frameCounter = 0.0;
				NPC.frame.Y = (NPC.frame.Y + NPC.height) % (NPC.height * Main.npcFrameCount[Type]);
			}

			switch (State) {
				case StateHover:
					HoverState(player, phase2);
					break;

				case StateSwoop:
					SwoopState(player);
					break;

				case StateBrood:
					BroodState();
					break;

				case StateSpiral:
					SpiralState(player);
					break;
			}
		}

		/// <summary>Paira em órbita e atira esporos; escolhe o próximo ataque.</summary>
		private void HoverState(Player player, bool phase2) {
			float side = player.Center.X > NPC.Center.X ? -1f : 1f;
			Vector2 anchor = player.Center + new Vector2(side * 230f, -150f);

			NPC.velocity += (anchor - NPC.Center) * 0.012f;
			NPC.velocity *= 0.96f;
			NPC.velocity.X += (float)System.Math.Sin(Timer * 0.08f) * 0.15f;

			if (Timer % 46f == 0f && Timer >= 46f) {
				Fx.Ring(NPC.Center, 34f, 10, DustID.Web, 1f);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					for (int i = -2; i <= 2; i++) {
						Vector2 vel = aim.RotatedBy(i * 0.22f) * (phase2 ? 5.5f : 4.5f);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<EsporoDoVazio>(), 46, 1f, Main.myPlayer, player.whoAmI);
					}
				}

				SoundEngine.PlaySound(SoundID.Item43, NPC.Center);
			}

			float duration = phase2 ? 170f : 230f;
			if (Timer < duration)
				return;

			// Ciclo phase 1: Investida -> Desova -> Pairar.
			// Ciclo phase 2: Investida -> Desova -> Espiral.
			float pattern = AttackCounter % 3f;
			AttackCounter++;

			if (pattern == 0f) {
				SetState(StateSwoop);
			}
			else if (pattern == 1f) {
				if (CountParasites() < 4)
					SetState(StateBrood);
				else
					SetState(StateSwoop);
			}
			else if (phase2) {
				SetState(StateSpiral);
			}
			else {
				SetState(StateSwoop);
			}
		}

		/// <summary>Telegrafa e mergulha na direção do jogador.</summary>
		private void SwoopState(Player player) {
			if (SubTimer == 0f) {
				// Congela no ar e vibra antes do mergulho.
				NPC.velocity *= 0.85f;
				NPC.velocity.Y += (float)System.Math.Sin(Timer * 0.2f) * 0.6f;

				if (Timer % 8f == 0f)
					Fx.Ring(NPC.Center, 70f - (Timer * 1.1f) % 44f, 8, DustID.Web, 0f);

				if (Timer >= 38f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					NPC.velocity = aim * (NPC.life < NPC.lifeMax * Phase2LifeRatio ? 13f : 11f);
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item43, NPC.Center);
				}
			}
			else if (SubTimer == 1f) {
				if (Timer % 2 == 0) {
					Vector2 offset = new Vector2(Main.rand.NextFloat(-20f, 20f), Main.rand.NextFloat(-16f, 16f));
					Dust d = Dust.NewDustPerfect(NPC.Center + offset, DustID.Web, Vector2.Zero, 90, default, 1.2f);
					d.noGravity = true;
				}

				if (Timer >= 55f)
					SetState(StateHover);
			}

			if (Timer > 420f)
				SetState(StateHover);
		}

		/// <summary>Desova um ninho de Parasitas Negros.</summary>
		private void BroodState() {
			NPC.velocity *= 0.94f;
			NPC.velocity.Y += (float)System.Math.Sin(Timer * 0.15f) * 0.4f;

			if (Timer % 14f == 0f) {
				Vector2 offset = new Vector2(Main.rand.NextFloat(-40f, 40f), Main.rand.NextFloat(0f, 30f));
				Fx.Ring(NPC.Center + offset, 30f, 8, DustID.Web, 1f);
			}

			if (Timer >= 50f) {
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 3; i++) {
						int x = (int)NPC.Center.X + Main.rand.Next(-60, 60);
						int y = (int)NPC.Center.Y + Main.rand.Next(0, 40);
						NPC.NewNPC(NPC.GetSource_FromAI(), x, y, ModContent.NPCType<ParasitaNegro>());
					}
				}

				SoundEngine.PlaySound(SoundID.NPCHit8, NPC.Center);
				SetState(StateHover);
			}
		}

		/// <summary>Espiral giratória de leques de esporos (só fase 2).</summary>
		private void SpiralState(Player player) {
			NPC.velocity *= 0.93f;
			NPC.velocity.Y += (float)System.Math.Sin(Timer * 0.1f) * 0.5f;

			// Pausa dramática antes do primeiro leque.
			if (Timer < 36f) {
				if (Timer % 6f == 0f)
					Fx.Ring(NPC.Center, 40f + (Timer * 1.5f) % 40f, 10, DustID.Web, 0.8f);
				return;
			}

			if ((Timer - 36f) % 9f == 0f) {
				// Leque girando: cada voléia desloca meia fatia de círculo.
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 10; i++) {
						float angle = ((float)i / 10f) * MathHelper.TwoPi + SubTimer * 0.32f;
						Vector2 vel = angle.ToRotationVector2() * 5f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<EsporoDoVazio>(), 44, 1f, Main.myPlayer, Main.myPlayer);
					}
				}

				SubTimer++;
				if (SubTimer % 2f == 0f)
					SoundEngine.PlaySound(SoundID.Item32, NPC.Center);
			}

			// 5 leques e volta a pairar.
			if (Timer >= 36f + 9f * 5f)
				SetState(StateHover);
		}

		private void SetState(float newState) {
			State = newState;
			Timer = 0f;
			SubTimer = 0f;
			NPC.netUpdate = true;
		}

		private static int CountParasites() {
			int count = 0;
			for (int i = 0; i < Main.maxNPCs; i++) {
				if (Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<ParasitaNegro>())
					count++;
			}
			return count;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 20, 30));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SedaDoVazio>(), 1, 7, 12));

			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDaRainha>()));
		}

		public override void OnKill() {
			DownedBossSystem.downedRainha = true;

			string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.RainhaDowned");
			var color = Palette.BossDowned;

			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
			else
				Main.NewText(text, color);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int dustCount = NPC.life > 0 ? 5 : 35;

			for (int i = 0; i < dustCount; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Web,
					hit.HitDirection * 2f, Main.rand.NextFloat(-2f, 2f), 0, default, 1.2f);
			}
		}
	}
}