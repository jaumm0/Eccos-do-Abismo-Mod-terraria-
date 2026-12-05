using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Tridente do Equilíbrio lançado (bumerangue): vai, perfura o que encontra
	/// e volta ao dono carregado de luz — o equilíbrio entre ir e voltar.
	/// </summary>
	public class TridenteCelestial : ModProjectile
	{
		private const float StateOut = 0f;
		private const float StateReturn = 1f;

		private const int OutTicks = 22;

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 360;
			Projectile.tileCollide = false;
			Projectile.light = 0.5f;
		}

		public override void AI() {
			// O tridente gira alinhado ao voo no ida e roda no retorno.
			if (Projectile.ai[0] == StateOut)
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			else
				Projectile.rotation += 0.3f * System.Math.Sign(Projectile.velocity.X + 0.001f);

			if (Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin,
					-Projectile.velocity * 0.1f, 120, default, 1.0f);
				d.noGravity = true;
			}

			if (Projectile.ai[0] == StateOut) {
				Projectile.ai[1]++;
				if (Projectile.ai[1] >= OutTicks) {
					Projectile.ai[0] = StateReturn;
					Projectile.netUpdate = true;
				}
				return;
			}

			Player owner = Main.player[Projectile.owner];
			Vector2 toOwner = owner.Center - Projectile.Center;
			float dist = toOwner.Length();

			if (dist < 28f) {
				Projectile.Kill();
				return;
			}

			Vector2 desired = Vector2.Normalize(toOwner) * 16f;
			Projectile.velocity += (desired - Projectile.velocity) * 0.22f;

			if (Projectile.ai[1]++ > 360)
				Projectile.Kill();

			Lighting.AddLight(Projectile.Center, 0.6f, 0.45f, 0.15f);
		}

		public override void OnKill(int timeLeft) {
			Fx.Burst(Projectile.Center, 10f, 5, DustID.GoldCoin, 2.5f);
		}
	}
}