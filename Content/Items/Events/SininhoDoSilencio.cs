using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Events
{
	/// <summary>
	/// Sininho do Silêncio: convoca uma Noite do Vazio antes do Hardmode — a
	/// única forma antecipada de desafiar a invasão. Cada sino serve uma vez
	/// (consumível); toca apenas à noite.
	/// </summary>
	public class SininhoDoSilencio : ModItem
	{
		public override void SetDefaults() {
			Item.width = 14;
			Item.height = 20;
			Item.maxStack = 20;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.noUseGraphic = true;
			Item.value = Item.buyPrice(gold: 1);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item176;
		}

		public override bool CanUseItem(Player player) {
			if (Main.dayTime || VoidNightSystem.voidNightActive)
				return false;

			// Uma vez por noite não vale a checagem extra: consumível já limita.
			return true;
		}

		public override bool? UseItem(Player player) {
			return VoidNightSystem.TryStart();
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<VidroVivo>(8)
				.AddIngredient<FragmentoDoVazio>(5)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}