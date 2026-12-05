using EcosDoAbismo.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Magic
{
	/// <summary>
	/// Lampião da Saúde: o irmão da Lanterna do Tormento. Erguido, solta um anel de luz verde-dourada que cresce em
	/// volta de você; todo aliado dentro do anel (você incluído) ganha a Bênção do Lampião: +5 de vida por segundo
	/// durante 10 segundos. Arte no pixelfx (itens/lampiao, cura/aura).
	/// </summary>
	public class LampiaoDaSaude : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 44;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = Item.useAnimation = 40;
			Item.noMelee = true;
			Item.shoot = ModContent.ProjectileType<AuraDaSaude>();
			Item.shootSpeed = 0f;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(gold: 2);
			Item.UseSound = SoundID.Item4 with { Pitch = -0.2f, Volume = 0.7f };
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, player.Center + new Vector2(player.direction * 6, -30), Vector2.Zero, type, 0, 0f, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.HeartLantern)
				.AddIngredient(ItemID.LifeCrystal)
				.AddIngredient(ItemID.Daybloom, 5)
				.AddIngredient(ItemID.FallenStar, 5)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
