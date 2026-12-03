using EcosDoAbismo.Content.Items.FenrirRewards;
using EcosDoAbismo.Content.Items.Fimbulwinter;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	public class CorrenteDeGleipnir : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
		public override void SetDefaults() {
			Item.width = Item.height = 28;
			Item.accessory = true;
			Item.defense = 3;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 5);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.buffImmune[BuffID.Chilled] = true;
			if (player.statLife * 5 <= player.statLifeMax2 * 2)
				player.endurance += .08f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AlmaDaFeraPrimordial>(5).AddIngredient<PresasDeFenrir>(3)
				.AddTile(TileID.Anvils)
				.AddCondition(new Condition(FimbulwinterSystem.TextPrefix + "FenrirRewardCondition", () => FimbulwinterSystem.Completed))
				.Register();
		}
	}
}
