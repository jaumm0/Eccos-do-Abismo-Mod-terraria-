using EcosDoAbismo.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable
{
	/// <summary>
	/// Pedra Celestial (item): bloco do santuário flutuante. Colhível no
	/// Jardim e replantável — construção digna da serenidade.
	/// </summary>
	public class PedraCelestial : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
			Item.DefaultToPlaceableTile(ModContent.TileType<PedraCelestialTile>());
		}

		public override void SetDefaults() {
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(silver: 12);
		}
	}
}