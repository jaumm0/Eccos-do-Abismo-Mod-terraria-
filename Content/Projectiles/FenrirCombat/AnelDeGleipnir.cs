using System;
using EcosDoAbismo.Content.NPCs.Bosses;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.FenrirCombat
{
	public class AnelDeGleipnir : ModProjectile
	{
		internal const int WarningTicks = 58;
		internal const int Lifetime = WarningTicks + 48;
		internal const int Damage = 125;
		private const float StartRadius = 130f, EndRadius = 800f;
		private const float HalfOpening = .58f, HalfThickness = 34f;
		private const int ArcSegments = 72;
		private const int CrystalCount = 42;
		private static readonly Color OpeningColor = new(255, 213, 119, 0);
		private static readonly Color CoreColor = new(220, 247, 255, 0);
		private static readonly Color DeepIce = new(46, 92, 241, 0);
		private static readonly Color Rupture = new(180, 62, 255, 0);
		private int Age => Lifetime - Projectile.timeLeft;
		private float OpeningAngle => Projectile.velocity.ToRotation();

		public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.WoodenArrowFriendly}";

		public override void SetStaticDefaults() =>
			ProjectileID.Sets.DrawScreenCheckFluff[Type] = (int)EndRadius + 64;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 2;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Age >= WarningTicks;

		public override void AI() {
			int caster = (int)Projectile.ai[0] - 1;
			if (Main.netMode != NetmodeID.MultiplayerClient &&
				(caster < 0 || caster >= Main.maxNPCs || !Main.npc[caster].active ||
				 Main.npc[caster].ModNPC is not Fenrir { CastingGleipnirRing: true })) {
				Projectile.Kill();
				return;
			}

			if (Main.dedServ)
				return;
			if (Age == WarningTicks)
				FenrirEffects.Impact(Projectile.Center, true);
			if (Age < WarningTicks || Age % 3 != 0)
				return;

			float radius = RadiusAt(Age);
			for (int i = 0; i < 9; i++) {
				float angle = OpeningAngle + HalfOpening + (i + Main.rand.NextFloat()) / 9f * DangerousArc;
				Vector2 direction = angle.ToRotationVector2();
				Vector2 point = Projectile.Center + direction * radius;
				Dust dust = Dust.NewDustPerfect(point, i % 3 == 0 ? DustID.Snow : DustID.IceTorch,
					direction * Main.rand.NextFloat(1f, 3f), Scale: .9f);
				dust.noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 origin = Projectile.Center;
			Vector2 center = targetHitbox.Center.ToVector2();
			if (Age < WarningTicks || IsInOpening(center - origin))
				return false;

			float inner = RadiusAt(Age - 1) - HalfThickness;
			float outer = RadiusAt(Age) + HalfThickness;
			Vector2 nearest = new(Math.Clamp(origin.X, targetHitbox.Left, targetHitbox.Right),
				Math.Clamp(origin.Y, targetHitbox.Top, targetHitbox.Bottom));
			Vector2 farthest = new(center.X < origin.X ? targetHitbox.Left : targetHitbox.Right,
				center.Y < origin.Y ? targetHitbox.Top : targetHitbox.Bottom);
			return Vector2.DistanceSquared(origin, nearest) <= outer * outer &&
				Vector2.DistanceSquared(origin, farthest) >= inner * inner;
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
			target.AddBuff(BuffID.Chilled, 190);

		public override bool PreDraw(ref Color lightColor) {
			SpriteBatch batch = Main.spriteBatch;
			Vector2 center = Projectile.Center - Main.screenPosition;
			if (Age < WarningTicks) {
				float windup = Age / (float)WarningTicks;
				float pulse = .58f + .24f * MathF.Sin(windup * 21f);
				DrawArc(batch, center, StartRadius, 17, FenrirEffects.Heat * (.15f + windup * .19f));
				DrawArc(batch, center, StartRadius, 3, FenrirEffects.Heat * (.53f + windup * .32f));
				float contraction = MathHelper.SmoothStep(1f, 0f, windup);
				DrawArc(batch, center, StartRadius + 166f * contraction, 4f + windup * 10f,
					Rupture * (.15f + windup * .38f));
				DrawArc(batch, center, EndRadius, 2, FenrirEffects.Heat * .27f);
				DrawOpening(batch, center, EndRadius, pulse);
			} else {
				float radius = RadiusAt(Age);
				DrawIceWave(batch, center, radius);
				DrawOpening(batch, center, Math.Min(EndRadius, radius + 82), .38f);
			}
			return false;
		}

		private static float DangerousArc => MathHelper.TwoPi - 2f * HalfOpening;

		private bool IsInOpening(Vector2 offset) =>
			Math.Abs(MathHelper.WrapAngle(offset.ToRotation() - OpeningAngle)) < HalfOpening;

		private static float RadiusAt(int age) => MathHelper.Lerp(StartRadius, EndRadius,
			MathHelper.Clamp((age - WarningTicks) / (float)(Lifetime - WarningTicks - 1), 0f, 1f));

		private void DrawOpening(SpriteBatch batch, Vector2 center, float reach, float opacity) {
			for (int side = -1; side <= 1; side += 2) {
				Vector2 edge = (OpeningAngle + side * HalfOpening).ToRotationVector2();
				FenrirEffects.Line(batch, center + edge * StartRadius, center + edge * reach, 3,
					OpeningColor * opacity);
			}

			Vector2 aim = OpeningAngle.ToRotationVector2();
			Vector2 perpendicular = new(-aim.Y, aim.X);
			for (float distance = StartRadius + 68; distance <= reach; distance += 110) {
				Vector2 tip = center + aim * distance;
				Vector2 basePoint = tip - aim * 21f;
				FenrirEffects.Line(batch, basePoint + perpendicular * 15f, tip, 3, OpeningColor * opacity);
				FenrirEffects.Line(batch, basePoint - perpendicular * 15f, tip, 3, OpeningColor * opacity);
			}
		}

		private void DrawArc(SpriteBatch batch, Vector2 center, float radius, float width, Color color) {
			float beginning = OpeningAngle + HalfOpening;
			Vector2 previous = center + beginning.ToRotationVector2() * radius;
			for (int step = 1; step <= ArcSegments; step++) {
				float angle = beginning + DangerousArc * step / ArcSegments;
				Vector2 point = center + angle.ToRotationVector2() * radius;
				FenrirEffects.Line(batch, previous, point, width, color);
				previous = point;
			}
		}

		private void DrawIceWave(SpriteBatch batch, Vector2 center, float radius) {
			float travel = Age - WarningTicks;
			float flash = 1f - MathHelper.Clamp(travel / 11f, 0f, 1f);
			if (flash > 0) {
				DrawArc(batch, center, radius - 15f, 54f * flash + 6f, Rupture * (.64f * flash));
				DrawArc(batch, center, radius + 8f, 20f * flash + 3f, CoreColor * (.82f * flash));
			}

			float growth = MathHelper.Lerp(.65f, 1f, MathHelper.Clamp(travel / 8f, 0, 1));
			float start = OpeningAngle + HalfOpening;
			Vector2 previous = start.ToRotationVector2();
			float previousOffset = CrestOffset(0, travel) * growth;
			for (int step = 1; step <= ArcSegments; step++) {
				Vector2 direction = (start + DangerousArc * step / ArcSegments).ToRotationVector2();
				float offset = CrestOffset(step, travel) * growth;
				float ripple = .65f + .35f * MathF.Sin(step * .79f - travel * .48f);
				float flare = .45f + .55f * ripple;
				FenrirEffects.Line(batch, center + previous * (radius - 39 + previousOffset),
					center + direction * (radius - 39 + offset), 8f + ripple * 11f, Rupture * (.24f + ripple * .35f));
				FenrirEffects.Line(batch, center + previous * (radius + previousOffset),
					center + direction * (radius + offset), HalfThickness * 2f, DeepIce * (.57f + .29f * ripple));
				FenrirEffects.Line(batch, center + previous * (radius + previousOffset - 12),
					center + direction * (radius + offset - 12), 16f + 8f * ripple, Rupture * (.46f * flare));
				FenrirEffects.Line(batch, center + previous * (radius + previousOffset + 2),
					center + direction * (radius + offset + 2), 16f + 9f * ripple, FenrirEffects.Ice * (.61f + .29f * ripple));
				FenrirEffects.Line(batch, center + previous * (radius + previousOffset + 5),
					center + direction * (radius + offset + 5), 3f + 4f * ripple, CoreColor * (.72f + .24f * ripple));
				previous = direction;
				previousOffset = offset;
			}

			for (int i = 0; i < CrystalCount; i++) {
				float arcPosition = (i + .5f) / CrystalCount;
				float angle = start + .24f + (DangerousArc - .48f) * arcPosition;
				Vector2 direction = angle.ToRotationVector2();
				Vector2 tangent = new(-direction.Y, direction.X);
				float phase = (travel * .0625f + i * .37f) % 1f;
				float brightness = MathF.Sin(phase * MathHelper.Pi);
				float drift = 18f + 73f * phase;
				Vector2 root = center + direction * (radius - drift);
				Vector2 tip = root + direction * (17f + 46f * brightness) + tangent * (i % 2 == 0 ? 16f : -16f);
				Color shard = i % 3 == 0 ? Rupture : FenrirEffects.Ice;
				FenrirEffects.Line(batch, root, tip, 7.5f, shard * (brightness * .77f));
				FenrirEffects.Line(batch, Vector2.Lerp(root, tip, .54f), tip, 2.5f, CoreColor * (brightness * .9f));
			}
		}

		private static float CrestOffset(float segment, float travel) =>
			7f * MathF.Sin(segment * .52f - travel * .40f) +
			5f * MathF.Sin(segment * 1.69f + travel * .63f);
	}
}
