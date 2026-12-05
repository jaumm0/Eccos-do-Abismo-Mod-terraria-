using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace EcosDoAbismo.Content.Projectiles.Celestial
{
    public class OrbeCelestial : CelestialProjectile
    {
        public override void SetStaticDefaults() {
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        public override void AI() {
            if (!Tick()) return;
            Projectile.scale = 0.60f + MathHelper.Clamp(Projectile.ai[2], 0, 3) * 0.19f;
            Projectile.rotation += 0.022f;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
            Vector2 closest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
            float radius = 17 * Projectile.scale;
            return Vector2.DistanceSquared(closest, Projectile.Center) <= radius * radius;
        }
        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            float fade = CelestialDraw.Fade(Projectile.timeLeft);
            for (int i = 1; i < Projectile.oldPos.Length; i++)
                Main.EntitySpriteDraw(texture, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition,
                    null, CelestialDraw.Gold * ((1 - i / 5f) * 0.18f * fade), Projectile.rotation,
                    texture.Size() / 2, Projectile.scale * 0.65f, SpriteEffects.None);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White * fade,
                Projectile.rotation, texture.Size() / 2, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }
}
