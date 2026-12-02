using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>Peitoral azul-gelo de teste, criado para validar o visual da armadura no personagem.</summary>
	[AutoloadEquip(EquipType.Body)]
	public class PeitoralAzul : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.defense = 8;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 75);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.IceBlock, 20)
				.AddIngredient(ItemID.Sapphire, 3)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
