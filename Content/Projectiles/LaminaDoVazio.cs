using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Onda de lâmina da Espada do Vazio — REFEITO (MOD_ROADMAP §13):
	/// uma lâmina-eco que viaja afilando-se e apagando conforme percorre,
	/// com trail contínuo e perfuração curta. O sprite encolhe com a idade,
	/// dando leitura de "eco que se desfaz".
	/// </summary>
	public class LaminaDoVazio : ModProjectile
	{
		/// <summary>Ticks totais "de vida visual" da onda.</summary>
		private const int MaxAge = 42;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = MaxAge;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.light = 0.4f;
		}

		public override void AI() {
			Projectile.ai[0]++;

			// A onda se afina conforme envelhece.
			float lifeRatio = 1f - Projectile.ai[0] / MaxAge;
			Projectile.scale = 0.55f + 0.45f * lifeRatio;

			// Ondula levemente, como som viajando.
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2
				+ (float)System.Math.Sin(Projectile.ai[0] * 0.3f) * 0.08f;

			Lighting.AddLight(Projectile.Center, 0.35f, 0.12f, 0.5f);

			// Trail: poeira atrás da lâmina, mais espaçada conforme envelhece.
			if (Main.rand.NextBool(lifeRatio > 0.5f ? 3 : 5)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity, DustID.Demonite,
					-Projectile.velocity * 0.15f, 120, default, 0.9f);
				d.noGravity = true;
			}

			// Fim da viagem encurta o hitbox (o "eco morre").
			float finalScale = 0.55f + 0.45f * lifeRatio;
			Projectile.width = (int)(16 * finalScale);
			Projectile.height = (int)(40 * finalScale);
		}

		public override void OnKill(int timeLeft) {
			Fx.Burst(Projectile.Center, 12f, 8, DustID.Demonite, 3f);
		}
	}
}