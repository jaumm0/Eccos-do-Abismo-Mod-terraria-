using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Rasgo Da Origem: feixe reto e rápido da ferida. Perfura tudo — a defesa
	/// é timing, não parede.
	/// </summary>
	public class RasgoDaOrigem : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;

			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = 5;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
			Projectile.light = 0.6f;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame,
					Main.rand.NextVector2Circular(0.8f, 0.8f), 100, default, 1.2f);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 10; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame,
					Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, 1.5f));
			}
		}
	}
}