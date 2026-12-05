using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Foice Da Chegada: arma melee do bioma pós-Colosso. Golpes largos que
	/// liberam uma Onda de Pó perfurante — recompensa lutar colado.
	/// </summary>
	public class FoiceDaChegada : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 46;
			Item.height = 40;

			Item.DamageType = DamageClass.Melee;
			Item.damage = 58;
			Item.crit = 4;
			Item.knockBack = 4f;

			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.autoReuse = true;

			Item.shoot = ModContent.ProjectileType<OndaDePo>();
			Item.shootSpeed = 8.5f;
			Item.noUseGraphic = false;

			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
			Item.UseSound = SoundID.Item1;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<PoDaChegada>(10)
				.AddIngredient<SedaDoVazio>(6)
				.AddIngredient(ItemID.SoulofNight, 8)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}