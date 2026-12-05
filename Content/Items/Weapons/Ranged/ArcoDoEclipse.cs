using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Ranged
{
	/// <summary>
	/// Arco do Eclipse (Ranged, NOVO): flechas que se rasgam em estilhaços
	/// ao cravar — a identidade é a fragmentação em leque.
	/// </summary>
	public class ArcoDoEclipse : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 30;
			Item.DamageType = DamageClass.Ranged;
			Item.width = 24;
			Item.height = 40;

			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useAmmo = AmmoID.Arrow;
			Item.shoot = ModContent.ProjectileType<FlechaEclipse>();
			Item.shootSpeed = 10f;
			Item.noMelee = true;
			Item.knockBack = 2.5f;
			Item.crit = 8;

			Item.value = Item.buyPrice(gold: 4);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item5;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(12)
				.AddIngredient<PedraAbissal>(6)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}