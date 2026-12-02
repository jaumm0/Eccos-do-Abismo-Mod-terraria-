using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Accessories
{
	/// <summary>
	/// Coração do Vazio (acessório): o batimento do Vazio acelera os passos e
	/// regenera levemente a vida do portador.
	/// </summary>
	public class CoracaoDoVazio : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.moveSpeed += 0.1f;
			player.lifeRegen += 2;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(8)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}