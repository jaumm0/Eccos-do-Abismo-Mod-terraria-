using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Machado Abissal (Melee, REFEITO): talha como machado; botão alternativo
	/// LANÇA o machado como bumerangue (MachadoVoador) que volta ao dono.
	/// </summary>
	public class MachadoAbissal : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 46;
			Item.DamageType = DamageClass.Melee;
			Item.width = 44;
			Item.height = 40;

			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.autoReuse = true;
			Item.knockBack = 7f;
			Item.axe = 60;

			Item.value = Item.buyPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item1;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			// Enquanto o machado arremessado não voltou, não pode arremessar de novo.
			if (player.altFunctionUse == 2) {
				return player.ownedProjectileCounts[ModContent.ProjectileType<MachadoVoador>()] == 0;
			}
			return true;
		}

		public override bool? UseItem(Player player) {
			if (player.altFunctionUse == 2 && Main.myPlayer == player.whoAmI) {
				Vector2 aim = player.DirectionTo(Main.MouseWorld) * 11f;
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, aim,
					ModContent.ProjectileType<MachadoVoador>(), (int)(Item.damage * 1.3f), 5f, player.whoAmI);
			}
			return null;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(10)
				.AddIngredient<PedraAbissal>(12)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}