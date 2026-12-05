using EcosDoAbismo.Content.Items.Accessories;
using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Saco do Guardião — treasure bag (Modo Especialista). Loot garantido com
	/// rotação: materiais pesados + acessório + selo de reinvocação.
	/// </summary>
	public class SacoDoGuardiao : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.expert = true;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 2);
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			// Materiais pesados garantidos.
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 30, 45));

			// Recompensas: acessório + selo de reinvocação.
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<CoracaoDoVazio>(), 1));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SeloDoGuardiao>(), 2));
		}
	}
}