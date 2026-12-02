using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>
	/// Eco Pernas — peça de pernas da Armadura do Eco.
	/// </summary>
	[AutoloadEquip(EquipType.Legs)]
	public class EcoPernas : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 18;

			Item.defense = 16;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void UpdateEquip(Player player) {
			player.moveSpeed += 0.08f;
			player.GetDamage(DamageClass.Generic) += 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaOrigem>(12)
				.AddIngredient<PoDaChegada>(12)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}