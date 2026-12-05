using EcosDoAbismo.Content.Items.Placeable;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Essência da Luz: destilado dourado dos Fragmentos da Iluminação. O primeiro
	/// degrau da linha celestial — refinada na bigorna, brilha sozinha.
	/// </summary>
	public class EssenciaDeLuz : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaIluminacao>(2)
				.AddIngredient<PedraCelestial>(5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}