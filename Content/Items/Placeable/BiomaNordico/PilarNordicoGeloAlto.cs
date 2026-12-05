using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Pilar Nórdico de Gelo Alto (item): pilar fino decorativo 1x4 com fuste
	/// de gelo luminescente — versão alta do Pilar Nórdico de Gelo. 1 tile de
	/// largura, 1 bloco de apoio, quebra de volta inteiro.
	/// Arte original veio em 20x50 (fora do grid 16px); encaixada em 16x64.
	/// </summary>
	public class PilarNordicoGeloAlto : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<PilarNordicoGeloAltoTile>());
			Item.width = 16;
			Item.height = 32;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 100);
		}
	}
}