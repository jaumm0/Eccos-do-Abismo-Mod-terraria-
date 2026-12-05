using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Esporo do Vazio: projétil da Rainha do Vazio. Voa devagar e curva
	/// suavemente na direção do alvo — pune ficar parado, mas se esquiva
	/// com ritmo o esporo demora a reencontrar o jogador.
	/// </summary>
	public class EsporoDoVazio : ModProjectile
	{
		private const float HomingStrength = 0.06f;
		private const float MaxSpeed = 6f;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;

			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 360;
			Projectile.light = 0.3f;
		}

		public override void AI() {
			Projectile.rotation += 0.12f;

			Player target = Main.player[(int)Projectile.ai[0]];

			// Curvatura constante em direção ao alvo, com teto de velocidade.
			if (target.active) {
				Vector2 aim = target.Center - Projectile.Center;
				if (aim.LengthSquared() > 1f)
					Projectile.velocity += Vector2.Normalize(aim) * HomingStrength;

				if (Projectile.velocity.Length() > MaxSpeed)
					Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MaxSpeed;
			}

			if (Main.rand.NextBool(6)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Demonite, -Projectile.velocity * 0.2f, 100, default, 0.9f);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Demonite,
					Main.rand.NextFloat(-1.2f, 1.2f), Main.rand.NextFloat(-1.2f, 1.2f));
			}
		}
	}
}