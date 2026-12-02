using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Accessories
{
	/// <summary>
	/// Coração Da Origem: acessório final do mod. Um pedaço do próprio Vazio
	/// primitivo — bate no ritmo de quem carrega.
	/// </summary>
	public class CoracaoDaOrigem : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;

			Item.accessory = true;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetDamage(DamageClass.Generic) += 0.12f;
			player.statLifeMax2 += 40;
			player.lifeRegen += 2;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaOrigem>(15)
				.AddIngredient<PoDaChegada>(25)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}