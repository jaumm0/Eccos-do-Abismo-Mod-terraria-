using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Pilar Nórdico de Gelo (item): pilar fino decorativo 1x3 com fuste de
	/// gelo luminescente — cabe em espaços de 1 tile de largura e precisa de
	/// só 1 bloco de apoio. Coloca no chão e quebra de volta inteiro.
	/// </summary>
	public class PilarNordicoGelo : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<PilarNordicoGeloTile>());
			Item.width = 16;
			Item.height = 32;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 80);
		}
	}
}