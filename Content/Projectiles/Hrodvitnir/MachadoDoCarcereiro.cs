using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hrodvitnir
{
    public class MachadoDoCarcereiro : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = Projectile.height = 38;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 130;
        }
        public override void AI() {
            int boss = (int)Projectile.ai[1];
            if (boss < 0 || boss >= Main.maxNPCs || !Main.npc[boss].active ||
                Main.npc[boss].type != ModContent.NPCType<NPCs.Bosses.Hrodvitnir>()) {
                Projectile.Kill(); return;
            }
            Projectile.ai[0]++;
            Projectile.rotation += 0.28f;
            if (Projectile.ai[0] > 38) {
                Vector2 delta = Main.npc[boss].Center - Projectile.Center;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, delta.SafeNormalize(Vector2.Zero) * 12, 0.1f);
                if (delta.LengthSquared() < 35 * 35) Projectile.Kill();
            }
            if (!Main.dedServ) Lighting.AddLight(Projectile.Center, 0.1f, 0.35f, 0.55f);
        }
    }
}
