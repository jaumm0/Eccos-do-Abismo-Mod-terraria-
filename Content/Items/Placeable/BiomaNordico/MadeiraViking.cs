using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Madeira Viking (item): pranchas escuras de madeira nórdica, assentadas
	/// em vigas horizontais — colocável e minerável de volta. Madeira de
	/// construção do bioma (barcos, salões e casas dos vikings).
	/// </summary>
	public class MadeiraViking : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<MadeiraVikingTile>());
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.White;
			Item.value = Item.sellPrice(copper: 30);
		}
	}
}