using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Raio da Sabedoria: lanceta de luz pura disparada das mãos do Buda.
	/// Rápida e reta — mover PERPENDICULAR ao eixo, nunca pular no lugar
	/// (mesma leitura do Raio Psiônico do Zhyros, agora na fé).
	/// </summary>
	public class RaioDaSabedoria : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 140;
			Projectile.penetrate = 1;
			Projectile.light = 0.7f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// Rastro de luz se desfazendo atrás da lanceta.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.5f,
					DustID.AmberBolt, -Projectile.velocity * 0.06f, 100, default, 1.3f);
				d.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.4f, 0.15f);
		}

		public override void OnKill(int timeLeft) {
			Fade();
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) {
			Fade();
		}

		private void Fade() {
			for (int i = 0; i < 10; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin,
					Main.rand.NextVector2Circular(3.5f, 3.5f), 120, default, 1.4f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			// A textura é uma coluna vertical: deitamos na direção do voo.
			float rot = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

			Color glow = new Color(255, 225, 140) * 0.5f;
			Main.spriteBatch.Draw(tex, pos, null, glow, rot, tex.Size() * 0.5f, 0.5f, SpriteEffects.None, 0f);
			Main.spriteBatch.Draw(tex, pos, null, lightColor, rot, tex.Size() * 0.5f, 0.28f, SpriteEffects.None, 0f);
			return false;
		}
	}
}