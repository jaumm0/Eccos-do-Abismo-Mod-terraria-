using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Saco do Colosso — treasure bag (Modo Especialista). O Gigante guarda os
	/// primeiros Fragmentos da Origem: a porta de entrada do endgame do mod.
	/// </summary>
	public class SacoDoColosso : ModItem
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
			Item.value = Item.sellPrice(gold: 4);
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 35, 50));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SedaDoVazio>(), 1, 18, 24));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaOrigem>(), 1, 3, 5));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<NucleoFundido>(), 2));
		}
	}
}