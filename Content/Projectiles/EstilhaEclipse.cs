using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Estilhaço do eclipse: fragmento curto e veloz que nasce da fragmentação
	/// da <see cref="FlechaEclipse"/>. Percorre pouca distância e se desmancha.
	/// </summary>
	public class EstilhaEclipse : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 40;
			Projectile.tileCollide = true;
			Projectile.light = 0.3f;
		}

		public override void AI() {
			Projectile.velocity *= 0.985f;
			Projectile.velocity.Y += 0.03f;
			Projectile.rotation = Projectile.velocity.ToRotation();

			if (Main.rand.NextBool(5)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Demonite, Vector2.Zero, 130, default, 0.7f);
				d.noGravity = true;
			}
		}
	}
}