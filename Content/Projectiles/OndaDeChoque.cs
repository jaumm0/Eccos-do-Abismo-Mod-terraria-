using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Onda de choque terrestre criada quando o Guardião Esquecido atinge o chao
	/// com seu golpe de esmagamento. Via pelo chao nas duas direcoes.
	/// </summary>
	public class OndaDeChoque : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = true;
			// IA custom (aiStyle -1): a engine nao aplica gravidade, e a onda
			// se mantem exatamente na altura em que nasceu.
			Projectile.light = 0.3f;
			Projectile.penetrate = -1;
		}

		public override void AI() {
			// Mantem velocidade horizontal constante (viaja pelo piso).
			float dir = Projectile.velocity.X >= 0f ? 1f : -1f;
			Projectile.velocity.X = dir * 7.5f;

			Projectile.rotation += 0.2f * dir;

			// Respingos de pedra levantando atrás da crista + energia do Vazio
			// rastejando (a poeira Demonite antiga era escura demais para ler).
			if (Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(
					Projectile.Center + new Vector2(0f, 6f), DustID.Stone,
					new Vector2(-dir * Main.rand.NextFloat(0.5f, 1.2f), Main.rand.NextFloat(-1.8f, -0.7f)),
					120, default, 1.1f);
				d.noGravity = true;
			}
			if (Main.rand.NextBool(5)) {
				Dust d2 = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame,
					new Vector2(-dir * 0.4f, Main.rand.NextFloat(-1.4f, -0.4f)), 120, default, 1.2f);
				d2.noGravity = true;
			}

			Lighting.AddLight(Projectile.Center, 0.3f, 0.2f, 0.15f);
		}
	}
}