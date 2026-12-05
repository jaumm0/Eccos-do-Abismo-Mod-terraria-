using EcosDoAbismo.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable
{
	/// <summary>
	/// Pedra Da Chegada (item): bloco do bioma pós-Colosso. Pode ser colhido
	/// na cicatriz e replantado como material de construção duro.
	/// </summary>
	public class PedraDaChegada : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
			Item.DefaultToPlaceableTile(ModContent.TileType<PedraDaChegadaTile>());
		}

		public override void SetDefaults() {
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(copper: 40);
		}
	}
}