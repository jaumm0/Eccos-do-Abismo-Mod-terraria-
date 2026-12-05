using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Onda rastejante de gel: nasce quando o Rei Slime pousa pesado
	/// (injeção de golpes via EcosDoAbismo.Content.GlobalNPCs.ReiSlimeGlobalNPC).
	/// Versão gelatinosa da OndaDeChoque do Colosso Abissal.
	/// </summary>
	public class OndaDeGel : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = true;
			// IA custom: sem gravidade; a onda se mantém na altura em que nasceu
			// (logo acima do piso onde o rei pousou).
			Projectile.light = 0.35f;
			Projectile.penetrate = -1;
		}

		public override void AI() {
			// Mantém velocidade horizontal constante (viaja pelo piso).
			float dir = Projectile.velocity.X >= 0f ? 1f : -1f;
			Projectile.velocity.X = dir * 7.5f;

			Projectile.rotation += 0.2f * dir;

			// Geleia levantando atrás da crista + brilho azul percorrendo a onda.
			if (Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(
					Projectile.Center + new Vector2(0f, 6f), DustID.BlueTorch,
					new Vector2(-dir * Main.rand.NextFloat(0.5f, 1.2f), Main.rand.NextFloat(-1.8f, -0.7f)),
					120, default, 1.1f);
				d.noGravity = true;
			}
			if (Main.rand.NextBool(5)) {
				Dust d2 = Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch,
					new Vector2(-dir * 0.4f, Main.rand.NextFloat(-1.4f, -0.4f)), 120, default, 1.2f);
				d2.noGravity = true;
			}

			Lighting.AddLight(Projectile.Center, 0.15f, 0.25f, 0.4f);
		}
	}
}