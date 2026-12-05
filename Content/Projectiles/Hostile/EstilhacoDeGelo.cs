using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Estilhaço de Gelo: fragmento de gelo cuspido pelo Fenrir em mordidas,
	/// garras e uivos. Leve arco de gravidade — a defesa é se mover fora da
	/// linha da boca, não pular no lugar.
	/// </summary>
	public class EstilhacoDeGelo : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 180;
			Projectile.penetrate = 1;
			Projectile.light = 0.45f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// Gravidade leve: o estilhaço cai como cristal solto.
			Projectile.velocity.Y += 0.09f;
			if (Projectile.velocity.Y > 9f)
				Projectile.velocity.Y = 9f;

			Projectile.rotation = Projectile.velocity.ToRotation();

			// Rastro: névoa de neve atrás do cristal.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Snow,
					-Projectile.velocity * 0.1f, 90, default, 1.1f);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 5; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
					Main.rand.NextVector2Circular(2.2f, 2.2f), 90, default, 1.0f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// Glow frio atrás do cristal.
			Color glow = new Color(120, 200, 255) * 0.45f;
			Main.spriteBatch.Draw(tex, pos, null, glow, Projectile.rotation,
				tex.Size() * 0.5f, 0.5f, SpriteEffects.None, 0f);

			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation,
				tex.Size() * 0.5f, 0.4f, SpriteEffects.None, 0f);
			return false;
		}
	}
}