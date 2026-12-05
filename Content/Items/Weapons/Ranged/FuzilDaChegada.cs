using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Ranged
{
	/// <summary>
	/// Fuzil Da Chegada: arma ranged do bioma pós-Colosso. Cada tiro disparado
	/// vira um leque triplo de fagulhas de pó — cadência pausada, punição
	/// generosa.
	/// </summary>
	public class FuzilDaChegada : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 14;

			Item.DamageType = DamageClass.Ranged;
			Item.damage = 34;
			Item.crit = 6;
			Item.knockBack = 2.5f;

			Item.useTime = 15;
			Item.useAnimation = 15;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.autoReuse = true;
			Item.noMelee = true;

			Item.shoot = ModContent.ProjectileType<PoFagulha>();
			Item.shootSpeed = 11f;
			Item.useAmmo = AmmoID.Bullet;

			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
			Item.UseSound = SoundID.Item11;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
			Vector2 position, Vector2 velocity, int type, int damage, float knockback) {

			Vector2 aim = velocity;
			aim.Normalize();

			// Leque triplo compacto: o pó não alcança longe, mas cobre.
			for (int i = -1; i <= 1; i++) {
				Vector2 shot = aim.RotatedBy(i * 0.07f) * Item.shootSpeed;
				Projectile.NewProjectile(source, position, shot,
					ModContent.ProjectileType<PoFagulha>(), damage, knockback, player.whoAmI);
			}

			return false; // a bala consumida só serve de catalisador
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<PoDaChegada>(12)
				.AddIngredient<SedaDoVazio>(5)
				.AddIngredient(ItemID.MusketBall, 50)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}