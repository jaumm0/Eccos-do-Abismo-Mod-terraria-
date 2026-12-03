using System;
using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.FenrirCombat
{
	internal static class FenrirEffects
	{
		internal static readonly Color Ice = new(88, 199, 254, 0);
		internal static readonly Color Heat = new(248, 62, 107, 0);

		internal static void Line(SpriteBatch batch, Vector2 from, Vector2 to, float width, Color color) {
			Vector2 span = to - from;
			batch.Draw(TextureAssets.MagicPixel.Value, from, new Rectangle(0, 0, 1, 1), color, span.ToRotation(),
				new Vector2(0f, .5f), new Vector2(span.Length(), width), SpriteEffects.None, 0f);
		}

		internal static void DrawSunWarning(SpriteBatch batch, Vector2 start, Vector2 aim, float distance, float progress) {
			Vector2 end = start + aim * distance;
			Vector2 edge = new Vector2(-aim.Y, aim.X) * OndaDoSol.HalfLane;
			float pulse = .67f + .19f * MathF.Sin(progress * 24f);
			Line(batch, start, end, OndaDoSol.HalfLane * 2f, Heat * (.075f + .15f * progress));
			Line(batch, start + edge, end + edge, 3f, Heat * pulse);
			Line(batch, start - edge, end - edge, 3f, Heat * pulse);

			float eased = 1f - MathF.Pow(1f - progress, 3f);
			Line(batch, start, start + aim * distance * eased, 5f + 7f * progress, Ice * pulse);
			Line(batch, start, start + aim * distance * eased, 2f, new Color(210, 248, 255, 0) * pulse);
		}

		internal static void DrawAura(SpriteBatch batch, Vector2 center, bool finalPhase) {
			Color tint = finalPhase ? Heat : Ice;
			float rotation = Main.GlobalTimeWrappedHourly * (finalPhase ? 1.1f : .65f);
			for (int i = 0; i < 16; i++) {
				float angle = rotation + MathHelper.TwoPi * i / 16f;
				Vector2 radial = new(MathF.Cos(angle) * 164f, MathF.Sin(angle) * 34f);
				Vector2 tangent = new(-MathF.Sin(angle) * 21f, MathF.Cos(angle) * 8f);
				float alpha = .3f + .2f * MathF.Sin(rotation * 3f + i);
				Line(batch, center + radial - tangent, center + radial + tangent, 5f, tint * (alpha * .35f));
				Line(batch, center + radial - tangent, center + radial + tangent, 2f, tint * alpha);
			}
		}

		internal static void Charge(Vector2 center, bool finalPhase) {
			if (Main.dedServ || Main.GameUpdateCount % 3 != 0)
				return;
			Vector2 offset = Main.rand.NextVector2CircularEdge(46f, 33f);
			Dust dust = Dust.NewDustPerfect(center + offset, finalPhase ? DustID.RedTorch : DustID.BlueTorch, -offset * .10f, 0, Scale: 1.2f);
			dust.noGravity = true;
		}

		internal static void Impact(Vector2 position, bool powerful) {
			if (Main.dedServ)
				return;
			int count = powerful ? 24 : 8;
			for (int i = 0; i < count; i++) {
				Vector2 velocity = (MathHelper.TwoPi * i / count).ToRotationVector2() * Main.rand.NextFloat(2f, 8f);
				Dust dust = Dust.NewDustPerfect(position, i % 4 == 0 ? DustID.Snow : DustID.BlueTorch, velocity, 0, Scale: powerful ? 1.4f : .9f);
				dust.noGravity = true;
			}
			if (powerful && Vector2.DistanceSquared(Main.LocalPlayer.Center, position) < 1100f * 1100f) {
				Fx.Shake(12f);
				SoundEngine.PlaySound(SoundID.Item122 with { Volume = .75f, Pitch = -.28f }, position);
			}
		}
	}

	public abstract class FenrirHostileAttack : ModProjectile
	{
		protected abstract int SizeX { get; }
		protected abstract int SizeY { get; }
		protected virtual int Lifetime => 110;
		protected virtual bool ThroughWalls => false;
		protected virtual Color Glow => FenrirEffects.Ice;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 12;
			ProjectileID.Sets.TrailingMode[Type] = 0;
			ProjectileID.Sets.DrawScreenCheckFluff[Type] = 250;
		}
		public override void SetDefaults() {
			Projectile.width = SizeX; Projectile.height = SizeY;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = !ThroughWalls;
			Projectile.timeLeft = Lifetime;
		}
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (!Main.dedServ) {
				Lighting.AddLight(Projectile.Center, .10f, .33f, .63f);
				if (Main.GameUpdateCount % 3 == 0)
					Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * .14f).noGravity = true;
			}
		}
		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(BuffID.Chilled, 190);
			FenrirEffects.Impact(target.Center, false);
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D image = TextureAssets.Projectile[Type].Value;
			Vector2 origin = image.Size() / 2;
			for (int i = Projectile.oldPos.Length - 1; i > 0; i--) {
				if (Projectile.oldPos[i] == Vector2.Zero)
					continue;
				float fade = 1f - i / (float)Projectile.oldPos.Length;
				Main.EntitySpriteDraw(image, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null,
					Glow * (.32f * fade * fade), Projectile.rotation, origin, MathHelper.Lerp(.45f, 1f, fade), SpriteEffects.None);
			}
			Vector2 position = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(image, position, null, Glow * .38f, Projectile.rotation, origin, 1.17f, SpriteEffects.None);
			Main.EntitySpriteDraw(image, position, null, Color.White, Projectile.rotation, origin, 1f, SpriteEffects.None);
			return false;
		}
	}

	public class GarraGlacial : FenrirHostileAttack
	{
		protected override int SizeX => 46;
		protected override int SizeY => 42;
	}

	public class SoproDeFenrir : FenrirHostileAttack
	{
		protected override int SizeX => 45;
		protected override int SizeY => 30;
		protected override int Lifetime => 76;
	}

	public class OndaDoSol : FenrirHostileAttack
	{
		internal const float HalfLane = 110f;
		protected override int SizeX => 100;
		protected override int SizeY => 110;
		protected override int Lifetime => 84;
		protected override bool ThroughWalls => true;
		protected override Color Glow => FenrirEffects.Heat;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Vector2 edge = new Vector2(-direction.Y, direction.X) * (HalfLane - 18f);
			float point = 0;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Projectile.Center - edge, Projectile.Center + edge, 34f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 center = Projectile.Center - Main.screenPosition;
			Vector2 aim = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Vector2 edge = new(-aim.Y, aim.X);
			FenrirEffects.Line(Main.spriteBatch, center - edge * HalfLane, center + edge * HalfLane, 38f, FenrirEffects.Heat * .47f);
			FenrirEffects.Line(Main.spriteBatch, center - edge * 91f, center + edge * 91f, 14f, FenrirEffects.Ice * .72f);
			FenrirEffects.Line(Main.spriteBatch, center - edge * 72f, center + edge * 72f, 4f, new Color(219, 250, 255, 0) * .86f);
			return base.PreDraw(ref lightColor);
		}
	}

	public class CorteDaPresa : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/FenrirCombat/GarraGlacial";
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}
		public override void SetDefaults() {
			Projectile.width = 38;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.timeLeft = 44;
			Projectile.penetrate = 2;
		}
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (!Main.dedServ && Main.GameUpdateCount % 2 == 0)
				Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * .18f).noGravity = true;
		}
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Frostburn, 180);
			FenrirEffects.Impact(target.Center, false);
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D sprite = TextureAssets.Projectile[Type].Value;
			for (int i = Projectile.oldPos.Length - 1; i > 0; i--) {
				if (Projectile.oldPos[i] != Vector2.Zero)
					Main.EntitySpriteDraw(sprite, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null,
						FenrirEffects.Ice * (.26f * (1f - i / (float)Projectile.oldPos.Length)), Projectile.rotation,
						sprite.Size() / 2f, 1f - i * .045f, SpriteEffects.None);
			}
			return true;
		}
	}
}
