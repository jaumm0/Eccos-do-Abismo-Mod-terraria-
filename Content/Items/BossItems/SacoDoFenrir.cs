using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Items.Weapons.Melee;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Saco do Fenrir — treasure bag (Modo Especialista) do Lobo do Ragnarok.
	/// Garante a presa-forja, almas para as receitas do inverno e um pedaço
	/// do próprio Ragnarok para levar.
	/// </summary>
	public class SacoDoFenrir : ModItem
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
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<PresaDeFenrir>()));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<AlmaDoFenrir>(), 1, 3, 5));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 25, 35));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SedaDoVazio>(), 1, 7, 12));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<PedraAbissal>(), 1, 8, 12));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<MinerioCelestial>(), 1, 10, 16));
		}
	}
}