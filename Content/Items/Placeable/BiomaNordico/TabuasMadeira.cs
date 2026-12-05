using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Tábuas de Madeira (item): tábuas claras de madeira nórdica, assentadas
	/// em fiadas horizontais — colocável e minerável de volta. A versão clara
	/// da Madeira Viking, para pisos e paredes internas.
	/// </summary>
	public class TabuasMadeira : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<TabuasMadeiraTile>());
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.White;
			Item.value = Item.sellPrice(copper: 30);
		}
	}
}