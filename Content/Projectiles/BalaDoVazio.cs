using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Bala condensada de Vazio do Rifle do Vazio — REFEITO:
	/// projétil agulha com trail; ao cravar num inimigo, chance de rasgar
	/// uma Micro-Fenda no local (pulso AoE amigável).
	/// </summary>
	public class BalaDoVazio : ModProjectile
	{
		private const float FendaChance = 0.25f;

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = true;
			Projectile.light = 0.3f;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.25f, 0.08f, 0.35f);

			if (Main.rand.NextBool(6)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Demonite, -Projectile.velocity * 0.08f, 100, default, 0.6f);
				d.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.myPlayer != Projectile.owner || Main.rand.NextFloat() >= FendaChance)
				return;

			Projectile.NewProjectile(Projectile.GetSource_OnHit(target), Projectile.Center, Vector2.Zero,
				ModContent.ProjectileType<MicroFenda>(), (int)(Projectile.damage * 0.5f), 1f, Projectile.owner);
		}

		public override void OnKill(int timeLeft) {
			Fx.Burst(Projectile.Center, 8f, 4, DustID.Demonite, 2.5f);
		}
	}
}