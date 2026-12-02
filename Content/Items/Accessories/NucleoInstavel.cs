using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Accessories
{
	/// <summary>
	/// Núcleo Instável (acessório): canaliza energia bruta do Vazio —
	/// aumenta bastante o dano de todas as classes, mas corrói a defesa.
	/// </summary>
	public class NucleoInstavel : ModItem
	{
		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetDamage(DamageClass.Generic) += 0.15f;
			player.statDefense -= 10;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(10)
				.AddIngredient<Placeable.PedraAbissal>(4)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}