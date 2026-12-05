using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Bolha de gel: projétil radial do Rebento Real do Rei Slime (fase 2).
	/// Voar reto até estourar no terreno ou acabar — o pop é de geleia.
	/// </summary>
	public class BolhaDeGel : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = 1;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 150;
			Projectile.light = 0.2f;
		}

		public override void AI() {
			Projectile.rotation += 0.08f;

			if (Main.rand.NextBool(10)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch,
					Main.rand.NextVector2Circular(0.4f, 0.4f), 120, default, 0.9f);
				d.noGravity = true;
			}

			Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.35f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BlueTorch,
					Main.rand.NextFloat(-1.8f, 1.8f), Main.rand.NextFloat(-1.8f, 1.8f));
			}
		}
	}
}