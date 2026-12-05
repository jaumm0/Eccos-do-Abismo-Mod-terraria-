using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Flecha do Arco dos Mil Sóis: rastro de fogo dourado e, ao cravar, queima
	/// o alvo (OnFire dourado). A identidade é o rastro solar.
	/// </summary>
	public class FlechaSolar : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 400;
			Projectile.tileCollide = true;
			Projectile.aiStyle = 0;
			Projectile.light = 0.45f;
		}

		public override void AI() {
			// Gravidade suave — a flecha "cai" devagar, como sol se pondo.
			Projectile.velocity.Y += 0.05f;
			Projectile.rotation = Projectile.velocity.ToRotation();

			// Trail de brasas douradas.
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin,
					-Projectile.velocity * 0.1f, 130, default, 1.0f);
				d.noGravity = true;
			}

		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire3, 120); // Sol queimando: 2s de fogo forte
		}

		public override void OnKill(int timeLeft) {
			Fx.Burst(Projectile.Center, 10f, 6, DustID.GoldCoin, 3f);
		}
	}
}