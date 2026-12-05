using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace EcosDoAbismo.Content.Projectiles.Celestial
{
    public class RaioCelestial : CelestialProjectile
    {
        private int Warning => Projectile.ai[2] > 0 ? (int)Projectile.ai[2] : 60;
        public override void SetDefaults() {
            base.SetDefaults();
            Projectile.hostile = false;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void AI() {
            if (!Tick()) return;
            Projectile.hostile = Age >= Warning + 6 && Age < Warning + 36;
            if (Age == Warning) {
                CelestialDraw.Sparkles(Projectile.Center, 16, 12);
                if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.45f }, Projectile.Center);
            }
            if (Age >= Warning + 46) Projectile.Kill();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            new Rectangle((int)Projectile.Center.X - 13, (int)Projectile.Center.Y - 360, 26, 374).Intersects(targetHitbox);
        public override bool PreDraw(ref Color lightColor) {
            SpriteBatch batch = Main.spriteBatch;
            Vector2 floor = Projectile.Center - Main.screenPosition;
            if (Age < Warning) {
                float pulse = 0.25f + Age / (float)Warning * 0.55f;
                CelestialDraw.Ring(batch, floor, 28, 0.25f, CelestialDraw.Gold * pulse);
                // The entire damage column is shown before it can hurt the player.
                for (int y = 0; y < 360; y += 18)
                    CelestialDraw.Line(batch, floor - new Vector2(0, y), floor - new Vector2(0, y+8), CelestialDraw.Gold * pulse * 0.7f, 2);
                return false;
            }
            float strength = MathHelper.Clamp((Age - Warning) / 6f, 0, 1) * MathHelper.Clamp((Warning + 46 - Age) / 10f, 0, 1);
            CelestialDraw.Line(batch, floor, floor - new Vector2(0, 360), CelestialDraw.Gold * strength * 0.25f, 34);
            CelestialDraw.Line(batch, floor, floor - new Vector2(0, 360), CelestialDraw.Gold * strength, 16);
            CelestialDraw.Line(batch, floor, floor - new Vector2(0, 360), new Color(255, 249, 210, 0) * strength, 4);
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, floor, null, Color.White * strength, 0,
                new Vector2(texture.Width * 0.5f, texture.Height * 0.59f), new Vector2(0.75f, 1.3f), SpriteEffects.None);
            CelestialDraw.Ring(batch, floor, 30, 0.25f, Color.White * strength);
            return false;
        }
    }
}
