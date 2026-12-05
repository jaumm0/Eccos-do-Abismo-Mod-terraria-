using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>Arco vermelho efêmero deixado pela passagem de Niflvar.</summary>
	public class ArcoDeNiflvar : ModProjectile
	{
		private const int Lifetime = 24;

		public override string Texture => "Terraria/Images/Misc/Perlin";

		public override void SetDefaults() {
			Projectile.width = 1;
			Projectile.height = 1;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.penetrate = -1;
		}

		public override void AI() {
			if (Main.netMode == NetmodeID.Server)
				return;

			float progress = 1f - Projectile.timeLeft / (float)Lifetime;
			float radius = MathHelper.Lerp(14f, 78f, (float)Math.Sin(progress * MathHelper.Pi));
			if (Projectile.timeLeft % 2 == 0) {
				float angle = Main.rand.NextFloat(MathHelper.Pi, MathHelper.TwoPi);
				Vector2 rim = Projectile.Center + angle.ToRotationVector2() * radius;
				Dust dust = Dust.NewDustPerfect(rim, DustID.RedTorch,
					(rim - Projectile.Center).SafeNormalize(Vector2.UnitY) * 1.2f, 120, default, 0.9f);
				dust.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.45f, 0.04f, 0.02f);
		}

		public override bool PreDraw(ref Color lightColor) {
			float progress = 1f - Projectile.timeLeft / (float)Lifetime;
			float radius = MathHelper.Lerp(14f, 78f, (float)Math.Sin(progress * MathHelper.Pi));
			float opacity = (float)Math.Sin(progress * MathHelper.Pi) * 0.95f;
			for (int i = 0; i <= 34; i++) {
				float angle = MathHelper.Pi + i * MathHelper.Pi / 34f;
				Vector2 point = Projectile.Center + angle.ToRotationVector2() * radius;
				float pulse = 0.65f + 0.35f * (float)Math.Sin(i * 1.7f + Main.GameUpdateCount * 0.35f);
				Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, point - Main.screenPosition,
					new Rectangle(0, 0, 1, 1), new Color(255, 45, 30, 0) * opacity * pulse,
					0f, new Vector2(0.5f), 3f, SpriteEffects.None);
			}
			return false;
		}
	}
}
