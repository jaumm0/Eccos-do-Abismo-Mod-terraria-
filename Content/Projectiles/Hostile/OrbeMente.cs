using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Orbe da Mente: esfera de psi condensado que CAÇA O PENSAMENTO do jogador.
	/// Nasce em leque do núcleo do Zhyros, flutua um instante e então trava no
	/// alvo (perseguição suave — dá para "cortar" a curva com movimento lateral).
	/// ai[0] = 0 → teleguiado · 1 → reto (usado na Explosão Telepática).
	/// </summary>
	public class OrbeMente : ModProjectile
	{
		private const int HomingDelay = 22;   // flutua antes de travar no alvo
		private const float Accel = 0.18f;
		private const float MaxSpeed = 8.5f;

		private ref float Mode => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false; // o psi atravessa o mundo
			Projectile.timeLeft = 300;
			Projectile.penetrate = 1;
			Projectile.light = 0.6f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// Pulso de nascimento: o orbe "acende" nos primeiros ticks.
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				for (int i = 0; i < 8; i++) {
					Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
						Main.rand.NextVector2Circular(2.5f, 2.5f), 100, default, 1.2f);
					d.noGravity = true;
				}
			}

			if (Mode == 0f) {
				// Perseguição suave: acelera NA DIREÇÃO do jogador (corta curvas).
				if (Projectile.timeLeft < 300 - HomingDelay) {
					Vector2 aim = Main.player[Main.myPlayer].Center - Projectile.Center;
					aim.Normalize();
					aim *= Accel;
					Projectile.velocity = (Projectile.velocity * 30f + aim) / 31f;
					if (Projectile.velocity.Length() > MaxSpeed)
						Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MaxSpeed;
				}
			}

			// Rastro: psi se desfazendo atrás do orbe.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
					-Projectile.velocity * 0.1f, 90, default, 1.1f);
				d.noGravity = true;
			}

			Projectile.rotation += 0.12f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame,
					Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			float pulse = 1f + 0.12f * (float)System.Math.Sin(Projectile.timeLeft * 0.4f);

			// Glow por baixo (o orbe é energia antes de ser sólido).
			Color glow = new Color(160, 80, 255) * 0.55f;
			spriteBatchDraw(tex, pos, glow, pulse * 1.5f);
			spriteBatchDraw(tex, pos, lightColor, pulse);
			return false;
		}

		private void spriteBatchDraw(Texture2D tex, Vector2 pos, Color color, float scale) {
			Main.spriteBatch.Draw(tex, pos, null, color, Projectile.rotation,
				tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
		}
	}
}