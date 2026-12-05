using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// EstilhacoDeVidro: projétil-lestre do Punhal de Vidro. Cai em arco como
	/// vidro real, gira para o vetor de voo e perde-se na primeira ferida grave.
	/// </summary>
	public class EstilhacoDeVidro : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 90;
			Projectile.aiStyle = -1; // IA própria
		}

		public override void AI() {
			// Gravidade de vidro.
			Projectile.velocity.Y += 0.25f;
			if (Projectile.velocity.Y > 9f)
				Projectile.velocity.Y = 9f;

			// Gira acompanhando o voo.
			Projectile.rotation = Projectile.velocity.ToRotation();
		}

		public override void OnKill(int timeLeft) {
			// Tintin de vidro ao quebrar.
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < 4; i++) {
					Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
						DustID.Glass, Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, 0.5f));
				}
			}
		}
	}
}