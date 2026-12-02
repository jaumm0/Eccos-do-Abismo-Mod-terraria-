using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>
	/// Eco Capuz — peça de cabeça da Armadura do Eco (gear final do mod).
	/// Feita com Fragmentos Da Origem, lembra a voz do viajante — a tudo.
	/// </summary>
	[AutoloadEquip(EquipType.Head)]
	public class EcoCapuz : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;

			Item.defense = 12;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void UpdateEquip(Player player) {
			player.statManaMax2 += 60;
			player.GetCritChance(DamageClass.Generic) += 5f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaOrigem>(8)
				.AddIngredient<PoDaChegada>(10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}