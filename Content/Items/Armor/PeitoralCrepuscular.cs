using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor
{
	/// <summary>Peitoral de obsidiana astral, uma segunda armadura de teste visual.</summary>
	[AutoloadEquip(EquipType.Body)]
	public class PeitoralCrepuscular : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.defense = 10;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.04f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.MeteoriteBar, 12)
				.AddIngredient(ItemID.Amethyst, 5)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
