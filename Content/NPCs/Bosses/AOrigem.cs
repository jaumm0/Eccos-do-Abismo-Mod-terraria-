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
	/// A Origem — o chefe final de "Ecos do Abismo".
	///
	/// O ponto onde o Vazio nasceu: uma ferida suspensa no ar que respira pó.
	/// Máquina de estados:
	///   - Lagrimas: chorro de lágrimas de Vazio com homing (pune distância);
	///   - Rasgos: leque de feixes retos atravessando a arena;
	///   - Cisma: mergulho brutal no alvo — o mundo se divide;
	///   - Silêncio: cobre o alvo em Escuridão e explode a volta em nova;
	///   - Arautos: convoca Arautos Fendidos (limite de 2);
	///   - Espiral (fase 2): rotações de lágrimas em raio crescente.
	///
	/// Abaixo de 55%: fase 2 — tudo acelera, e o Silêncio ganha pós-nova.
	/// </summary>
	[AutoloadBossHead]
	public class AOrigem : ModNPC
	{
		private const float Phase2LifeRatio = 0.55f;

		private const float StateHover = 0f;
		private const float StateSweep = 1f;
		private const float StateRift = 2f;
		private const float StateSilence = 3f;
		private const float StateHerald = 4f;
		private const float StateSpiral = 5f;

		private ref float State => ref NPC.ai[0];
		private ref float Timer => ref NPC.ai[1];
		private ref float AttackCounter => ref NPC.ai[2];
		private ref float SubTimer => ref NPC.ai[3];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 2;

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				PortraitScale = 0.7f,
				PortraitPositionXOverride = 0,
				PortraitPositionYOverride = 0
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Darkness] = true;
		}

		public override void SetDefaults() {
			NPC.width = 96;
			NPC.height = 96;
			NPC.aiStyle = -1; // IA própria

			NPC.damage = 92;
			NPC.defense = 42;
			NPC.lifeMax = 52000;
			NPC.knockBackResist = 0f;

			NPC.boss = true;
			NPC.npcSlots = 12f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath26;
			NPC.value = Item.buyPrice(gold: 25);

			Music = MusicID.LunarBoss;
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: true);
			Player player = Main.player[NPC.target];

			bool phase2 = NPC.life < NPC.lifeMax * Phase2LifeRatio;

			if (player.dead || !player.active) {
				NPC.velocity *= 0.92f;
				NPC.velocity.Y -= 0.25f;
				NPC.timeLeft = 10;
				return;
			}

			Timer++;
			NPC.spriteDirection = NPC.direction;

			// Corpo pulsante: 2 frames em respiração lenta.
			NPC.frameCounter++;
			if (NPC.frameCounter >= 30.0) {
				NPC.frameCounter = 0.0;
				NPC.frame.Y = (NPC.frame.Y + NPC.height) % (NPC.height * Main.npcFrameCount[Type]);
			}

			// Anel orbitante permanente dá a leitura do "girar".
			// (perf: spawn em tick alternado — 120 dusts concorrentes em vez de 240)
			if (Timer % 2f == 0f) {
				float orbitAngle = Timer * 0.06f;
				for (int i = 0; i < 2; i++) {
					Vector2 orbit = NPC.Center + orbitAngle.ToRotationVector2().RotatedBy(i * MathHelper.Pi) * 70f;
					Dust d = Dust.NewDustPerfect(orbit, DustID.Shadowflame, Vector2.Zero, 120, default, 1.2f);
					d.noGravity = true;
				}
			}

			switch (State) {
				case StateHover:
					HoverState(player, phase2);
					break;

				case StateSweep:
					SweepState(player);
					break;

				case StateRift:
					RiftState(player);
					break;

				case StateSilence:
					SilenceState(player);
					break;

				case StateHerald:
					HeraldState();
					break;

				case StateSpiral:
					SpiralState(phase2);
					break;
			}
		}

		/// <summary>Paira alto sobre o alvo e escolhe o próximo ataque.</summary>
		private void HoverState(Player player, bool phase2) {
			Vector2 anchor = player.Center + new Vector2(0f, -210f);
			NPC.velocity += (anchor - NPC.Center) * 0.010f;
			NPC.velocity *= 0.96f;

			if (Timer % 50f == 0f && Timer >= 50f) {
				Fx.Ring(NPC.Center, 40f, 12, DustID.Shadowflame, 1f);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 3; i++) {
						Vector2 vel = Main.rand.NextVector2Circular(2f, 2f) - Vector2.UnitY * 1.5f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<LagrimaDaOrigem>(), 54, 1f, Main.myPlayer, player.whoAmI);
					}
				}

				SoundEngine.PlaySound(SoundID.Item43, NPC.Center);
			}

			float duration = phase2 ? 160f : 220f;
			if (Timer < duration)
				return;

			// Fase 1: Lágrimas -> Rasgos -> Silêncio -> Arautos.
			// Fase 2: entra a Espiral e o Cisma.
			float pattern = AttackCounter % (phase2 ? 5f : 4f);
			AttackCounter++;

			if (pattern == 0f) {
				SetState(StateSweep);
			}
			else if (pattern == 1f) {
				SetState(phase2 ? StateRift : StateSweep);
			}
			else if (pattern == 2f) {
				SetState(StateSilence);
			}
			else if (pattern == 3f) {
				SetState(CountHeralds() < 2 && Main.netMode != NetmodeID.MultiplayerClient ? StateHerald : StateHover);
			}
			else {
				SetState(StateSpiral);
			}
		}

		/// <summary>Leque de feixes retos (Rasgos).</summary>
		private void SweepState(Player player) {
			NPC.velocity *= 0.93f;

			// Telegrafe: anéis fecham para o centro antes do disparo.
			if (Timer < 55f) {
				if (Timer % 11f == 0f)
					Fx.Ring(NPC.Center, 90f - (Timer * 1.2f) % 50f, 12, DustID.Shadowflame, 0.8f);
				return;
			}

			if ((Timer - 55f) % 25f == 0f && SubTimer < 2f) {
				SubTimer++;

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					for (int i = -2; i <= 2; i++) {
						Vector2 vel = aim.RotatedBy(i * 0.16f) * 13f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<RasgoDaOrigem>(), 58, 1f, Main.myPlayer);
					}
				}

				SoundEngine.PlaySound(SoundID.Item12, NPC.Center);
			}

			if (Timer >= 115f)
				SetState(StateHover);
		}

		/// <summary>Cisma: mergulho brutal que divide o espaço.</summary>
		private void RiftState(Player player) {
			if (SubTimer == 0f) {
				NPC.velocity *= 0.85f;

				if (Timer % 8f == 0f)
					Fx.Ring(NPC.Center, 80f - (Timer * 1.0f) % 50f, 10, DustID.Shadowflame, 0f);

				if (Timer >= 40f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					NPC.velocity = aim * 15f;
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item43, NPC.Center);
				}
			}
			else if (SubTimer == 1f) {
				if (Main.rand.NextBool(2)) {
					Vector2 offset = new Vector2(Main.rand.NextFloat(-30f, 30f), Main.rand.NextFloat(-30f, 30f));
					Dust d = Dust.NewDustPerfect(NPC.Center + offset, DustID.Shadowflame, Vector2.Zero, 90, default, 1.4f);
					d.noGravity = true;
				}

				if (Timer >= 55f)
					SetState(StateHover);
			}
		}

		/// <summary>Silêncio: Escuridão sobre o alvo, então nova radial.</summary>
		private void SilenceState(Player player) {
			NPC.velocity *= 0.92f;

			if (Timer == 30f) {
				// O mundo abafa: a tela "apaga" para o alvo.
				if (Main.netMode != NetmodeID.MultiplayerClient)
					player.AddBuff(BuffID.Darkness, 240);

				SoundEngine.PlaySound(SoundID.Item15, NPC.Center);

				// Warn do silêncio: anel denso fechando.
				for (int k = 0; k < 3; k++)
					Fx.Ring(NPC.Center + Main.rand.NextVector2Circular(40f, 40f), 50f, 14, DustID.Shadowflame, 1.2f);
			}

			if (Timer == 90f) {
				// Nova radial: 12 lágrimas em círculo completo.
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 12; i++) {
						float angle = ((float)i / 12f) * MathHelper.TwoPi;
						Vector2 vel = angle.ToRotationVector2() * 6f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<LagrimaDaOrigem>(), 50, 1f, Main.myPlayer, Main.myPlayer);
					}
				}

				Fx.Burst(NPC.Center, 120f, 30, DustID.Shadowflame, 4f);
				Fx.Shake(7f);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
			}

			if (Timer >= 130f)
				SetState(StateHover);
		}

		/// <summary>Convoca um par de Arautos Fendidos.</summary>
		private void HeraldState() {
			NPC.velocity *= 0.94f;

			if (Timer % 12f == 0f) {
				Vector2 offset = new Vector2(Main.rand.NextFloat(-50f, 50f), Main.rand.NextFloat(-50f, 50f));
				Fx.Ring(NPC.Center + offset, 30f, 10, DustID.Shadowflame, 1f);
			}

			if (Timer >= 50f) {
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 2; i++) {
						int x = (int)NPC.Center.X + (i == 0 ? -160 : 160);
						NPC.NewNPC(NPC.GetSource_FromAI(), x, (int)NPC.Center.Y, ModContent.NPCType<ArautoFendido>());
					}
				}

				SoundEngine.PlaySound(SoundID.NPCHit8, NPC.Center);
				SetState(StateHover);
			}
		}

		/// <summary>Espiral crescente de lágrimas (fase 2).</summary>
		private void SpiralState(bool phase2) {
			NPC.velocity *= 0.93f;
			NPC.velocity.Y += (float)System.Math.Sin(Timer * 0.1f) * 0.5f;

			if (Timer < 40f)
				return;

			if ((Timer - 40f) % 8f == 0f) {
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int arms = 6;
					for (int i = 0; i < arms; i++) {
						float angle = ((float)i / arms) * MathHelper.TwoPi + SubTimer * 0.4f;
						Vector2 vel = angle.ToRotationVector2() * 5.5f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<LagrimaDaOrigem>(), 52, 1f, Main.myPlayer, Main.myPlayer);
					}
				}

				SubTimer++;
			}

			if (Timer >= 40f + 8f * 7f)
				SetState(StateHover);
		}

		private void SetState(float newState) {
			State = newState;
			Timer = 0f;
			SubTimer = 0f;
			NPC.netUpdate = true;
		}

		private static int CountHeralds() {
			int count = 0;
			for (int i = 0; i < Main.maxNPCs; i++) {
				if (Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<ArautoFendido>())
					count++;
			}
			return count;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaOrigem>(), 1, 12, 18));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PoDaChegada>(), 1, 25, 40));

			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDaOrigem>()));
		}

		public override void OnKill() {
			DownedBossSystem.downedOrigem = true;

			string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.OrigemDowned");
			var color = Palette.BossDowned;

			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
			else
				Main.NewText(text, color);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int dustCount = NPC.life > 0 ? 6 : 50;

			for (int i = 0; i < dustCount; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame,
					hit.HitDirection * 2f, Main.rand.NextFloat(-2f, 2f), 0, default, 1.4f);
			}
		}
	}
}