using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Eco Golpe: o "replay fantasma" da Armadura do Eco — uma lembrança do
	/// próprio golpe que surge com atraso. Dano reduzido, custo leve.
	/// </summary>
	public class EcoGolpe : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;

			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.minion = false;

			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.tileCollide = false;
			Projectile.light = 0.25f;
		}

		public override void AI() {
			Projectile.rotation += 0.25f;

			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 90, default, 1f);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame,
					Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f));
			}
		}
	}
}