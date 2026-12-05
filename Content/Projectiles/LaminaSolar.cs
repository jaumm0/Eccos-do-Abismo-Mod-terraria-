using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Onda da Lâmina da Iluminação: crescente solar que viaja reto, perfura e
	/// apaga dourado. A versão celestial da onda de lâmina do Vazio.
	/// </summary>
	public class LaminaSolar : ModProjectile
	{
		private const int MaxAge = 55;

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 4;
			Projectile.timeLeft = MaxAge;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.light = 0.5f;
		}

		public override void AI() {
			Projectile.ai[0]++;

			// A crescente encolhe conforme envelhece, apagando em luz.
			float lifeRatio = 1f - Projectile.ai[0] / MaxAge;
			Projectile.scale = 0.6f + 0.4f * lifeRatio;

			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			Lighting.AddLight(Projectile.Center, 0.7f, 0.55f, 0.2f);

			// Trail dourado.
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity, DustID.GoldCoin,
					-Projectile.velocity * 0.12f, 120, default, 1.1f);
				d.noGravity = true;
			}

			Projectile.width = (int)(30 * Projectile.scale);
			Projectile.height = (int)(30 * Projectile.scale);
		}

		public override void OnKill(int timeLeft) {
			Fx.Burst(Projectile.Center, 12f, 8, DustID.GoldCoin, 3f);
		}
	}
}