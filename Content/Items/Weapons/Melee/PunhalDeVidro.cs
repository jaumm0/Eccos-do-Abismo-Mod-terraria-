using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Punhal de Vidro (Melee, early-game do Jardim Adormecido): cada golpe
	/// solta um estilhaço de vidro vivo que erra o alvo original e fere quem
	/// estiver atrás — a primeira arma "de bioma" do mod.
	/// </summary>
	public class PunhalDeVidro : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 14;
			Item.DamageType = DamageClass.Melee;
			Item.width = 20;
			Item.height = 26;

			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.autoReuse = true;
			Item.knockBack = 3.5f;

			Item.value = Item.buyPrice(silver: 40);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item1;

			// Cada golpe dispara um EstilhacoDeVidro.
			Item.shoot = ModContent.ProjectileType<EstilhacoDeVidro>();
			Item.shootSpeed = 9f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<VidroVivo>(10)
				.AddIngredient(ItemID.Wood, 3)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}