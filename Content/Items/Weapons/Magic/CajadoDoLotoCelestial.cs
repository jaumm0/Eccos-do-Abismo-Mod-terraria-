using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Magic
{
	/// <summary>
	/// Cajado do Lótus Celestial (Magic): dispara Orbes de Lótus teleguiados
	/// que curvam em direção ao inimigo mais próximo e desabrocham em pétalas.
	/// </summary>
	public class CajadoDoLotoCelestial : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 62;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 11;
			Item.width = 32;
			Item.height = 46;

			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.autoReuse = true;
			Item.knockBack = 3.5f;
			Item.noMelee = true;

			Item.value = Item.buyPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item117;

			Item.shoot = ModContent.ProjectileType<OrbeLoto>();
			Item.shootSpeed = 9f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaIluminacao>(8)
				.AddIngredient<AlmaDoBudaCelestial>(1)
				.AddIngredient<LotoEterno>(6)
				.AddIngredient<EssenciaDeLuz>(4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}