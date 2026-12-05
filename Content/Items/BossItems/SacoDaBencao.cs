using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Saco da Benção — treasure bag (Modo Especialista) do mini-chefe de
	/// A Chegada. Traz o material do próprio lugar onde ela caiu (o Pó da
	/// Chegada) e os estilhaços da luz que não apagou.
	/// </summary>
	public class SacoDaBencao : ModItem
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
			Item.value = Item.sellPrice(gold: 1);
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<PoDaChegada>(), 1, 15, 24));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<EstilhacoSolar>(), 1, 2, 4));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaIluminacao>(), 1, 3, 6));
		}
	}
}
