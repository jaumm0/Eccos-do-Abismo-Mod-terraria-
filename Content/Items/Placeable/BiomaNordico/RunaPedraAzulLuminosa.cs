using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Runa de Pedra Azul Luminosa (item): pedra azul-viva cravejada de runas,
	/// com a runa central incandescente — colocável e minerável de volta.
	/// Versão mais rara e mágica das pedras rúnicas do bioma nórdico.
	/// </summary>
	public class RunaPedraAzulLuminosa : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<RunaPedraAzulLuminosaTile>());
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 80);
		}
	}
}