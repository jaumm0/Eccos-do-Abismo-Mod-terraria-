using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Magic
{
	/// <summary>
	/// Grimório do Vazio (Magic): dispara orbes instaveis que perfuram
	/// varios inimigos.
	/// </summary>
	public class GrimorioDoVazio : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 42;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 9;
			Item.width = 30;
			Item.height = 34;

			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.autoReuse = true;
			Item.knockBack = 4f;
			Item.noMelee = true;

			Item.value = Item.buyPrice(gold: 5);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item117;

			Item.shoot = ModContent.ProjectileType<OrbeDoGrimorio>();
			Item.shootSpeed = 10f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(14)
				.AddIngredient<PedraAbissal>(5)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}