using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Madeira Yggdrasil (item): seção do tronco da Árvore-Mãe, de anéis
	/// dourados e cantos entalhados — colocável e minerável de volta.
	/// </summary>
	public class MadeiraYggdrasil : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<MadeiraYggdrasilTile>());
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.White;
			Item.value = Item.sellPrice(copper: 50);
		}
	}
}