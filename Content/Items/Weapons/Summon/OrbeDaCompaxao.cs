using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Summon
{
	/// <summary>
	/// Orbe da Compaixão (Summon): invoca o Guardião da Compaixão — um lótus
	/// guardião que dispara orbes de luz contra quem ameaça o dono.
	/// </summary>
	public class OrbeDaCompaxao : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}

		public override void SetDefaults() {
			Item.damage = 52;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 20;
			Item.width = 34;
			Item.height = 34;

			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.knockBack = 3f;
			Item.noMelee = true;
			Item.noUseGraphic = true;

			Item.value = Item.buyPrice(gold: 14);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item44;

			Item.buffType = ModContent.BuffType<GuardiaoCompaxaoBuff>();
			Item.buffTime = 18000;
			Item.shoot = ModContent.ProjectileType<GuardiaoDaCompaxao>();
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaIluminacao>(10)
				.AddIngredient<AlmaDoBudaCelestial>(2)
				.AddIngredient<SeloDoLoto>(2)
				.AddIngredient<EssenciaDeLuz>(4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}