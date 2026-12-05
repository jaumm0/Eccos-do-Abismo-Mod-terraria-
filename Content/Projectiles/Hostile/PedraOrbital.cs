using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Pedra orbital da fase final do Guardião Esquecido: rocha de escombros
	/// que orbita o chefe e causa dano por contato. Morre junto com o chefe.
	/// </summary>
	public class PedraOrbital : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 1800;
			Projectile.light = 0.25f;
		}

		public override void AI() {
			// ai[0] = ângulo; orbita o "dono" (o Guardião) a 90px.
			int ownerIndex = (int)Projectile.ai[1];
			NPC owner = Main.npc[ownerIndex];

			if (!owner.active) {
				Projectile.Kill();
				return;
			}

			Projectile.ai[0] += 0.045f;
			Vector2 target = owner.Center + Projectile.ai[0].ToRotationVector2() * 92f;
			Projectile.position = target - Projectile.Size * 0.5f;

			Projectile.rotation += 0.08f;

			if (Main.rand.NextBool(14)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Demonite, Vector2.Zero, 120, default, 0.8f);
				d.noGravity = true;
			}
		}
	}
}