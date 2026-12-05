using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Cometa do Vazio: fragmento de escuridão caindo dos portais do Zhyros.
	/// Desce acelerando, corrige levemente a trajetória para o jogador (o rastro
	/// revela a curva) e explode em psi ao terminar.
	/// </summary>
	public class CometaVazio : ModProjectile
	{
		private const float HomingX = 0.055f; // correção lateral suave (legível)

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 40;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = true; // o cometa MORRE no chão (explode aí)
			Projectile.timeLeft = 360;
			Projectile.penetrate = 1;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// Acelera a queda.
			Projectile.velocity.Y += 0.12f;
			if (Projectile.velocity.Y > 14f)
				Projectile.velocity.Y = 14f;

			// Correção lateral em direção ao jogador — sutil: dá para escapar.
			Player player = Main.player[Main.myPlayer];
			float dx = player.Center.X - Projectile.Center.X;
			Projectile.velocity.X += System.Math.Clamp(dx * 0.0004f, -HomingX, HomingX);

			// Rastro de Vazio: o céu deixa uma ferida roxa atrás do cometa.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(6f, 10f),
					DustID.Shadowflame, new Vector2(0f, -1.2f), 100, default, 1.3f);
				d.noGravity = true;
			}
			if (Main.netMode != NetmodeID.Server)
				Lighting.AddLight(Projectile.Center, 0.35f, 0.12f, 0.6f);

			// O nariz aponta para onde cai.
			Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
		}

		public override void OnKill(int timeLeft) {
			// Impacto: burst de psi + poeira de Vazio.
			for (int i = 0; i < 14; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
					Main.rand.NextVector2Circular(4f, 4f), 110, default, 1.5f);
				d.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.8f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			float pulse = 1f + 0.1f * (float)System.Math.Sin(Projectile.timeLeft * 0.5f);

			Color glow = new Color(140, 70, 240) * 0.5f;
			Main.spriteBatch.Draw(tex, pos, null, glow, Projectile.rotation,
				tex.Size() * 0.5f, pulse * 1.4f, SpriteEffects.None, 0f);
			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation,
				tex.Size() * 0.5f, pulse, SpriteEffects.None, 0f);
			return false;
		}
	}
}