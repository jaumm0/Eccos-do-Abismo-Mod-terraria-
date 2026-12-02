using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>
	/// Coroa Celestial — peça de cabeça do Set da Iluminação (gear pós-Buda).
	/// A coroa que o Buda deixou para trás ao despertar.
	/// </summary>
	[AutoloadEquip(EquipType.Head)]
	public class CoroaCelestial : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;

			Item.defense = 14;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void UpdateEquip(Player player) {
			player.statManaMax2 += 80;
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