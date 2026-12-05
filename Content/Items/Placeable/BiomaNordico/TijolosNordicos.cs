using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Tijolos Nórdicos (item): tijolos de pedra azul-nórdica assentados com
	/// rejunte escuro — colocável e minerável de volta. Bloco de construção
	/// do bioma, no padrão clássico de tijolos do Terraria (2 fiadas por tile).
	/// </summary>
	public class TijolosNordicos : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<TijolosNordicosTile>());
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.White;
			Item.value = Item.sellPrice(copper: 50);
		}
	}
}