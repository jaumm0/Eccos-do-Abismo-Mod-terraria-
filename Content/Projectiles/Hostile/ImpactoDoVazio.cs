using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// ImpactoDoVazio: nova sombria COSMÉTICA (dano 0, hostilidade nenhuma) que
	/// anexa o sprite da explosão radial do Vazio a impactos de chefe — o
	/// "burst" dos ataques da Fase 2 que a poeira sozinha não dá conta de ler.
	/// Nasce parado, expande e desaparece (~0,4s).
	/// </summary>
	public class ImpactoDoVazio : ModProjectile
	{
		// Duração da expansão, em ticks.
		private const int VidaT = 22;

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.hostile = false;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.light = 0.4f;
			Projectile.timeLeft = VidaT;
			Projectile.netImportant = true;
			Projectile.hide = true;
		}

		public override void AI() {
			// Luz acompanha a explosão: forte no clímax, apaga junto.
			float progress = 1f - Projectile.timeLeft / (float)VidaT;
			Lighting.AddLight(Projectile.Center, 0.7f * (1f - progress), 0.25f * (1f - progress), 1.0f * (1f - progress));
		}

		public override bool PreDraw(ref Color lightColor) {
			float progress = 1f - Projectile.timeLeft / (float)VidaT;

			// Exagero: abre rápido (ease-out) e some no fim — leitura de "estourou".
			float scale = 0.5f + 1.9f * (1f - (1f - progress) * (1f - progress));
			// Alpha: sobe rápido e cai — nunca dura mais que o flash.
			float alpha = progress < 0.15f ? progress / 0.15f : 1f - (progress - 0.15f) / 0.85f;

			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			Color cor = Color.White * alpha;

			Main.spriteBatch.Draw(tex, pos, null, cor, Projectile.rotation,
				tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
			return false; // desenho próprio
		}
	}
}