using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Feixe de energia do olho do Colosso Abissal: raio reto e rápido que
	/// atravessa o ar depois do telegráfo do olho. Energia escura com núcleo
	/// de Vazio — dano direto, nunca em curva.
	/// </summary>
	public class FeixeDoColosso : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;

			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = 3;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
			Projectile.light = 0.45f;
		}

		public override void AI() {
			Projectile.rotation = UtilityRotation();

			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Demonite, Main.rand.NextVector2Circular(0.8f, 0.8f), 100, default, 1.1f);
				d.noGravity = true;
			}
		}

		// O feixe voa reto: rotação acompanha o vetor de velocidade.
		private float UtilityRotation() {
			return Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Demonite,
					Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, 1.5f));
			}
		}
	}
}