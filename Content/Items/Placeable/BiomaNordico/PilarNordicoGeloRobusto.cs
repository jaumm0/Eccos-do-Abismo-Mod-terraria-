using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Pilar Nórdico de Gelo Robusto (item): pilar decorativo 2x4 com fuste
	/// de gelo luminescente. 1 bloco de apoio basta; quebra de volta inteiro.
	/// Arte original veio em 22x50; encaixada em 32x64 (grade 16px).
	/// </summary>
	public class PilarNordicoGeloRobusto : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<PilarNordicoGeloRobustoTile>());
			Item.width = 16;
			Item.height = 32;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 120);
		}
	}
}