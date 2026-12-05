using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Runa do Cajado do Colapso: voa devagar, para, telegrafa com um anel
	/// crescendo e então COLAPSa em uma explosão AoE (MicroFenda grande).
	/// Padrão telegraph do mod aplicado a uma arma de mágica (§4.4).
	/// </summary>
	public class ColapsoRune : ModProjectile
	{
		// Estados: 0 = voando, 1 = armada (telegraph), 2 = colapsou (spawn burst e morre)
		private const float StateFly = 0f;
		private const float StateArm = 1f;

		private const int FlyTime = 34;
		private const int ArmTime = 26;

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
			Projectile.light = 0.4f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.ai[1]++;

			if (Projectile.ai[0] == StateFly) {
				Projectile.velocity *= 0.96f;

				// Partículas espirais enquanto voa.
				if (Main.rand.NextBool(3)) {
					Vector2 orbit = ((Projectile.ai[1] * 0.4f)).ToRotationVector2() * 14f;
					Dust d = Dust.NewDustPerfect(Projectile.Center + orbit, DustID.Demonite, -orbit * 0.1f, 120, default, 0.9f);
					d.noGravity = true;
				}

				if (Projectile.ai[1] >= FlyTime || Projectile.velocity.Length() < 1.2f) {
					Projectile.ai[0] = StateArm;
					Projectile.ai[1] = 0;
					Projectile.velocity = Vector2.Zero;
					Projectile.netUpdate = true;
				}
			}
			else if (Projectile.ai[0] == StateArm) {
				float progress = Projectile.ai[1] / ArmTime;

				// Telegraph: anel que se fecha e tremula.
				Fx.Ring(Projectile.Center, 40f * (1f - progress * 0.5f), 4, DustID.Demonite, -0.5f);

				if (Projectile.ai[1] >= ArmTime) {
					// Colapso!
					Fx.Burst(Projectile.Center, 30f, 16, DustID.Demonite, 5f);
					Fx.Shake(5f);

					if (Main.netMode != NetmodeID.MultiplayerClient) {
						int fenda = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center,
							Vector2.Zero, ModContent.ProjectileType<MicroFenda>(),
							(int)(Projectile.damage * 1.4f), 3f, Projectile.owner);
						Main.projectile[fenda].width = 30;
					}

					Projectile.Kill();
				}
			}

			Lighting.AddLight(Projectile.Center, 0.4f, 0.15f, 0.6f);
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			// A runa para ao tocar algo — vira a telegrafa do colapso ali.
			Projectile.velocity = Vector2.Zero;
			return false;
		}
	}
}