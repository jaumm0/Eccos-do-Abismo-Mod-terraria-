using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// PilarDeVazio: coluna de luz do Vazio COSMÉTICA (dano 0) — o marcador de
	/// arena do Guardião ("efeito na arena"): brota no ponto de impacto dos
	/// meteoros e nos telegraphs de alvo, pulsa e se dissipa em ~1,2s.
	/// </summary>
	public class PilarDeVazio : ModProjectile
	{
		private const int VidaT = 72;

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 72; // sprite 24x72: pilar apoiado no chão
			Projectile.hostile = false;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = VidaT;
			Projectile.netImportant = true;
			Projectile.hide = true;
		}

		public override void AI() {
			float progress = 1f - Projectile.timeLeft / (float)VidaT;

			// Luz pulsante no ponto do chão — o pilar "vive".
			float pulso = 0.75f + 0.25f * (float)System.Math.Sin(Projectile.timeLeft * 0.35f);
			float fade = 1f - progress;
			Lighting.AddLight(Projectile.Center, 0.55f * pulso * fade, 0.2f * pulso * fade, 0.9f * pulso * fade);

			// Fagulhas subindo ao longo da coluna enquanto existe.
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-8f, 8f),
					Main.rand.NextFloat(-28f, 28f)), DustID.PurpleCrystalShard,
					new Vector2(0f, Main.rand.NextFloat(-2f, -0.8f)), 110, default, Main.rand.NextFloat(0.9f, 1.4f));
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			float progress = 1f - Projectile.timeLeft / (float)VidaT;

			// Nasce "quebrando" (estica e ajeita) e se dissolve do topo para a base.
			float alpha = progress < 0.1f ? progress / 0.1f : 1f - (progress - 0.1f) / 0.9f;
			float scale = 0.85f + 0.15f * (1f - progress);
			// Ondulação de largura: a energia do pilar respira.
			float largura = 1f + 0.08f * (float)System.Math.Sin(Main.GameUpdateCount * 0.2f);

			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			// Âncora na BASE do sprite (pilar apoiado no chão do impacto).
			Vector2 pos = Projectile.Bottom - Main.screenPosition;
			Color cor = Color.White * alpha * 0.9f;

			Main.spriteBatch.Draw(tex, pos, null, cor, 0f,
				new Vector2(tex.Width * 0.5f, tex.Height), new Vector2(scale * largura, scale),
				SpriteEffects.None, 0f);
			return false; // desenho próprio
		}
	}
}