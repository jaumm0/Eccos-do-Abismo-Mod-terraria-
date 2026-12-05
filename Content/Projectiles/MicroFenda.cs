using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Micro-Fenda: pulso-anel AoE amigável, aberto por impactos especiais
	/// (bala-fenda do Rifle, colapso do Cajado). Não colide com tiles; cresce
	/// e dana cada inimigo uma vez via hitbox animada.
	/// </summary>
	public class MicroFenda : ModProjectile
	{
		private const int Lifetime = 18;

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Lifetime;
			Projectile.tileCollide = false;
			Projectile.light = 0.4f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1; // cada NPC uma vez
		}

		public override void AI() {
			Projectile.ai[0]++;
			float progress = Projectile.ai[0] / Lifetime;

			// Anel expande e some.
			Projectile.scale = 0.4f + 1.6f * progress;
			Projectile.velocity = Vector2.Zero;

			int size = (int)(26 * Projectile.scale);
			Projectile.position = Projectile.Center - new Vector2(size, size) * 0.5f;
			Projectile.width = size;
			Projectile.height = size;

			Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.7f);

			// Borda do anel em expansão.
			if (Main.rand.NextBool(2)) {
				Vector2 edge = ((float)Main.rand.NextDouble() * MathHelper.TwoPi).ToRotationVector2() * (13f * Projectile.scale);
				Dust d = Dust.NewDustPerfect(Projectile.Center + edge_offset(edge, progress), DustID.Demonite,
					edge * 0.12f, 140, default, 1.1f);
				d.noGravity = true;
			}
		}

		// Desloca um pouco o spawn para fora conforme o anel cresce.
		private static Vector2 edge_offset(Vector2 dir, float progress) {
			return dir * (progress * 18f);
		}

		public override void OnKill(int timeLeft) {
			Fx.Ring(Projectile.Center, 20f * Projectile.scale, 12, DustID.Demonite, 2.5f);
		}
	}
}