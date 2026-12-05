using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Nova de Gelo: a explosão de gelem do SALTO DE FENRIR. Estática, breve e
	/// radial — telegrafada pelo salto em si: sair de baixo antes do pouso.
	/// </summary>
	public class NovaDeGelo : ModProjectile
	{
		// Duração da explosão e quando o dano fica ativo (flash de abertura).
		private const float LifeTime = 26f;
		private const float DamageUntil = 14f;

		public override void SetDefaults() {
			Projectile.width = 90;
			Projectile.height = 80;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = (int)LifeTime;
			Projectile.penetrate = -1;
			Projectile.light = 0.8f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// O dano vale só no flash de abertura; depois é visual pura.
			if (Projectile.ai[0] >= DamageUntil)
				Projectile.damage = 0;
			Projectile.ai[0]++;

			if (Main.netMode != NetmodeID.Server) {
				if (Projectile.ai[0] < DamageUntil) {
					Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(60f, 50f),
						DustID.BlueCrystalShard, new Vector2(0f, -0.5f), 110, default, 1.5f);
					d.noGravity = true;
				}
				Lighting.AddLight(Projectile.Center, 0.4f, 0.7f, 1.0f);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			float t = System.Math.Min(Projectile.ai[0] / LifeTime, 1f);

			// Abre rápido e desvanece: 0.4 → 1.0 de escala, alpha caindo.
			float scale = 0.4f + 0.8f * t;
			float alpha = 1f - t * 0.85f;

			Color glow = new Color(120, 200, 255) * 0.5f * alpha;
			Main.spriteBatch.Draw(tex, Projectile.Center - Main.screenPosition, null, glow, 0f,
				tex.Size() * 0.5f, scale * 1.15f, SpriteEffects.None, 0f);

			Color core = lightColor * alpha;
			Main.spriteBatch.Draw(tex, Projectile.Center - Main.screenPosition, null, core, 0f,
				tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
			return false;
		}
	}
}