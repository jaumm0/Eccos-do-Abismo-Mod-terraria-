using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Pedra lançada pelo Colosso Abissal: rochedo em arco, choca no primeiro
	/// impacto com o terreno. Quem acompanha a sombra no chão se salva.
	/// </summary>
	public class PedraLancada : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;

			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 600;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.25f;

			Projectile.rotation += Projectile.velocity.X * 0.03f;

			if (Projectile.velocity.Y > 14f)
				Projectile.velocity.Y = 14f;

			if (Main.rand.NextBool(10)) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone,
					Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-0.5f, 0.5f));
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 12; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone,
					Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 1f));
			}
		}
	}
}