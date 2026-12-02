using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Accessories
{
	/// <summary>
	/// Olho Abissal (acessório): concede visao através das paredes — revela
	/// inimigos, minérios e mantém a visao noturna.
	/// </summary>
	public class OlhoAbissal : ModItem
	{
		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			// Duracao curta: re-aplicado a cada frame enquanto equipado.
			player.AddBuff(BuffID.Dangersense, 2);
			player.AddBuff(BuffID.Spelunker, 2);
			player.AddBuff(BuffID.NightOwl, 2);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(6)
				.AddIngredient<Placeable.PedraAbissal>(3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}