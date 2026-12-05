using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Flecha do Arco do Eclipse: ao cravar, rasga-se em três estilhaços
	/// (ver <see cref="EstilhaEclipse"/>) — identidade da arma é a fragmentação.
	/// </summary>
	public class FlechaEclipse : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 400;
			Projectile.tileCollide = true;
			Projectile.aiStyle = 0;
			Projectile.light = 0.35f;
		}

		public override void AI() {
			// Gravidade natural, mas mais suave que uma flecha comum.
			Projectile.velocity.Y += 0.06f;
			Projectile.rotation = Projectile.velocity.ToRotation();

			// Trail curto emitindo luz fria.
			if (Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Demonite,
					-Projectile.velocity * 0.08f, 130, default, 0.8f);
				d.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Fragmentar(3 + Main.rand.Next(2));
		}

		public override void OnKill(int timeLeft) {
			Fragmentar(3);
			Fx.Burst(Projectile.Center, 10f, 6, DustID.Demonite, 3f);
		}

		/// <summary>Rasga a flecha em estilhaços que irradiam do ponto de impacto.</summary>
		private void Fragmentar(int count) {
			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			for (int i = 0; i < count; i++) {
				float angle = -MathHelper.PiOver2 + (i - (count - 1) / 2f) * 0.5f;
				Vector2 vel = angle.ToRotationVector2() * (8f + Main.rand.NextFloat(-1f, 1f));
				Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel,
					ModContent.ProjectileType<EstilhaEclipse>(), (int)(Projectile.damage * 0.6f), 1.5f, Projectile.owner);
			}
		}
	}
}