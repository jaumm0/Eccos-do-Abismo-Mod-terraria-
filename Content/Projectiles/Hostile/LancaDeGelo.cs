using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Lança de Gelo: arpão de gelo sólido arremessado pelo Fenrir. MUITO
	/// rápida, em linha reta — a defesa é o telegraph da carga antes do tiro.
	/// </summary>
	public class LancaDeGelo : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 120;
			Projectile.penetrate = 1;
			Projectile.light = 0.6f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();

			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
					-Projectile.velocity * 0.08f, 80, default, 1.1f);
				d.noGravity = true;
			}

			Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 18f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Snow,
					Main.rand.NextVector2Circular(2.5f, 2.5f), 90, default, 1.1f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// Estela de gelo esticada atrás da lança.
			Color glow = new Color(150, 210, 255) * 0.5f;
			Main.spriteBatch.Draw(tex, pos, null, glow, Projectile.rotation,
				tex.Size() * 0.5f, new Vector2(1.8f, 1.2f) * 0.5f, SpriteEffects.None, 0f);

			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation,
				tex.Size() * 0.5f, 0.45f, SpriteEffects.None, 0f);
			return false;
		}
	}
}