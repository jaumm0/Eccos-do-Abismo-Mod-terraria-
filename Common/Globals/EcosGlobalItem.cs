using EcosDoAbismo.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Globals
{
	/// <summary>
	/// Linguagem visual de raridade (MOD_ROADMAP §4.3) + identidade por facção
	/// (revisão visual v1.0). Itens com facção registrada em <see cref="Faction"/>
	/// brilham com a COR DA PRÓPRIA FACÇÃO (glow pulsante, aura que vaza além do
	/// sprite) e exalam partículas temáticas enquanto são segurados. Itens sem
	/// facção caem no fallback por raridade. Commons/uncommons ficam limpos.
	/// </summary>
	public class EcosGlobalItem : GlobalItem
	{
		public override void PostDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) {
			if (!TryGlow(item, out Color glow))
				return;

			Texture2D texture = TextureAssets.Item[item.type].Value;
			Vector2 center = item.position + item.Size * 0.5f - Main.screenPosition;
			float pulse = 0.7f + 0.3f * (float)System.Math.Sin(Main.GameUpdateCount * 0.07f + whoAmI);

			spriteBatch.Draw(
				texture,
				center,
				null,
				glow * pulse,
				rotation,
				texture.Size() * 0.5f,
				item.scale * 1.18f, // ligeira expansão: aura "vaza" além do sprite
				SpriteEffects.None,
				0f);
		}

		// Glow no inventário: apenas para raridades altas (endgame), para não poluir a bag.
		public override void PostDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale) {
			if (item.rare < ItemRarityID.Red)
				return;

			Color glow = TryGlow(item, out Color identity)
				? identity
				: Palette.VoidCore;
			glow *= 0.25f + 0.15f * (float)System.Math.Sin(Main.GameUpdateCount * 0.08f);

			Texture2D texture = TextureAssets.Item[item.type].Value;
			spriteBatch.Draw(texture, position, frame, glow, 0f, origin, scale * 1.12f, SpriteEffects.None, 0f);
		}

		// Partículas temáticas enquanto o item está na mão: 1 dust a cada ~14 ticks,
		// perto da mão do jogador, flutuando por cima — presença sem poluir a tela.
		public override void HoldItem(Item item, Player player) {
			if (player.itemAnimation > 0 || player.itemTime > 0)
				return;
			if (!Faction.TryGetItem(item.ModItem?.Name, out _, out int dustType))
				return;

			// Offset por jogador: evita que todos os held-sparkles pulsem em sincronia.
			if ((Main.GameUpdateCount + player.whoAmI * 7) % SparkleInterval != 0)
				return;

			Vector2 hand = player.Center + new Vector2(0f, -14f) + Main.rand.NextVector2Circular(10f, 10f);
			Dust d = Dust.NewDustPerfect(hand, dustType, new Vector2(0f, Main.rand.NextFloat(-1.5f, -0.6f)), 140, default, Main.rand.NextFloat(0.8f, 1.3f));
			d.noGravity = true;
		}

		private const int SparkleInterval = 14;

		// ---------- helpers ----------

		/// <summary>Glow efetivo de um item: cor da facção se registrada; senão por raridade.</summary>
		private static bool TryGlow(Item item, out Color glow) {
			if (item.ModItem != null && Faction.TryGetItem(item.ModItem.Name, out glow, out _))
				return true;
			glow = Palette.RarityGlowColor(item.rare);
			return glow != Color.Transparent;
		}
	}
}