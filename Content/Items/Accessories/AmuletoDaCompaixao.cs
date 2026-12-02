using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Accessories
{
	/// <summary>
	/// Amuleto da Compaixão: relíquia dourada do Buda Celestial. A compaixão
	/// dele não era fraqueza — é escudo e sopro de vida ao mesmo tempo.
	/// </summary>
	public class AmuletoDaCompaixao : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 5);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.lifeRegen += 2;
			player.endurance += 0.08f; // 8% de redução de dano
			player.GetDamage(DamageClass.Generic) += 0.05f;
		}
	}
}