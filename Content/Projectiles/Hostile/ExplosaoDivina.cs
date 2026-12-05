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
	/// Explosão Divina: o estouro de luz do Despertar e do Círculo da
	/// Purificação. Um único anel que expande e fere uma vez — leitura de
	/// "afaste-se do centro".
	/// </summary>
	public class ExplosaoDivina : ModProjectile
	{
		private const int LifeTime = 30;

		public override void SetDefaults() {
			Projectile.width = 140;
			Projectile.height = 140;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = LifeTime;
			Projectile.penetrate = 1;
			Projectile.netImportant = true;
			Projectile.light = 0.9f;
		}

		public override void AI() {
			float life = 1f - Projectile.timeLeft / (float)LifeTime;

			if (Main.netMode != NetmodeID.Server && Projectile.timeLeft == LifeTime - 1) {
				Fx.Burst(Projectile.Center, 120f, 26, DustID.GoldCoin, 5.5f);
				Fx.Ring(Projectile.Center, 100f, 20, DustID.AmberBolt, 2.2f);
			}
			Lighting.AddLight(Projectile.Center, 1.1f * (1f - life), 0.85f * (1f - life), 0.35f * (1f - life));
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			float life = 1f - Projectile.timeLeft / (float)LifeTime;
			float scale = 0.5f + 1.6f * life;
			float alpha = 1f - life * life;

			Vector2 pos = Projectile.Center - Main.screenPosition;
			Color glow = new Color(255, 225, 140) * alpha * 0.7f;
			Main.spriteBatch.Draw(tex, pos, null, glow, 0f, tex.Size() * 0.5f, scale * 1.5f, SpriteEffects.None, 0f);
			Main.spriteBatch.Draw(tex, pos, null, lightColor * alpha, life * 0.4f, tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
			return false;
		}
	}
}