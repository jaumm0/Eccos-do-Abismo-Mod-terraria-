using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hrodvitnir
{
    public class SeloDeGeada : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = 32;
            Projectile.height = 150;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 96;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void AI() {
            int boss = (int)Projectile.ai[1];
            if (boss < 0 || boss >= Main.maxNPCs || !Main.npc[boss].active ||
                Main.npc[boss].type != ModContent.NPCType<NPCs.Bosses.Hrodvitnir>()) {
                Projectile.Kill(); return;
            }
            Projectile.ai[0]++;
            Projectile.hostile = Projectile.ai[0] >= 56 && Projectile.ai[0] < 86;
            if (!Main.dedServ && Projectile.ai[0] == 50)
                SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.5f }, Projectile.Center);
        }
        public override bool? CanDamage() => Projectile.hostile ? null : false;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            new Rectangle((int)Projectile.Center.X - 16, (int)Projectile.Center.Y - 150, 32, 150).Intersects(targetHitbox);
        public override bool PreDraw(ref Color lightColor) {
            Vector2 floor = Projectile.Center - Main.screenPosition;
            if (Projectile.ai[0] < 50) {
                float pulse = 0.4f + 0.5f * Projectile.ai[0] / 50f;
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, floor, new Rectangle(0,0,1,1),
                    new Color(90,210,255,0) * pulse, 0, new Vector2(0.5f,1), new Vector2(58,4), SpriteEffects.None);
                // Contorno vertical explicita onde o pilar vai surgir.
                for (int y = 0; y < 150; y += 12)
                    Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, floor - new Vector2(0,y), new Rectangle(0,0,1,1),
                        new Color(70,160,210,0) * pulse * 0.35f, 0, Vector2.Zero, 2f, SpriteEffects.None);
            }
            else {
                float scale = MathHelper.Clamp((Projectile.ai[0] - 49) / 6f, 0, 1) * MathHelper.Clamp(Projectile.timeLeft / 10f,0,1);
                Texture2D texture = TextureAssets.Projectile[Type].Value;
                Main.EntitySpriteDraw(texture, floor, null, Color.White, 0, new Vector2(texture.Width/2f,texture.Height),
                    new Vector2(1,scale), SpriteEffects.None);
            }
            return false;
        }
    }
}
