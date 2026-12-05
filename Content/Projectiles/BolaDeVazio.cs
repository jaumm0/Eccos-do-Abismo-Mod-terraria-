using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Esfera de energia do Vazio disparada pelo Guardião Esquecido e pelas
	/// criaturas do Abismo durante a Noite do Vazio.
	/// </summary>
	public class BolaDeVazio : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = true;
			Projectile.penetrate = -1;
			Projectile.light = 0.55f;
		}

		public override void AI() {
			Projectile.rotation += 0.1f;

			// Rastro vivo: aura violeta colada na esfera + fagulhas do núcleo.
			Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
				Main.rand.NextVector2Circular(0.5f, 0.5f), 110, default, 1.3f);
			d.noGravity = true;

			if (Main.rand.NextBool(5)) {
				Dust d2 = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame,
					-Projectile.velocity * 0.12f, 130, default, 1.2f);
				d2.noGravity = true;
			}

			Lighting.AddLight(Projectile.Center, 0.4f, 0.12f, 0.65f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 12; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
					Main.rand.NextVector2Circular(2.2f, 2.2f), 110, default, Main.rand.NextFloat(1.0f, 1.6f));
				d.noGravity = true;
			}
		}
	}
}