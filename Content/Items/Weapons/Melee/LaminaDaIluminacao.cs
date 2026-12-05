using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Lâmina da Iluminação (Melee): a espada que o Buda brandia antes de
	/// abandonar a espada. A cada golpe, dispara uma crescente solar que perfura.
	/// </summary>
	public class LaminaDaIluminacao : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 76;
			Item.DamageType = DamageClass.Melee;
			Item.width = 40;
			Item.height = 48;

			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.autoReuse = true;
			Item.knockBack = 6.5f;
			Item.crit = 6;

			Item.value = Item.buyPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item1;

			Item.shoot = ModContent.ProjectileType<LaminaSolar>();
			Item.shootSpeed = 11f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaIluminacao>(8)
				.AddIngredient<AlmaDoBudaCelestial>(1)
				.AddIngredient<EstilhacoSolar>(6)
				.AddIngredient<EssenciaDeLuz>(4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}