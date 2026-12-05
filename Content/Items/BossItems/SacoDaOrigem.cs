using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Saco Da Origem — treasure bag (Modo Especialista) do chefe final.
	/// Garante o material endgame em peso e um selo para reencontrá-la.
	/// </summary>
	public class SacoDaOrigem : ModItem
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
			Item.value = Item.sellPrice(gold: 10);
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaOrigem>(), 1, 25, 35));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<PoDaChegada>(), 1, 40, 60));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SeloDaOrigem>(), 2));
		}
	}
}