using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Runa Ancestral em Pedra (item): pedra roxa antiga talhada com runas
	/// ancestrais — colocável e minerável de volta. Cada bloco colocado mostra
	/// uma das 6 runas diferentes da sprite sheet original.
	/// </summary>
	public class RunaAncestralPedra : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<RunaAncestralPedraTile>());
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 60);
		}
	}
}