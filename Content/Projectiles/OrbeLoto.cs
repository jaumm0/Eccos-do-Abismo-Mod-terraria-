using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Orbe do Cajado do Lótus Celestial: pétala-orbe teleguiada que persegue
	/// o inimigo mais próximo em curvas suaves e desaba em pétalas ao morrer.
	/// </summary>
	public class OrbeLoto : ModProjectile
	{
		private const int HomingDelay = 8;

		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 220;
			Projectile.tileCollide = false;
			Projectile.light = 0.4f;
		}

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.rotation += 0.12f;

			Lighting.AddLight(Projectile.Center, 0.55f, 0.4f, 0.2f);

			// Teleguiado suave: só depois de um respiro inicial, e curva devagar.
			if (Projectile.ai[0] > HomingDelay) {
				NPC target = FindTarget(560f);
				if (target != null) {
					Vector2 desired = Vector2.Normalize(target.Center - Projectile.Center) * 10f;
					Projectile.velocity = Vector2.Normalize(
						Vector2.Lerp(Projectile.velocity, desired, 0.06f)) * 10f;
				}
			}

			// Trail de pétalas de luz.
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin,
					Main.rand.NextVector2Circular(1.2f, 1.2f), 100, default, 1.0f);
				d.noGravity = true;
			}
		}

		private NPC FindTarget(float range) {
			NPC target = null;
			float best = range;
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC npc = Main.npc[i];
				if (!npc.active || npc.friendly || npc.lifeMax <= 5 || npc.dontTakeDamage)
					continue;
				float dist = Vector2.Distance(npc.Center, Projectile.Center);
				if (dist < best) {
					best = dist;
					target = npc;
				}
			}
			return target;
		}

		public override void OnKill(int timeLeft) {
			Fx.Burst(Projectile.Center, 12f, 10, DustID.GoldCoin, 2.5f);
		}
	}
}