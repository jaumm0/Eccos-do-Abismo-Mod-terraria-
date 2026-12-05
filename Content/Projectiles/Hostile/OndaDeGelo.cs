using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Onda de Gelo: onda de gelem do UIVO DO RAGNAROK. Lenta, grande e
	/// penetrante — não desvia, ATRAVESSA: a defesa é distância e cobertura.
	/// </summary>
	public class OndaDeGelo : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 30;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false; // a onda flui sobre o terreno
			Projectile.timeLeft = 240;
			Projectile.penetrate = -1;      // atravessa e continua
			Projectile.light = 0.5f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.X > 0f ? 0f : (float)System.Math.PI;

			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(30f, 24f),
					DustID.Snow, new Vector2(0f, -0.4f), 100, default, 1.3f);
				d.noGravity = true;
			}

			// Onda mantém ritmo constante (não acelera, não cai).
			Projectile.velocity.X = System.Math.Sign(Projectile.velocity.X) * 4.5f;
			Projectile.velocity.Y = 0f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 10; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
					Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			SpriteEffects fx = Projectile.velocity.X > 0f ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

			float pulse = 1f + 0.08f * (float)System.Math.Sin(Main.GameUpdateCount * 0.2f);
			Color glow = new Color(120, 200, 255) * 0.4f;
			Main.spriteBatch.Draw(tex, pos, null, glow, 0f,
				tex.Size() * 0.5f, 0.7f * pulse, fx, 0f);

			Main.spriteBatch.Draw(tex, pos, null, lightColor, 0f,
				tex.Size() * 0.5f, 0.65f * pulse, fx, 0f);
			return false;
		}
	}
}