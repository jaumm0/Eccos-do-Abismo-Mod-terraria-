using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Items.BossItems;
using EcosDoAbismo.Content.Items.Eirik;
using EcosDoAbismo.Content.Items.FenrirRewards;
using EcosDoAbismo.Content.Items.Fimbulwinter;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles.FenrirCombat;
using EcosDoAbismo.Content.Projectiles.Fimbulwinter;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	[AutoloadBossHead]
	public class Fenrir : ModNPC
	{
		private enum Attack { Hunt, Bite, Claws, Dash, Leap, Breath, BreakChains, Storm, Pack, AncientWave, Sun, Death, GleipnirRing }
		private const int FrameWidth = 448, FrameHeight = 320, FeetY = 294;
		private const int SunWarning = 80;
		private const int BreathFirstShot = 40, BreathShotInterval = 12, BreathLastShot = 76;
		private const int DashStart = 33, DashBrake = 58, DashRecovery = 75, DashEnd = 81;
		private const int SunDistance = 1600;
		private const int BaseDamage = 95;
		private static readonly Attack[] ChainedAttacks = { Attack.Bite, Attack.Leap, Attack.Breath, Attack.Claws, Attack.Dash };
		private static readonly Attack[] UnboundAttacks = { Attack.Storm, Attack.Dash, Attack.Pack, Attack.AncientWave, Attack.Claws };
		private static readonly Attack[] FinalAttacks = { Attack.Sun, Attack.Dash, Attack.GleipnirRing, Attack.AncientWave, Attack.Leap };
		private Attack State => (Attack)(int)NPC.ai[0];
		private int Tick => (int)NPC.ai[1];
		internal int Phase => Math.Max(1, (int)NPC.ai[3]);
		internal bool DefeatAnimationPlaying => State == Attack.Death;
		internal bool CastingGleipnirRing => State == Attack.GleipnirRing;
		private Vector2 Aim => NPC.ai[2].ToRotationVector2();
		private Vector2 Muzzle => NPC.Center + new Vector2(Aim.X >= 0 ? 124f : -124f, -10f);
		private bool Authority => Main.netMode != NetmodeID.MultiplayerClient;
		private int nextAttack;
		private int hurtFrames;
		private int fadeTicks;
		private bool finishingDeath;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { PortraitScale = .5f });
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frozen] = true;
		}

		public override void SetDefaults() {
			NPC.width = 280;
			NPC.height = 144;
			NPC.damage = BaseDamage;
			NPC.defense = 40;
			NPC.lifeMax = 25000;
			NPC.aiStyle = -1;
			NPC.boss = true;
			NPC.npcSlots = 12f;
			NPC.knockBackResist = 0f;
			NPC.value = Item.buyPrice(gold: 28);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			Music = MusicLoader.GetMusicSlot(Mod, "Content/Music/Fimbulwinter");
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			int solo = Main.masterMode ? 50000 : 37500;
			NPC.lifeMax = (int)(solo * balance);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
			entry.Info.Add(new FlavorTextBestiaryInfoElement(FimbulwinterSystem.TextPrefix + "BestiaryFenrir"));
		}

		public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) {
			int nextPhaseLife = Phase switch { 1 => (int)Math.Ceiling(NPC.lifeMax * .5), 2 => (int)Math.Ceiling(NPC.lifeMax * .15), _ => 0 };
			if (nextPhaseLife > 0)
				modifiers.SetMaxDamage(Math.Max(1, NPC.life - nextPhaseLife));
		}

		public override void OnSpawn(IEntitySource source) {
			if (Authority && (FimbulwinterSystem.Wave != FimbulwinterSystem.FinalWave || source is not EntitySource_WorldEvent))
				NPC.active = false;
		}

		internal static int PhaseForHealth(float ratio) => ratio <= .15f ? 3 : ratio <= .5f ? 2 : 1;

		public override void AI() {
			if (FimbulwinterSystem.Wave != FimbulwinterSystem.FinalWave) {
				NPC.EncourageDespawn(10);
				return;
			}
			if (hurtFrames > 0)
				hurtFrames--;
			NPC.ai[1]++;
			if (State == Attack.Death) {
				NPC.velocity.X *= .8f;
				if (Tick >= 96 && Authority) {
					finishingDeath = true;
					NPC.dontTakeDamage = false;
					NPC.life = 0;
					NPC.checkDead();
				}
				return;
			}

			NPC.TargetClosest(faceTarget: false);
			Player target = Main.player[NPC.target];
			if (!FimbulwinterSystem.InArena(target)) {
				if (++fadeTicks >= 300)
					NPC.EncourageDespawn(10);
				NPC.velocity.X *= .88f;
				return;
			}
			fadeTicks = 0;
			NPC.timeLeft = 750;

			int healthPhase = PhaseForHealth(NPC.life / (float)NPC.lifeMax);
			if (Authority && healthPhase > Phase && State != Attack.BreakChains) {
				NPC.ai[3] = Phase + 1;
				nextAttack = 0;
				Begin(Phase == 2 ? Attack.BreakChains : Attack.Sun, target);
				FimbulwinterSystem.Announce(Phase == 2 ? "PhaseBreak" : "PhaseRagnarok");
			}

			bool sun = State == Attack.Sun;
			NPC.noGravity = sun;
			NPC.dontTakeDamage = State == Attack.BreakChains && Tick < 52;
			NPC.spriteDirection = NPC.direction;

			if (!Main.dedServ) {
				Lighting.AddLight(NPC.Center, Phase == 1 ? new Vector3(.14f, .32f, .70f) : new Vector3(.70f, .17f, .28f));
				if (State is Attack.Sun or Attack.Storm or Attack.BreakChains or Attack.Breath)
					FenrirEffects.Charge(Muzzle, Phase > 1);
			}

			switch (State) {
				case Attack.Hunt:
					NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;
					NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, NPC.direction * (Phase == 3 ? 10.4f : Phase == 2 ? 8.0f : 5.9f), .11f);
					if (NPC.collideX && NPC.velocity.Y == 0f)
						NPC.velocity.Y = -11f;
					if (Authority && Tick >= (Phase == 3 ? 35 : Phase == 2 ? 55 : 76)) {
						Attack[] pool = Phase == 3 ? FinalAttacks : Phase == 2 ? UnboundAttacks : ChainedAttacks;
						Begin(pool[nextAttack++ % pool.Length], target);
					}
					return;
				case Attack.Bite:
					Brake();
					if (Tick == 23) {
						NPC.velocity.X = NPC.direction * 9f;
						Shoot<GarraGlacial>(Muzzle, Aim * 10f, 40);
					}
					break;
				case Attack.Claws:
					Brake();
					if (Tick is 30 or 43)
						Shoot<GarraGlacial>(Muzzle, Aim.RotatedBy(Tick == 30 ? -.18 : .12) * 12f, 43);
					break;
				case Attack.Dash:
					if (Tick >= DashStart && Tick < DashBrake)
						NPC.velocity.X = NPC.direction * (Phase == 3 ? 22f : 18f);
					else
						Brake();
					DashDust();
					break;
				case Attack.Leap:
					if (Tick == 27)
						NPC.velocity = new Vector2(NPC.direction * 10f, -13.5f);
					else if (Tick < 27 || NPC.velocity.Y == 0f)
						Brake();
					if (Tick == 71 || Tick > 48 && NPC.collideY && NPC.localAI[0] == 0f) {
						if (NPC.localAI[0] == 0f)
							Pillars(NPC.Bottom, 3, 5);
						NPC.localAI[0] = 1f;
					}
					break;
				case Attack.Breath:
					Brake();
					if (Tick >= BreathFirstShot && Tick <= BreathLastShot && (Tick - BreathFirstShot) % BreathShotInterval == 0)
						Fan<SoproDeFenrir>(Muzzle, Aim, 3, .18f, 11f, 39);
					break;
				case Attack.BreakChains:
					Brake();
					if (Tick == 43)
						FenrirEffects.Impact(NPC.Center, true);
					break;
				case Attack.Storm:
					Brake();
					if (Tick is 44 or 66)
						Pillars(target.Bottom, 5, 5);
					break;
				case Attack.Pack:
					Brake();
					if (Tick == 52)
						SummonPack();
					break;
				case Attack.AncientWave:
					Brake();
					if (Tick is 42 or 60)
						Fan<GarraGlacial>(Muzzle, Aim, Phase == 3 ? 7 : 5, .44f, 12f, 46);
					break;
				case Attack.Sun:
					NPC.velocity = Vector2.Zero;
					if (Tick == SunWarning) {
						FenrirEffects.Impact(Muzzle, true);
						Shoot<OndaDoSol>(Muzzle, Aim * 19f, 62);
					}
					break;
				case Attack.GleipnirRing:
					NPC.velocity.X = 0f;
					if (Authority && Tick == 1) {
						Vector2 opening = new Vector2(NPC.direction, -.72f).SafeNormalize(Vector2.UnitX);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, opening,
							ModContent.ProjectileType<AnelDeGleipnir>(), AnelDeGleipnir.Damage, 1f, Main.myPlayer, NPC.whoAmI + 1);
					}
					break;
			}

			int duration = State switch {
				Attack.Bite => 52, Attack.Claws => 70, Attack.Dash => DashEnd, Attack.Leap => 105, Attack.Breath => 101,
				Attack.BreakChains => 75, Attack.Storm => 98, Attack.Pack => 92, Attack.AncientWave => 87,
				Attack.Sun => 120, Attack.GleipnirRing => AnelDeGleipnir.Lifetime + 12, _ => 85
			};
			if (Authority && Tick >= duration)
				Begin(Attack.Hunt, target);
		}

		private void Brake() => NPC.velocity.X *= .82f;

		private void DashDust() {
			if (Main.dedServ || !NPC.collideY || NPC.collideX || Tick < DashStart || Tick >= DashBrake + 9 || Tick % 3 != 0)
				return;

			bool braking = Tick >= DashBrake;
			float paw = braking ? 92f : -72f;
			Vector2 contact = NPC.Bottom + new Vector2(NPC.direction * paw, -3f);
			for (int i = 0; i < (braking ? 4 : 2); i++) {
				Vector2 velocity = new(-NPC.direction * Main.rand.NextFloat(2f, 6f), -Main.rand.NextFloat(.6f, 2.8f));
				Dust dust = Dust.NewDustPerfect(contact + Main.rand.NextVector2Circular(12f, 2f),
					i % 2 == 0 ? DustID.Snow : DustID.IceTorch, velocity, Scale: braking ? 1.25f : .95f);
				dust.noGravity = true;
			}
		}

		private void Begin(Attack attack, Player target) {
			NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;
			Vector2 mouth = NPC.Center + new Vector2(NPC.direction * 124f, -10f);
			Vector2 aim = target.Center - mouth;
			// Preserve the firing side when a player is already inside the wolf's silhouette.
			if (Math.Sign(aim.X) != NPC.direction)
				aim.X = NPC.direction * 24f;
			NPC.ai[0] = (int)attack;
			NPC.ai[1] = 0;
			NPC.ai[2] = aim.ToRotation();
			NPC.localAI[0] = 0f;
			NPC.netUpdate = true;
		}

		private void Shoot<T>(Vector2 from, Vector2 velocity, int damage) where T : ModProjectile {
			if (Authority)
				Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<T>(),
					damage, 1f, Main.myPlayer);
		}

		private void Fan<T>(Vector2 origin, Vector2 aim, int count, float spread, float speed, int damage) where T : ModProjectile {
			if (!Authority)
				return;
			for (int i = 0; i < count; i++)
				Shoot<T>(origin, aim.RotatedBy(MathHelper.Lerp(-spread, spread, i / (float)(count - 1))) * speed, damage);
		}

		private void Pillars(Vector2 feet, int count, int spacing) {
			if (!Authority)
				return;
			Point origin = feet.ToTileCoordinates();
			for (int i = 0; i < count; i++) {
				int x = origin.X + (i - count / 2) * spacing;
				for (int y = origin.Y - 6; y < origin.Y + 18; y++) {
					if (!WorldGen.InWorld(x, y, 10) || !WorldGen.SolidTile(x, y))
						continue;
					Shoot<PilarDaNevasca>(new Vector2(x * 16f + 8f, y * 16f - 39f), Vector2.Zero, 44);
					break;
				}
			}
		}

		private void SummonPack() {
			if (!Authority)
				return;
			int type = ModContent.NPCType<FenrirLoboEspiritual>();
			int count = 2 - NPC.CountNPCS(type);
			for (int i = 0; i < count; i++) {
				int id = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + (i == 0 ? 80 : -80),
					(int)NPC.Center.Y - 26, type);
				if (id >= Main.maxNPCs)
					break;
				NPC wolf = Main.npc[id];
				wolf.life = wolf.lifeMax = Main.expertMode ? 780 : 480;
				wolf.damage = 42;
				wolf.defense = 16;
				wolf.netUpdate = true;
			}
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) =>
			State is not (Attack.Death or Attack.BreakChains or Attack.Sun) && FimbulwinterSystem.InArena(target);

		public override bool CheckDead() {
			if (finishingDeath)
				return true;
			NPC.life = 1;
			NPC.dontTakeDamage = true;
			NPC.noGravity = false;
			NPC.ai[0] = (int)Attack.Death;
			NPC.ai[1] = 0;
			NPC.netUpdate = true;
			if (!Main.dedServ)
				FenrirEffects.Impact(NPC.Center, false);
			return false;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (!Main.dedServ && State == Attack.Hunt)
				hurtFrames = 12;
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			(string name, int count, int index) = DrawPose();
			Texture2D sprite = ModContent.Request<Texture2D>("EcosDoAbismo/Content/NPCs/Bosses/FenrirArt/Fenrir_" + name).Value;
			Rectangle source = new(0, Math.Clamp(index, 0, count - 1) * FrameHeight, FrameWidth, FrameHeight);
			SpriteEffects flip = NPC.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Vector2 foot = NPC.Bottom - screenPos + new Vector2(0, NPC.gfxOffY);
			Vector2 pivot = new(FrameWidth / 2f, FeetY);

			if (State == Attack.Sun && Tick < SunWarning)
				FenrirEffects.DrawSunWarning(spriteBatch, Muzzle - screenPos, Aim, SunDistance, Tick / (float)SunWarning);
			if (Phase >= 2 && State != Attack.Death)
				FenrirEffects.DrawAura(spriteBatch, NPC.Center - screenPos, Phase == 3);
			if (State == Attack.Dash && Tick >= DashStart && Tick < DashBrake && !NPC.collideX) {
				int priorTick = Tick - 3;
				if (priorTick >= DashStart) {
					Rectangle trailingSource = new(0, DashFrame(priorTick) * FrameHeight, FrameWidth, FrameHeight);
					spriteBatch.Draw(sprite, foot - new Vector2(NPC.velocity.X * 3f, 0), trailingSource,
						new Color(98, 167, 240, 0) * .09f, 0f, pivot, 1f, flip, 0f);
				}
			}
			spriteBatch.Draw(sprite, foot, source, Color.Lerp(drawColor, Color.White, .38f), 0f, pivot, 1f, flip, 0f);
			return false;
		}

		private (string, int, int) DrawPose() => State switch {
			Attack.Death => ("Death", 8, Tick / 12),
			Attack.Bite => ("Bite", 6, Tick / 7),
			Attack.Claws => ("Claw", 4, Tick / 12),
			Attack.Dash when Tick >= DashRecovery => ("Idle", 6, 0),
			Attack.Dash => ("DashV2", 7, DashFrame(Tick)),
			Attack.Leap => ("Jump", 8, Tick / 12),
			Attack.Breath or Attack.Sun => DrawBreathPose(),
			Attack.GleipnirRing => ("Howl", 8, Tick / 9),
			Attack.BreakChains or Attack.Storm or Attack.Pack or Attack.AncientWave =>
				Phase >= 2 ? ("Enraged", 6, Tick / 12) : ("Howl", 8, Tick / 10),
			_ when hurtFrames > 0 => ("Hurt", 4, (12 - hurtFrames) / 3),
			_ when Math.Abs(NPC.velocity.Y) > .3f => ("Jump", 8, NPC.velocity.Y < 0 ? 2 : 5),
			_ when Math.Abs(NPC.velocity.X) > 4 => ("Run", 8, (int)(Main.GameUpdateCount / 4 % 8)),
			_ when Math.Abs(NPC.velocity.X) > .8f => ("Walk", 8, (int)(Main.GameUpdateCount / 6 % 8)),
			_ when Phase > 1 => ("Enraged", 6, (int)(Main.GameUpdateCount / 9 % 6)),
			_ => ("Idle", 6, (int)(Main.GameUpdateCount / 12 % 6))
		};

		private static int DashFrame(int tick) {
			if (tick < DashStart - 5)
				return 0;
			if (tick < DashStart)
				return 1;
			if (tick >= DashBrake)
				return 6;

			return 2 + (tick - DashStart) / 3 % 4;
		}

		private (string, int, int) DrawBreathPose() {
			int firstShot = State == Attack.Sun ? SunWarning : BreathFirstShot;
			int lastShot = State == Attack.Sun ? SunWarning : BreathLastShot;
			int recovery = State == Attack.Sun ? 27 : 17;
			if (Tick < 10 || Tick >= lastShot + recovery)
				return ("Idle", 6, 0);

			if (Tick < firstShot)
				return ("BreathV2", 3, 0);

			int shotTick = Tick >= lastShot
				? lastShot
				: firstShot + (Tick - firstShot) / BreathShotInterval * BreathShotInterval;
			int hold = State == Attack.Sun ? 10 : 7;
			return ("BreathV2", 3, Tick - shotTick < hold ? 1 : 2);
		}

		public override void ModifyNPCLoot(NPCLoot loot) {
			loot.Add(new DropPerPlayerOnThePlayer(EirikWare.TypeOf("CoracaoDeFenrir"), 1, 1, 1, null));
			loot.Add(ItemDropRule.Common(ModContent.ItemType<AlmaDaFeraPrimordial>(), 1, 7, 11));
			loot.Add(ItemDropRule.Common(ModContent.ItemType<AlmaDoFenrir>(), 1, 10, 15));
			loot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 25, 40));
			loot.Add(ItemDropRule.Common(ModContent.ItemType<SeloDoInverno>(), 1, 8, 12));
			loot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<PresaDoRagnarok>(), ModContent.ItemType<GarrasDeGleipnir>(),
				ModContent.ItemType<UivoDoFimbulwinter>(), ModContent.ItemType<ArcoDoDevorador>(), ModContent.ItemType<CajadoDaMatilha>()));
			loot.Add(ItemDropRule.Common(ModContent.ItemType<FilhoteDeFenrir>(), 8));
			loot.Add(ItemDropRule.Common(ModContent.ItemType<CorrenteDeGleipnir>(), 4));
			loot.Add(ItemDropRule.Common(ModContent.ItemType<TrofeuDeFenrir>(), 10));
			loot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDoFenrir>()));
		}

		public override void OnKill() {
			if (!Authority || FimbulwinterSystem.Wave != FimbulwinterSystem.FinalWave)
				return;
			DownedBossSystem.downedFenrir = true;
			ModContent.GetInstance<FimbulwinterSystem>().ReportKill(Type);
		}
	}
}
