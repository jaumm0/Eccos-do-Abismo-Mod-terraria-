using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Orbe Perseguidor: esfera de Vazio selada com um anel de runas que busca o
	/// jogador com curvatura constante (não é "voa reto" nem "lock total" —
	/// dá pra circular ao redor dele). Vida curta: aperta e morre.
	/// </summary>
	public class OrbePerseguidor : ModProjectile
	{
		private const float MaxSpeed = 7.5f;
		private const float TurnRate = 0.045f;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 210;
			Projectile.light = 0.7f;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			// Curvatura suave em direção ao alvo com viragem limitada — dá pra
			// circular na frente dele em vez de sofrer lock total.
			Player player = Main.player[Main.myPlayer];
			if (player.active && !player.dead) {
				float targetAngle = (player.Center - Projectile.Center).ToRotation();
				float currentAngle = Projectile.velocity.ToRotation();
				float diff = MathHelper.WrapAngle(targetAngle - currentAngle);
				diff = MathHelper.Clamp(diff, -TurnRate, TurnRate);
				Projectile.velocity = (currentAngle + diff).ToRotationVector2() * MaxSpeed;
			}

			// Rastro duplo: energia viva + runa solta.
			if (Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
					Main.rand.NextVector2Circular(0.6f, 0.6f), 120, default, 1.2f);
				d.noGravity = true;
			}
			if (Main.rand.NextBool(6)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame,
					-Projectile.velocity * 0.15f, 130, default, 1.3f);
				d.noGravity = true;
			}

			Projectile.rotation += 0.15f;
			Lighting.AddLight(Projectile.Center, 0.45f, 0.15f, 0.7f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
					Main.rand.NextVector2Circular(2.5f, 2.5f), 120, default, 1.2f);
				d.noGravity = true;
			}
		}
	}
}