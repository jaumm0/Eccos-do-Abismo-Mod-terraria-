using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Minério Mangnita Azul: cristal azul bruto. Material E colocável —
	/// no chão aparece o próprio cristal, com o formato do item (2x2,
	/// não sólido); minerado, devolve o item.
	/// </summary>
	public class MangnitaAzul : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<MangnitaAzulTile>());
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 6);
		}
	}
}