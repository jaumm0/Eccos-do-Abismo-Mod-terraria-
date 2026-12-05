using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Pilar Nórdico de Pedra Gélida (item): objeto decorativo 2x3 — capitel
	/// gelado no topo, fuste com runas talhadas e base de pedra. Coloca no
	/// chão como os móveis do jogo e quebra de volta inteiro.
	/// </summary>
	public class PilarNordicoPedraGelida : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<PilarNordicoPedraGelidaTile>());
			Item.width = 16;
			Item.height = 32;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 100);
		}
	}
}