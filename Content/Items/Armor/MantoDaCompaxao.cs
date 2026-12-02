using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>
	/// Manto da Compaixão — peça de corpo do Set da Iluminação. Nela, o set
	/// completo é detectado: com as três peças, a luz do Buda envolve o
	/// jogador (IluminacaoPlayer).
	/// </summary>
	[AutoloadEquip(EquipType.Body)]
	public class MantoDaCompaxao : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 24;

			Item.defense = 24;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.15f;
			player.statLifeMax2 += 20;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return head.type == ModContent.ItemType<CoroaCelestial>()
				&& body.type == ModContent.ItemType<MantoDaCompaxao>()
				&& legs.type == ModContent.ItemType<GrevasCelestiais>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = Language.GetTextValue("Mods.EcosDoAbismo.Armor.IluminacaoSet.SetBonus");
			player.GetModPlayer<IluminacaoPlayer>().IluminacaoSetBonus = true;
			player.lifeRegen += 4;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaIluminacao>(14)
				.AddIngredient<LotoEterno>(4)
				.AddIngredient<EssenciaDeLuz>(5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}