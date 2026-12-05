using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable
{
	/// <summary>
	/// Fenda de Ressonância (item): coloca o portal 2x2 em qualquer lugar com
	/// chão sólido. A Fenda colocada funciona igual à do Santuário — clique
	/// direito atravessa para o Interlúnio (e de volta, pela Fenda da dimensão).
	/// Textura do item é a do próprio portal (placeholder — ver Roadmap arte).
	/// </summary>
	public class FendaDeRessonancia : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.maxStack = 10;
			Item.consumable = true;

			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 15;
			Item.useAnimation = 15;
			Item.useTurn = true;
			Item.autoReuse = true;

			Item.createTile = ModContent.TileType<FendaDeRessonanciaTile>();
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 50);
		}

		public override void AddRecipes() {
			// Pedra estabilizada com Fragmentos do Vazio — a contraption dos
			// Arquitetos, reproduzível por quem já ouviu o eco uma vez.
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(10)
				.AddIngredient<PedraAbissal>(5)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}