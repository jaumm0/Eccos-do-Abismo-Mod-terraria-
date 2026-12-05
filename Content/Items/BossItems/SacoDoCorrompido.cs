using EcosDoAbismo.Content.Items.Accessories;
using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Saco do Corrompido — treasure bag (Modo Especialista) do mini-chefe do
	/// Núcleo do Abismo. Um terço do irmão maior: material leve, uma seda e a
	/// chance do coração que ele largou.
	/// </summary>
	public class SacoDoCorrompido : ModItem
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
			// Fragmentos do Vazio: menos que o Guardião inteiro (ele está drenado).
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 18, 26));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SedaDoVazio>(), 1, 2, 4));

			// Recompensa: o coração do irmão caído.
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<CoracaoDoVazio>(), 1));
		}
	}
}
