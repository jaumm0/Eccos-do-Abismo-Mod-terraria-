using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Pedra Rúnica de Gelo Luminescente (item): pedra rúnica antiga atravessada
	/// por gelo luminescente — colocável e minerável de volta. Bloco raro do
	/// bioma nórdico, emite luz própria.
	/// </summary>
	public class PedraRunicaGeloLuminescente : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<PedraRunicaGeloLuminescenteTile>());
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 80);
		}
	}
}