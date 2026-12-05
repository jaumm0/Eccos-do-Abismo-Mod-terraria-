using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Rasgo Dimensional: a "lança" do rasgo de energia — projétil-lâmina RÁPIDO
	/// disparado pelo Guardião na Fase 2. Rastro denso + som — a defesa é mover-se
	/// entre os disparos em sequência, nunca ficar no eixo do chefe.
	/// </summary>
	public class RasgoDimensional : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = 3;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.light = 0.8f;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			// Rastro denso no eixo da lâmina.
			if (Main.rand.NextBool()) {
				Dust d = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.8f, DustID.PurpleCrystalShard,
					-Projectile.velocity * 0.12f, 130, default, 1.3f);
				d.noGravity = true;
			}
			if (Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame,
					Main.rand.NextVector2Circular(1.2f, 1.2f), 100, default, 1.4f);
				d.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.8f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 10; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame,
					Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, 1.5f), 0, default, 1.3f);
			}
		}
	}
}