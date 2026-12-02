using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>
	/// Eco Peitoral — peça de corpo da Armadura do Eco. Nela, o set completo
	/// é detectado: com as três peças, os golpes ecoam (EcoPlayer).
	/// </summary>
	[AutoloadEquip(EquipType.Body)]
	public class EcoPeitoral : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 22;

			Item.defense = 22;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.12f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return head.type == ModContent.ItemType<EcoCapuz>()
				&& body.type == ModContent.ItemType<EcoPeitoral>()
				&& legs.type == ModContent.ItemType<EcoPernas>();
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = Language.GetTextValue("Mods.EcosDoAbismo.Armor.EcoSet.SetBonus");
			player.GetModPlayer<EcoPlayer>().EchoSetBonus = true;
			player.lifeRegen += 2;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaOrigem>(16)
				.AddIngredient<PoDaChegada>(15)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}