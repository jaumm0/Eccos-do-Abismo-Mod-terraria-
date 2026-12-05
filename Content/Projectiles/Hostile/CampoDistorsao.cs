using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Campo de Distorção: bolsa de espaço-tempo dobrado que o Zhyros finca na
	/// arena. AVISO (45t): anéis de psi anunciam a área — inofensivo. ATIVO:
	/// fere por contato quem ficar dentro enquanto a realidade "estala".
	/// </summary>
	public class CampoDistorsao : ModProjectile
	{
		private const int TelegraphTicks = 45;
		private const int ActiveTicks = 375; // ~6,2s ativo
		private const int LifeTicks = TelegraphTicks + ActiveTicks;

		public override void SetDefaults() {
			Projectile.width = 260;
			Projectile.height = 170;
			Projectile.hostile = false; // o aviso NÃO fere
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = LifeTicks;
			Projectile.penetrate = -1;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// Ativação: quando o aviso acaba, o campo fica SÓLIDO (e letal).
			Projectile.hostile = Projectile.timeLeft <= LifeTicks - TelegraphTicks;

			// No tick de ativação: flash de leitura — "a área acabou de acordar".
			if (Projectile.timeLeft == LifeTicks - TelegraphTicks) {
				Fx.Ring(Projectile.Center, 130f, 18, DustID.Shadowflame, 2.2f);
				Fx.Shake(3f);
				SoundEngine.PlaySound(SoundID.Item8, Projectile.Center);
			}

			if (Main.netMode != NetmodeID.Server) {
				// A distorção "estala": raios de psi cruzando o campo.
				if (Main.rand.NextBool(4)) {
					Vector2 inside = Projectile.Center + Main.rand.NextVector2Circular(110f, 70f);
					Dust d = Dust.NewDustPerfect(inside, DustID.PurpleCrystalShard,
						Main.rand.NextVector2Circular(1.5f, 1.5f), 100, default, 1.2f);
					d.noGravity = true;
				}
				Lighting.AddLight(Projectile.Center, 0.35f, 0.15f, 0.6f);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			bool avisando = Projectile.timeLeft > LifeTicks - TelegraphTicks;

			if (avisando) {
				// Aviso: fantasma do campo pulsando (transparente, crescendo).
				float carga = 1f - (Projectile.timeLeft - (LifeTicks - TelegraphTicks)) / (float)TelegraphTicks;
				float alpha = 0.2f + 0.25f * carga;
				float scale = 0.85f + 0.15f * carga;
				Color cor = new Color(190, 120, 255) * alpha;
				Main.spriteBatch.Draw(tex, pos, null, cor, 0f, tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);

				// Anéis de carga no chão do campo.
				if (Main.rand.NextBool(6))
					Fx.Ring(Projectile.Center + new Vector2(0f, Projectile.height * 0.4f), 60f + 40f * carga, 10, DustID.Shadowflame, 0.8f);
				return false;
			}

			// Ativo: sólido, com "respiração" de energia instável.
			float pulse = 1f + 0.06f * (float)System.Math.Sin(Projectile.timeLeft * 0.25f);
			float rot = Main.GameUpdateCount * 0.008f;
			Color ativo = lightColor * (0.85f + 0.15f * (float)System.Math.Sin(Projectile.timeLeft * 0.2f));
			Main.spriteBatch.Draw(tex, pos, null, ativo, rot, tex.Size() * 0.5f, pulse, SpriteEffects.None, 0f);
			return false;
		}
	}
}