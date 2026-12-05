using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Celestial
{
    public class CirculoCelestial : CelestialProjectile
    {
        public override string Texture => CelestialDraw.Path + "AnelCelestial";
        public override void SetDefaults() {
            base.SetDefaults();
            Projectile.hostile = false;
            Projectile.timeLeft = 120;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void AI() {
            if (!Tick()) return;
            Projectile.hostile = Projectile.ai[2] == 0 && Age >= 71 && Age < 95;
            if (Age == 65) CelestialDraw.Sparkles(Projectile.Center, 60, 22);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            new Rectangle((int)Projectile.Center.X - 230, (int)Projectile.Center.Y - 22, 460, 36).Intersects(targetHitbox);
        public override bool PreDraw(ref Color lightColor) {
            Vector2 center = Projectile.Center - Main.screenPosition;
            float strength = (Age < 65 ? 0.2f + Age / 130f : 1) * CelestialDraw.Fade(Projectile.timeLeft);
            float growth = MathHelper.Clamp(Age / 30f, 0.1f, 1);
            CelestialDraw.Ring(Main.spriteBatch, center, 245 * growth, 0.16f, Color.White * strength);
            CelestialDraw.Ring(Main.spriteBatch, center, 194 * growth, 0.16f, CelestialDraw.Gold * strength);
            CelestialDraw.Ring(Main.spriteBatch, center, 85 * growth, 0.22f, Color.White * strength);
            return false;
        }
    }
}
