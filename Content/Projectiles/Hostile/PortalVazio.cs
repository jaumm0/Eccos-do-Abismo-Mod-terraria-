using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Portal do Vazio: rasgão no céu que anuncia a chuva de cometas do Zhyros.
	/// Inofensivo — é TELEGRAPH puro: pulsa, cospe anéis e some junto com a onda.
	/// </summary>
	public class PortalVazio : ModProjectile
	{
		private const int LifeTicks = 100;

		public override void SetDefaults() {
			Projectile.width = 96;
			Projectile.height = 96;
			Projectile.hostile = false; // telegraph nunca fere
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = LifeTicks;
			Projectile.penetrate = -1;
			Projectile.netImportant = true;
		}

		public override void AI() {
			if (Main.netMode != NetmodeID.Server) {
				// Abertura: anéis expandindo do centro (o "rasgo" acontecendo).
				if (Projectile.timeLeft > LifeTicks - 12f && Projectile.timeLeft % 4f == 0f)
					Fx.Ring(Projectile.Center, 20f + (LifeTicks - Projectile.timeLeft) * 3f, 10,
						DustID.Shadowflame, 1.5f);

				// Pulso constante: o portal "respira" enquanto cospe cometas.
				if (Main.rand.NextBool(3)) {
					float ang = Main.rand.NextFloat(MathHelper.TwoPi);
					Vector2 rim = Projectile.Center + (ang.ToRotationVector2() * 44f);
					Dust d = Dust.NewDustPerfect(rim, DustID.PurpleCrystalShard,
						-ang.ToRotationVector2() * 1.4f, 110, default, 1.2f);
					d.noGravity = true;
				}
				Lighting.AddLight(Projectile.Center, 0.45f, 0.18f, 0.8f);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// Fase de vida: abre (12t) → pulsa → fecha (12t).
			float t = 1f - Projectile.timeLeft / (float)LifeTicks;
			float scale;
			if (t < 0.12f)
				scale = 0.2f + (t / 0.12f) * 0.8f;        // abrindo
			else if (t > 0.88f)
				scale = (1f - t) / 0.12f;                  // fechando
			else
				scale = 1f + 0.08f * (float)System.Math.Sin(Projectile.timeLeft * 0.35f);

			// Rotação lenta: o rasgão "gira" sobre si mesmo.
			float rot = Main.GameUpdateCount * 0.015f;
			Color cor = lightColor * (0.5f + 0.3f * (float)System.Math.Sin(Projectile.timeLeft * 0.3f));

			Main.spriteBatch.Draw(tex, pos, null, cor, rot, tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
			return false;
		}
	}
}