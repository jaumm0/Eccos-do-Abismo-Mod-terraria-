using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Celestial
{
    // The boss owns every hazard; encounter cleanup does not touch other content.
    public abstract class CelestialProjectile : ModProjectile
    {
        protected int Age => (int)Projectile.ai[0];
        public override void SetDefaults() {
            Projectile.width = Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.netImportant = true;
        }

        protected bool Tick() {
            if (!CelestialDraw.BossAlive(Projectile.ai[1])) {
                Projectile.Kill();
                return false;
            }
            Projectile.ai[0]++;
            if (!Main.dedServ) Lighting.AddLight(Projectile.Center, 0.6f, 0.33f, 0.04f);
            return true;
        }

        public override bool? CanDamage() => Age > 6 && Projectile.hostile ? null : false;
    }
}
