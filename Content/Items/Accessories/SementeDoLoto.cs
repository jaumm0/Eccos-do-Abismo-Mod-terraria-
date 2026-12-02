using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Accessories
{
	/// <summary>
	/// Semente do Lótus: semente sagrada que germina dentro do peito — sopro
	/// de vida constante, regeneração e vitalidade.
	/// </summary>
	public class SementeDoLoto : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 6);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.lifeRegen += 4;
			player.statLifeMax2 += 10;
		}
	}
}