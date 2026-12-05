using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Tridente do Equilíbrio (Melee, bumerangue): lançado, perfura o que
	/// encontra e volta ao dono — o equilíbrio entre ir e voltar.
	/// </summary>
	public class TridenteDoEquilibrio : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 68;
			Item.DamageType = DamageClass.Melee;
			Item.width = 30;
			Item.height = 46;

			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.noUseGraphic = true;
			Item.noMelee = true;
			Item.autoReuse = true;
			Item.knockBack = 5f;
			Item.crit = 4;

			Item.value = Item.buyPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item1;

			Item.shoot = ModContent.ProjectileType<TridenteCelestial>();
			Item.shootSpeed = 13f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaIluminacao>(8)
				.AddIngredient<AlmaDoBudaCelestial>(1)
				.AddIngredient<CristalCelestial>(6)
				.AddIngredient<EssenciaDeLuz>(4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}