using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hrodvitnir
{
    public class LascaRunica : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 70;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public override void AI() {
            Projectile.rotation = Projectile.velocity.ToRotation() + Microsoft.Xna.Framework.MathHelper.PiOver2;
            if (!Main.dedServ) Lighting.AddLight(Projectile.Center,0.05f,0.25f,0.4f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn,180);
    }
}
