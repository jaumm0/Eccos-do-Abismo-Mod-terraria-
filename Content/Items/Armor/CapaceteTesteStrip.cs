using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>
	/// Capacete Teste Strip — item TEMPORÁRIO de teste de equip (formato OFICIAL 1.4.4).
	/// Segunda versão do teste do elmo: a textura de Head é um STRIP VERTICAL de
	/// 28 frames (40x1120) em vez de um frame único, que é o formato de sheet
	/// usado pelas armaduras do vanilla 1.4.4.
	/// NÃO é conteúdo final: sem bônus, sem localization. Remover após o teste.
	/// </summary>
	[AutoloadEquip(EquipType.Head)]
	public class CapaceteTesteStrip : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;

			Item.defense = 4;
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