using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Magic
{
	/// <summary>
	/// Cajado do Colapso (Magic, NOVO): dispara uma runa que voa, para,
	/// telegrafa e colapsa numa explosão AoE. A arma do "modo devagar, dano em área".
	/// </summary>
	public class CajadoDoColapso : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 38;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 14;
			Item.width = 38;
			Item.height = 38;

			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 34;
			Item.useAnimation = 34;
			Item.autoReuse = true;
			Item.knockBack = 4f;
			Item.noMelee = true;

			Item.value = Item.buyPrice(gold: 6);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item117;

			Item.shoot = ModContent.ProjectileType<ColapsoRune>();
			Item.shootSpeed = 7f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(14)
				.AddIngredient<PedraAbissal>(10)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}