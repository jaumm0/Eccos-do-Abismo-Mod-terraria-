using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Orbe do Grimório do Vazio — REFEITO: o orbe "mais vivo" agora se alimenta:
	/// a cada ciclo ele procura projéteis hostis próximos e os DEVORA, crescendo
	/// em escala e dano (cap em 3 crescentes). Identidade: energia que se adapta.
	/// </summary>
	public class OrbeDoGrimorio : ModProjectile
	{
		private const int AbsorbInterval = 12;
		private const float AbsorbRadius = 70f;
		private const float MaxScale = 3f;

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 260;
			Projectile.tileCollide = true;
			Projectile.light = 0.35f;
		}

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.rotation += 0.15f;

			Lighting.AddLight(Projectile.Center, 0.3f, 0.1f, 0.45f);

			// Ondulação: o orbe nunca anda em linha reta.
			Projectile.velocity = Projectile.velocity.RotatedBy(Main.rand.NextFloat(-0.02f, 0.02f));

			// ---- Devorar projéteis hostis próximos ----
			if (Projectile.ai[0] % AbsorbInterval == 0 && Projectile.scale < MaxScale) {
				for (int i = 0; i < Main.maxProjectiles; i++) {
					Projectile p = Main.projectile[i];
					if (!p.active || !p.hostile || p.friendly)
						continue;

					if (Vector2.Distance(p.Center, Projectile.Center) > AbsorbRadius)
						continue;

					// Devorou: p morto, orbe cresce.
					p.Kill();
					Projectile.scale = System.Math.Min(MaxScale, Projectile.scale + 0.25f);
					Projectile.damage += 4;

					Fx.Ring(Projectile.Center, 22f * Projectile.scale, 10, DustID.Demonite, 1.5f);
					break;
				}
			}

			// Trail proporcional ao tamanho.
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Demonite,
					Main.rand.NextVector2Circular(1.5f, 1.5f), 100, default, Projectile.scale);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			Fx.Burst(Projectile.Center, 14f * Projectile.scale, 12, DustID.Demonite, 3f);
		}
	}
}