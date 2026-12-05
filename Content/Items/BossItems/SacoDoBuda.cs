using EcosDoAbismo.Content.Items.Accessories;
using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Saco do Buda — treasure bag (Modo Especialista) do Buda Celestial.
	/// Garante o amuleto da compaixão, a alma para as receitas finais e um
	/// reencontro com a serenidade.
	/// </summary>
	public class SacoDoBuda : ModItem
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
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<AmuletoDaCompaixao>()));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<AlmaDoBudaCelestial>(), 1, 3, 5));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaIluminacao>(), 1, 25, 35));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<EssenciaDeLuz>(), 1, 4, 7));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<LotoEterno>(), 1, 2, 3));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<CristalCelestial>(), 1, 4, 6));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<EstilhacoSolar>(), 1, 5, 8));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<ChamaDaIluminacao>(), 1, 2, 3));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SeloDoLoto>(), 1, 2, 3));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<OferendaCelestial>(), 2));
		}
	}
}