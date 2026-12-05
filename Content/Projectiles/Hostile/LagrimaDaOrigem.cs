using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Lágrima Da Origem: gota de Vazio condensado. Homing firme e veloz —
	/// a punição por ficar longe do chefe final.
	/// </summary>
	public class LagrimaDaOrigem : ModProjectile
	{
		private const float HomingStrength = 0.11f;
		private const float MaxSpeed = 8f;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;

			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
			Projectile.light = 0.5f;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			Player target = Main.player[(int)Projectile.ai[0]];

			if (target.active) {
				Vector2 aim = target.Center - Projectile.Center;
				if (aim.LengthSquared() > 1f)
					Projectile.velocity += Vector2.Normalize(aim) * HomingStrength;

				if (Projectile.velocity.Length() > MaxSpeed)
					Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MaxSpeed;
			}

			if (Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, -Projectile.velocity * 0.15f, 100, default, 1f);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame,
					Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, 1.5f));
			}
		}
	}
}