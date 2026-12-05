using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Gota de gelatina: cai do céu na Chuva de Gel do Rei Slime e estoura
	/// para cima no pouso dele (esguicho da fase 2). Estoura no primeiro
	/// impacto com o terreno.
	/// </summary>
	public class GotaDeGel : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = 1;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 420;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.22f;
			if (Projectile.velocity.Y > 13f)
				Projectile.velocity.Y = 13f;

			if (Main.rand.NextBool(12)) {
				Dust.NewDustPerfect(Projectile.Center + new Vector2(0f, 4f), DustID.BlueTorch,
					new Vector2(0f, Main.rand.NextFloat(0.2f, 1f)), 120, default, 0.9f);
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BlueTorch,
					Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2.5f, 0.5f));
			}
		}
	}
}