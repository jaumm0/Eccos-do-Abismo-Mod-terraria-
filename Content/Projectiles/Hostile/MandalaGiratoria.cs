using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Mandala Giratória: a roda da lei girando. Nasce junto ao Buda, orbita um
	/// instante ao redor dele e então ESPIRA para fora em espiral lenta — a
	/// leitura é "siga o vão entre as rodas". A rotação é contínua (o sprite é
	/// simétrico, o giro não salta).
	/// ai[0] = fase de vida (0 orbitando, 1 espiralando para fora).
	/// ai[1] = quemAmI do dono (para orbitar o Buda).
	/// </summary>
	public class MandalaGiratoria : ModProjectile
	{
		private const int OrbitTime = 90;      // ticks girando junto ao Buda
		private const float SpiralSpeed = 3.2f;

		private ref float Phase => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 120;
			Projectile.height = 120;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
			Projectile.penetrate = -1;          // atravessa e continua girando
			Projectile.light = 0.8f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Phase += 1f / 60f; // 0 → 1 durante a órbita

			if (Phase < 1f) {
				// Órbita: acompanha o dono, fechando o círculo.
				NPC owner = Main.npc[(int)Projectile.ai[1]];
				if (owner.active) {
					float ang = Projectile.timeLeft * 0.05f;
					Vector2 anchor = owner.Center + new Vector2(0f, -20f);
					Projectile.Center = Vector2.Lerp(Projectile.Center,
						anchor + (ang % MathHelper.TwoPi).ToRotationVector2() * 150f, 0.08f);
				}
			}
			else {
				// Espiral: deriva para fora em linha reta, girando.
				if (Projectile.velocity.Length() < SpiralSpeed)
					Projectile.velocity = Vector2.Normalize(Projectile.velocity + new Vector2(0.01f)) * SpiralSpeed;
			}

			Projectile.rotation += 0.06f;
			Projectile.velocity *= 0.995f;

			// Pó dourado solto da roda.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(50f, 50f),
					DustID.GoldCoin, new Vector2(0f, Main.rand.NextFloat(-0.5f, 0f)), 100, default, 1.2f);
				d.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.38f, 0.12f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// A mandala é LUZ: desenho aditivo com halo por baixo.
			Color glow = new Color(255, 215, 120) * 0.4f;
			Main.spriteBatch.Draw(tex, pos, null, glow, -Projectile.rotation * 0.5f,
				tex.Size() * 0.5f, 1.35f, SpriteEffects.None, 0f);
			Main.spriteBatch.Draw(tex, pos, null, glow * 0.8f, Projectile.rotation,
				tex.Size() * 0.5f, 0.8f, SpriteEffects.None, 0f);
			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation,
				tex.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
			return false;
		}
	}
}