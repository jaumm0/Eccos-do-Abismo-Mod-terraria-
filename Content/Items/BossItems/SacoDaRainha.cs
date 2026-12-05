using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Saco da Rainha — treasure bag (Modo Especialista). Garante seda em peso
	/// e um chamado extra para reencontrá-la.
	/// </summary>
	public class SacoDaRainha : ModItem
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
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 28, 42));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SedaDoVazio>(), 1, 15, 25));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<ChamadoDaRainha>(), 2));
		}
	}
}