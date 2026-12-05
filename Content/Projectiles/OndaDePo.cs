using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Onda de Pó: crescente liberado pela Foice Da Chegada a cada golpe.
	/// Perfura alguns inimigos e apodrece rápido — recompensa quem encosta.
	/// </summary>
	public class OndaDePo : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;

			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Melee;

			Projectile.penetrate = 3;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
			Projectile.light = 0.3f;
		}

		public override void AI() {
			Projectile.rotation += 0.18f;

			if (Main.rand.NextBool(5)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1f);
				d.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			// Recuo de pó: pequeno empurrão na direção do golpe.
			target.velocity += Projectile.velocity * 0.12f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame,
					Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, 1.5f));
			}
		}
	}
}