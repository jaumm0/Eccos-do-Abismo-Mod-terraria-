using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace EcosDoAbismo.Content.Projectiles.Celestial
{
    public class CorteCelestial : CelestialProjectile
    {
        public override void SetDefaults() {
            base.SetDefaults();
            Projectile.width = Projectile.height = 80;
            Projectile.timeLeft = 110;
        }
        public override void AI() {
            if (!Tick()) return;
            Projectile.rotation = Projectile.velocity.ToRotation();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
            // Collision follows the bright outer crescent, leaving its hollow side safe.
            Vector2 forward = Projectile.rotation.ToRotationVector2();
            Vector2 normal = forward.RotatedBy(MathHelper.PiOver2);
            Vector2 tip = Projectile.Center + forward * 47;
            float point = 0;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                tip - normal * 43 - forward * 17, tip + normal * 43 - forward * 17, 25, ref point);
        }
        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null,
                Color.White * CelestialDraw.Fade(Projectile.timeLeft), Projectile.rotation, texture.Size() / 2, 1f, SpriteEffects.None);
            return false;
        }
    }
}
