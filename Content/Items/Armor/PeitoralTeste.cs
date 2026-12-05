using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>
	/// Peitoral Teste — item TEMPORÁRIO de teste de equip (peça de corpo).
	/// Testa como o composite 360x224 (9x4 = 36 frames de 40x56) se comporta
	/// como textura de Body equipada, no formato oficial 1.4.4.
	/// NÃO é conteúdo final: sem bônus, sem localization extra. Remover após o teste.
	/// </summary>
	[AutoloadEquip(EquipType.Body)]
	public class PeitoralTeste : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;

			Item.defense = 5;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 50);
		}

		// Item de TESTE: nenhum bônus especial ao equipar.
		public override void UpdateEquip(Player player) {
		}

		public override void AddRecipes() {
			// Receita barata de teste: 5 pedras na bancada.
			CreateRecipe()
				.AddIngredient(ItemID.StoneBlock, 5)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}