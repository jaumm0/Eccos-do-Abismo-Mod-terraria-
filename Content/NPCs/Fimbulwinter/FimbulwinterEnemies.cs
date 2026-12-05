using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Items.Fimbulwinter;
using EcosDoAbismo.Content.Projectiles.Fimbulwinter;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Fimbulwinter
{
	public abstract class FimbulwinterEnemy : ModNPC
	{
		protected abstract int MaxLife { get; }
		protected abstract int Damage { get; }
		protected abstract int Defense { get; }
		protected abstract int HitboxWidth { get; }
		protected abstract int HitboxHeight { get; }
		private const int FrameCount = 9;
		protected virtual bool Airborne => false;
		protected virtual float Resistance => .25f;
		public override string Texture => $"EcosDoAbismo/Content/NPCs/Fimbulwinter/Animation/{Name}";

		protected int Tick => (int)NPC.ai[0];
		protected bool Server => Main.netMode != NetmodeID.MultiplayerClient;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = FrameCount;
			NPCID.Sets.CantTakeLunchMoney[Type] = true;
		}

		public override void SetDefaults() {
			NPC.width = HitboxWidth;
			NPC.height = HitboxHeight;
			NPC.lifeMax = MaxLife;
			NPC.damage = Damage;
			NPC.defense = Defense;
			NPC.knockBackResist = Resistance;
			NPC.noGravity = Airborne;
			NPC.aiStyle = -1;
			NPC.HitSound = SoundID.NPCHit2;
			NPC.DeathSound = SoundID.NPCDeath2;
			NPC.value = Item.buyPrice(silver: 8);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
			entry.Info.Add(new FlavorTextBestiaryInfoElement(FimbulwinterSystem.TextPrefix + "Bestiary" + Name));
		}

		public sealed override void AI() {
			if (!FimbulwinterSystem.Active) {
				NPC.EncourageDespawn(10);
				return;
			}
			NPC.TargetClosest();
			Player player = Main.player[NPC.target];
			if (!FimbulwinterSystem.InArena(player)) {
				NPC.EncourageDespawn(90);
				return;
			}
			NPC.spriteDirection = player.Center.X >= NPC.Center.X ? -1 : 1;
			NPC.ai[0]++;
			Fight(player);
			if (!Main.dedServ)
				Lighting.AddLight(NPC.Center, new Vector3(.12f, .34f, .57f));
		}
		protected abstract void Fight(Player player);

		protected void Rewind(int cycle) {
			if (Tick >= cycle)
				NPC.ai[0] = 0;
		}
		protected bool See(Player player) => Collision.CanHitLine(NPC.Center, 1, 1, player.Center, 1, 1);

		protected void Walk(Player target, float speed, float acceleration, float jump = 6f) {
			float side = target.Center.X >= NPC.Center.X ? 1f : -1f;
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, side * speed, acceleration);
			if (NPC.velocity.Y == 0f && (NPC.collideX || target.Center.Y < NPC.Center.Y - 55f &&
				Math.Abs(target.Center.X - NPC.Center.X) < 170f))
				NPC.velocity.Y = -jump;
		}

		protected void Hover(Player player, float horizontal, float vertical, float speed) {
			float side = NPC.Center.X < player.Center.X ? -1f : 1f;
			Vector2 point = player.Center + new Vector2(horizontal * side, vertical);
			Vector2 desired = (point - NPC.Center).SafeNormalize(Vector2.Zero) *
				Math.Min(speed, Vector2.Distance(point, NPC.Center) / 18f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, .11f);
			if (NPC.collideX)
				NPC.velocity.Y -= .6f;
		}

		protected void Volley(Player target, int type, int count, float speed, float spread) {
			if (!Server || !See(target))
				return;
			Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * speed;
			for (int i = 0; i < count; i++) {
				float angle = count > 1 ? MathHelper.Lerp(-spread, spread, i / (float)(count - 1)) : 0f;
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, aim.RotatedBy(angle), type,
					Damage / 2, 1f, Main.myPlayer);
			}
		}

		protected void Pillars(Player target, int count, int spacing) {
			if (!Server)
				return;
			Point tiles = target.Bottom.ToTileCoordinates();
			for (int i = 0; i < count; i++) {
				int x = tiles.X + (i - count / 2) * spacing;
				for (int y = tiles.Y - 5; y < tiles.Y + 14; y++) {
					if (!WorldGen.InWorld(x, y, 10) || !WorldGen.SolidTile(x, y))
						continue;
					Vector2 spot = new Vector2(x * 16f + 8f, y * 16f - 39f);
					if (!Collision.SolidCollision(spot - new Vector2(10f, 30f), 20, 60))
						Projectile.NewProjectile(NPC.GetSource_FromAI(), spot, Vector2.Zero,
							ModContent.ProjectileType<PilarDaNevasca>(), Damage / 2, 1f, Main.myPlayer);
					break;
				}
			}
		}

		protected void Telegraph(float amount = 1f) {
			if (!Main.dedServ && Main.GameUpdateCount % 3 == 0) {
				Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.BlueTorch, 0f, -1f, Scale: amount);
				dust.noGravity = true;
			}
		}

		protected virtual int AttackFrame() => -1;

		protected int AttackPose(int strike, int windup, int hold = 7, int followThrough = 7) {
			int offset = Tick - strike;
			if (offset < -windup || offset >= hold + followThrough + 6)
				return -1;
			if (offset < 0)
				return 5;
			if (offset < hold)
				return 6;
			return offset < hold + followThrough ? 7 : 8;
		}

		public override void FindFrame(int frameHeight) {
			int frame = NPC.IsABestiaryIconDummy ? 0 : AttackFrame();
			if (frame < 0) {
				float speed = Math.Abs(NPC.velocity.X);
				frame = 0;
				if (Airborne || speed > .25f) {
					NPC.frameCounter = (NPC.frameCounter + .85 + Math.Min(speed, 9f) * .12) % 24d;
					frame = 1 + (int)(NPC.frameCounter / 6d);
				}
			}
			NPC.frame.Y = frame * frameHeight;
		}

		public override void OnKill() => ModContent.GetInstance<FimbulwinterSystem>().ReportKill(Type);
	}

	public class Draugr : FimbulwinterEnemy
	{
		private const int LungeTick = 55;
		protected override int MaxLife => 180;
		protected override int Damage => 25;
		protected override int Defense => 10;
		protected override int HitboxWidth => 28;
		protected override int HitboxHeight => 53;
		protected override int AttackFrame() {
			if (Tick < LungeTick && (!NPC.HasValidTarget ||
				Vector2.DistanceSquared(Main.player[NPC.target].Center, NPC.Center) >= 100f * 100f))
				return -1;
			return AttackPose(LungeTick, 15, 8, 5);
		}
		protected override void Fight(Player player) {
			if (Vector2.DistanceSquared(player.Center, NPC.Center) < 100f * 100f && Tick >= LungeTick - 15 && Tick < LungeTick) {
				NPC.velocity.X *= .82f;
				Telegraph();
			}
			else {
				Walk(player, Tick >= LungeTick && Tick < 69 ? 4.7f : 2.5f, .23f);
			}
			Rewind(81);
		}
	}

	public class LoboDeNiflheim : FimbulwinterEnemy
	{
		private const int BreathTick = 99;
		protected override int MaxLife => 250;
		protected override int Damage => 32;
		protected override int Defense => 12;
		protected override int HitboxWidth => 58;
		protected override int HitboxHeight => 37;
		protected override int AttackFrame() => AttackPose(BreathTick, 14, 6, 4);
		protected override void Fight(Player player) {
			Walk(player, 5.2f, .20f);
			if (Tick == 67 && NPC.velocity.Y == 0f && Math.Abs(player.Center.X - NPC.Center.X) < 285f) {
				NPC.velocity.X = -NPC.spriteDirection * 8f;
				NPC.velocity.Y = -5.6f;
				if (Server)
					NPC.netUpdate = true;
			}
			if (Tick >= BreathTick - 14 && Tick < BreathTick)
				Telegraph();
			if (Tick == BreathTick)
				Volley(player, ModContent.ProjectileType<CristalDaNevasca>(), 1, 7f, 0f);
			Rewind(137);
		}
	}

	public class ArqueiroDoInverno : FimbulwinterEnemy
	{
		private const int ShotTick = 85;
		protected override int MaxLife => 320;
		protected override int Damage => 38;
		protected override int Defense => 14;
		protected override int HitboxWidth => 29;
		protected override int HitboxHeight => 55;
		private bool CanAim(Player player) => Vector2.DistanceSquared(player.Center, NPC.Center) <= 475f * 475f && See(player);
		protected override int AttackFrame() => NPC.HasValidTarget && CanAim(Main.player[NPC.target])
			? AttackPose(ShotTick, 37, 5, 5) : -1;
		protected override void Fight(Player player) {
			if (CanAim(player)) {
				NPC.velocity.X *= .78f;
				if (Tick >= ShotTick - 37 && Tick < ShotTick)
					Telegraph();
				if (Tick == ShotTick)
					Volley(player, ModContent.ProjectileType<FlechaDaNevasca>(), 1, 10f, 0f);
			}
			else
				Walk(player, 2.9f, .16f);
			Rewind(115);
		}
	}

	public class FeiticeiraDoInverno : FimbulwinterEnemy
	{
		private const int CastTick = 92, PillarTick = 138;
		protected override int MaxLife => 450;
		protected override int Damage => 45;
		protected override int Defense => 18;
		protected override int HitboxWidth => 39;
		protected override int HitboxHeight => 65;
		protected override bool Airborne => true;
		protected override int AttackFrame() => Tick >= PillarTick - 17
			? AttackPose(PillarTick, 17) : AttackPose(CastTick, 28);
		protected override void Fight(Player player) {
			Hover(player, 210f, -114f + MathF.Sin(Tick * .04f) * 20f, 3.7f);
			if (Tick >= CastTick - 28 && Tick < CastTick)
				Telegraph();
			if (Tick == CastTick)
				Volley(player, ModContent.ProjectileType<CristalDaNevasca>(), 3, 6.8f, .35f);
			if (Tick == PillarTick)
				Pillars(player, 2, 4);
			Rewind(175);
		}
	}

	public class BerserkerDoInverno : FimbulwinterEnemy
	{
		private const int ChargeTick = 79;
		protected override int MaxLife => 800;
		protected override int Damage => 55;
		protected override int Defense => 22;
		protected override int HitboxWidth => 65;
		protected override int HitboxHeight => 91;
		protected override float Resistance => .12f;
		protected override int AttackFrame() => AttackPose(ChargeTick, 22, 12, 8);
		protected override void Fight(Player player) {
			bool enraged = NPC.life * 2 < NPC.lifeMax;
			NPC.damage = enraged ? 69 : Damage;
			if (Tick >= ChargeTick - 22 && Tick < ChargeTick) {
				NPC.velocity.X *= .82f;
				Telegraph(enraged ? 1.6f : 1f);
			}
			else
				Walk(player, Tick >= ChargeTick && Tick <= 104 ? enraged ? 9.2f : 6.5f : enraged ? 4.7f : 3.4f, .18f);
			Rewind(enraged ? 108 : 149);
		}
	}

	public class WyvernCongelada : FimbulwinterEnemy
	{
		private const int FirstVolley = 103, SecondVolley = 116, ThirdVolley = 129;
		protected override int MaxLife => 1500;
		protected override int Damage => 65;
		protected override int Defense => 25;
		protected override int HitboxWidth => 133;
		protected override int HitboxHeight => 74;
		protected override bool Airborne => true;
		protected override float Resistance => .04f;
		protected override int AttackFrame() => Tick switch {
			>= ThirdVolley - 3 => AttackPose(ThirdVolley, 3, 5, 5),
			>= SecondVolley - 3 => AttackPose(SecondVolley, 3, 5, 5),
			_ => AttackPose(FirstVolley, 38, 5, 5)
		};
		protected override void Fight(Player player) {
			Hover(player, 256f, -125f + MathF.Sin(Tick * .035f) * 55f, 6.5f);
			if (Tick >= FirstVolley - 38 && Tick < FirstVolley)
				Telegraph(1.5f);
			if (Tick is FirstVolley or SecondVolley or ThirdVolley)
				Volley(player, ModContent.ProjectileType<CristalDaNevasca>(), 4, 8.2f, .41f);
			Rewind(192);
		}
	}

	public class JotunnAncestral : FimbulwinterEnemy
	{
		private const int SlamTick = 111;
		protected override int MaxLife => 6000;
		protected override int Damage => 75;
		protected override int Defense => 30;
		protected override int HitboxWidth => 103;
		protected override int HitboxHeight => 127;
		protected override float Resistance => 0f;
		protected override int AttackFrame() => AttackPose(SlamTick, 37, 9, 8);
		protected override void Fight(Player player) {
			if (Tick >= SlamTick - 37 && Tick <= SlamTick) {
				NPC.velocity.X *= .7f;
				Telegraph(1.8f);
			}
			else
				Walk(player, 3.6f, .14f, 8f);
			if (Tick == SlamTick) {
				Pillars(player, 5, 5);
				if (!Main.dedServ && Vector2.DistanceSquared(Main.LocalPlayer.Center, NPC.Center) < 950f * 950f)
					Fx.Shake(9f);
			}
			Rewind(170);
		}
		public override void ModifyNPCLoot(NPCLoot loot) => loot.Add(ItemDropRule.Common(ModContent.ItemType<SeloDoInverno>(), 1, 2, 3));
	}

	public class Hrodgar : FimbulwinterEnemy
	{
		private const int FirstCast = 82, SecondCast = 106, Slam = 137, EnragedSlam = 155;
		protected override int MaxLife => 8000;
		protected override int Damage => 75;
		protected override int Defense => 30;
		protected override int HitboxWidth => 93;
		protected override int HitboxHeight => 108;
		protected override bool Airborne => true;
		protected override float Resistance => 0f;
		protected override int AttackFrame() => Tick switch {
			>= EnragedSlam - 6 when NPC.life * 2 < NPC.lifeMax => AttackPose(EnragedSlam, 6),
			>= Slam - 13 => AttackPose(Slam, 13),
			>= SecondCast - 9 => AttackPose(SecondCast, 9),
			_ => AttackPose(FirstCast, 38)
		};

		public override void SetDefaults() {
			base.SetDefaults();
			NPC.npcSlots = 12f;
			NPC.value = Item.buyPrice(gold: 5);
		}

		protected override void Fight(Player player) {
			bool secondPhase = NPC.life * 2 < NPC.lifeMax;
			Hover(player, secondPhase ? 185f : 265f, -90f, secondPhase ? 7.0f : 5.0f);
			if (Tick >= FirstCast - 38 && Tick <= FirstCast)
				Telegraph(2f);
			if (Tick is FirstCast or SecondCast)
				Volley(player, ModContent.ProjectileType<CristalDaNevasca>(), secondPhase ? 7 : 5, secondPhase ? 9.5f : 7.8f, .55f);
			if (Tick == Slam || secondPhase && Tick == EnragedSlam)
				Pillars(player, secondPhase ? 5 : 3, 5);
			Rewind(secondPhase ? 173 : 206);
		}

		public override void ModifyNPCLoot(NPCLoot loot) {
			loot.Add(ItemDropRule.Common(ModContent.ItemType<SeloDoInverno>(), 1, 3, 5));
		}
	}
}
