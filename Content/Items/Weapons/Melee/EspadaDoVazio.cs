using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Espada do Vazio (Melee): a cada golpe, dispara uma onda de lâmina de
	/// energia do Vazio que perfura inimigos.
	/// </summary>
	public class EspadaDoVazio : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 52;
			Item.DamageType = DamageClass.Melee;
			Item.width = 44;
			Item.height = 46;

			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.autoReuse = true;
			Item.knockBack = 6f;

			Item.value = Item.buyPrice(gold: 4);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item1;

			Item.shoot = ModContent.ProjectileType<LaminaDoVazio>();
			Item.shootSpeed = 9.5f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(12)
				.AddIngredient<PedraAbissal>(8)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}