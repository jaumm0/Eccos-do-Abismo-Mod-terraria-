using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Ranged
{
	/// <summary>Rifle do Vazio (Ranged): usa balas comuns e as condensa em Vazio.</summary>
	public class RifleDoVazio : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 34;
			Item.DamageType = DamageClass.Ranged;
			Item.width = 60;
			Item.height = 22;

			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.autoReuse = true;
			Item.knockBack = 3f;
			Item.crit = 6;
			Item.noMelee = true;

			Item.value = Item.buyPrice(gold: 5);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item11;

			Item.useAmmo = AmmoID.Bullet;
			Item.shoot = ModContent.ProjectileType<BalaDoVazio>();
			Item.shootSpeed = 11f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(10)
				.AddIngredient<PedraAbissal>(8)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}