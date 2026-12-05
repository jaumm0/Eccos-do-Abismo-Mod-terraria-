using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Machado Abissal lançado (botão alternativo): bumerangue de pedra abissal.
	/// Fase 1: vai; Fase 2: volta para o dono como um eco desgastado.
	/// </summary>
	public class MachadoVoador : ModProjectile
	{
		// Estado 0: indo; Estado 1: retornando.
		private const float StateOut = 0f;
		private const float StateReturn = 1f;

		private const int OutTicks = 18;

		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false; // bumerangues do mod voltam através de nada
			Projectile.light = 0.3f;
		}

		public override void AI() {
			Projectile.rotation += 0.35f * System.Math.Sign(Projectile.velocity.X + 0.001f);

			// Trail de estradas.
			if (Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Demonite, -Projectile.velocity * 0.1f, 120, default, 0.8f);
				d.noGravity = true;
			}

			if (Projectile.ai[0] == StateOut) {
				Projectile.ai[1]++;
				if (Projectile.ai[1] >= OutTicks) {
					Projectile.ai[0] = StateReturn;
					Projectile.netUpdate = true;
				}
				return;
			}

			// Retorno: acelera de volta ao dono; some ao chegar.
			Player owner = Main.player[Projectile.owner];
			Vector2 toOwner = owner.Center - Projectile.Center;
			float dist = toOwner.Length();

			if (dist < 24f) {
				Projectile.Kill();
				return;
			}

			Vector2 desired = Vector2.Normalize(toOwner) * 14f;
			Projectile.velocity += (desired - Projectile.velocity) * 0.25f;

			// Fail-safe: nunca ficar navegando eternamente.
			if (Projectile.ai[1]++ > 300)
				Projectile.Kill();

			Lighting.AddLight(Projectile.Center, 0.2f, 0.08f, 0.3f);
		}

		public override void OnKill(int timeLeft) {
			Fx.Burst(Projectile.Center, 10f, 5, DustID.Demonite, 2.5f);
		}
	}
}