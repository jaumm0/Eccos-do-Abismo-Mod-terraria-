using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Esfera da Iluminação: orbe de luz dourada condensada que CAÇA a fé do
	/// jogador. Nasce em leque ou em anel das mãos do Buda Celestial e persegue
	/// suavemente — dá para "cortar" a curva com movimento lateral.
	/// ai[0] = 0 → teleguiada · 1 → reto (usada em anéis e explosões).
	/// </summary>
	public class EsferaDaIluminacao : ModProjectile
	{
		private const int HomingDelay = 18;   // flutua antes de travar no alvo
		private const float Accel = 0.16f;
		private const float MaxSpeed = 8f;

		private ref float Mode => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false; // a luz atravessa o mundo
			Projectile.timeLeft = 300;
			Projectile.penetrate = 1;
			Projectile.light = 0.7f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// Pulso de nascimento: a esfera "acende" nos primeiros ticks.
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				for (int i = 0; i < 8; i++) {
					Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin,
						Main.rand.NextVector2Circular(2.5f, 2.5f), 100, default, 1.2f);
					d.noGravity = true;
				}
			}

			if (Mode == 0f) {
				// Perseguição suave: acelera NA DIREÇÃO do jogador.
				if (Projectile.timeLeft < 300 - HomingDelay) {
					Vector2 aim = Main.player[Main.myPlayer].Center - Projectile.Center;
					aim.Normalize();
					aim *= Accel;
					Projectile.velocity = (Projectile.velocity * 30f + aim) / 31f;
					if (Projectile.velocity.Length() > MaxSpeed)
						Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MaxSpeed;
				}
			}

			// Rastro: luz se desfazendo atrás da esfera.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.AmberBolt,
					-Projectile.velocity * 0.1f, 90, default, 1.1f);
				d.noGravity = true;
			}

			Projectile.rotation += 0.1f;
			Lighting.AddLight(Projectile.Center, 0.45f, 0.35f, 0.1f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Torch,
					Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			float pulse = 1f + 0.12f * (float)System.Math.Sin(Projectile.timeLeft * 0.4f);

			// Glow por baixo (a esfera é luz antes de ser sólida).
			Color glow = new Color(255, 220, 120) * 0.55f;
			Draw(tex, pos, glow, pulse * 1.5f);
			Draw(tex, pos, lightColor, pulse);
			return false;
		}

		private void Draw(Texture2D tex, Vector2 pos, Color color, float scale) {
			Main.spriteBatch.Draw(tex, pos, null, color, Projectile.rotation,
				tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
		}
	}
}