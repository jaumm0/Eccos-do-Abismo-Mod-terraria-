using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>
	/// Grevas Celestiais — peça de pernas do Set da Iluminação. Passos que não
	/// tocam o chão: leveza daquele que caminhou sobre a água.
	/// </summary>
	[AutoloadEquip(EquipType.Legs)]
	public class GrevasCelestiais : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 20;

			Item.defense = 15;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void UpdateEquip(Player player) {
			player.moveSpeed += 0.12f;
			player.GetCritChance(DamageClass.Generic) += 8f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaIluminacao>(10)
				.AddIngredient<CristalCelestial>(5)
				.AddIngredient<EssenciaDeLuz>(3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}