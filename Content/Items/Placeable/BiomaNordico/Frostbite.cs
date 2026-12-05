using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Bloco de Frostbite (item): colocado no chão, minerado
	/// de volta pelo próprio bloco.
	/// </summary>
	public class Frostbite : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<FrostbiteTile>());
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 4);
		}
	}
}