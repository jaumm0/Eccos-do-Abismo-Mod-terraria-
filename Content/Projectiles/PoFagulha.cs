using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Fagulha de Pó: projétil do Fuzil Da Chegada. Vai direto, perfura pouco
	/// e solta rastro de pó — o "tiro" do bioma.
	/// </summary>
	public class PoFagulha : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;

			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Ranged;

			Projectile.penetrate = 2;
			Projectile.timeLeft = 130;
			Projectile.tileCollide = true;
			Projectile.light = 0.35f;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();

			if (Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 0.8f);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame,
					Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f));
			}
		}
	}
}