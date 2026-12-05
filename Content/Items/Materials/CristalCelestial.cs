using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Cristal Celestial: minério celestial lapidado com Essência da Luz — o
	/// osso da linha de armas pós-Buda.
	/// </summary>
	public class CristalCelestial : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EssenciaDeLuz>(1)
				.AddIngredient<MinerioCelestial>(5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}