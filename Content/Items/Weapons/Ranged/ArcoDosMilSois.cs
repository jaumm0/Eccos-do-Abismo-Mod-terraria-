using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Ranged
{
	/// <summary>
	/// Arco dos Mil Sóis (Ranged): dispara Flechas Solares com rastro dourado
	/// que incendeiam o que cravam. Um arco que carrega mil amanheceres.
	/// </summary>
	public class ArcoDosMilSois : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 46;
			Item.DamageType = DamageClass.Ranged;
			Item.width = 30;
			Item.height = 42;

			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useAmmo = AmmoID.Arrow;
			Item.shoot = ModContent.ProjectileType<FlechaSolar>();
			Item.shootSpeed = 11.5f;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.crit = 8;

			Item.value = Item.buyPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item5;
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