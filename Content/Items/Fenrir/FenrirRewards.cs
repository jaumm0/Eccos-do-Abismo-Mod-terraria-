using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Projectiles.FenrirCombat;
using EcosDoAbismo.Content.Tiles.FenrirDecor;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.FenrirRewards
{
	public abstract class FenrirReward : ModItem
	{
		public override string Texture => "EcosDoAbismo/Content/Items/Fenrir/" + Name;
		protected void BaseStats() {
			Item.width = Item.height = 42;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 6);
		}
	}

	public class PresaDoRagnarok : FenrirReward
	{
		public override void SetDefaults() {
			BaseStats();
			Item.DamageType = DamageClass.Melee;
			Item.damage = 61;
			Item.knockBack = 6f;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = Item.useAnimation = 24;
			Item.shoot = ModContent.ProjectileType<CorteDaPresa>();
			Item.shootSpeed = 10f;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
		}
	}

	public class GarrasDeGleipnir : FenrirReward
	{
		private bool reverse;
		public override void SetDefaults() {
			BaseStats();
			Item.DamageType = DamageClass.Melee;
			Item.damage = 46;
			Item.knockBack = 3.8f;
			Item.useTime = Item.useAnimation = 17;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.shoot = ModContent.ProjectileType<GarraEncadeada>();
			Item.shootSpeed = 1f;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item71;
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
			int type, int damage, float knockback) {
			reverse = !reverse;
			Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, damage, knockback,
				player.whoAmI, velocity.ToRotation(), reverse ? 1f : -1f);
			return false;
		}
	}

	public class UivoDoFimbulwinter : FenrirReward
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;
		public override void SetDefaults() {
			BaseStats();
			Item.DefaultToStaff(ModContent.ProjectileType<UivoPrimordial>(), 10f, 26, 14);
			Item.damage = 44;
			Item.knockBack = 3f;
			Item.UseSound = SoundID.Item28;
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
			int type, int damage, float knockback) {
			for (int i = -1; i <= 1; i++)
				Projectile.NewProjectile(source, position, velocity.RotatedBy(i * .15f), type, damage, knockback, player.whoAmI);
			return false;
		}
	}

	public class ArcoDoDevorador : FenrirReward
	{
		public override void SetDefaults() {
			BaseStats();
			Item.DefaultToRangedWeapon(ProjectileID.WoodenArrowFriendly, AmmoID.Arrow, 20, 13f, true);
			Item.damage = 48;
			Item.knockBack = 3.2f;
			Item.UseSound = SoundID.Item5;
		}
		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.WoodenArrowFriendly)
				type = ModContent.ProjectileType<FlechaDoDevorador>();
		}
	}

	public class CajadoDaMatilha : FenrirReward
	{
		public override void SetDefaults() {
			BaseStats();
			Item.DamageType = DamageClass.Summon;
			Item.damage = 43;
			Item.knockBack = 2.5f;
			Item.mana = 10;
			Item.noMelee = true;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = Item.useAnimation = 30;
			Item.UseSound = SoundID.Item44;
			Item.buffType = ModContent.BuffType<MatilhaDeFenrirBuff>();
			Item.shoot = ModContent.ProjectileType<LoboDaMatilha>();
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
			int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			var wolf = Projectile.NewProjectileDirect(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			wolf.originalDamage = Item.damage;
			return false;
		}
	}

	public class AlmaDaFeraPrimordial : FenrirReward
	{
		public override void SetDefaults() {
			BaseStats();
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 35);
		}
	}

	public class FilhoteDeFenrir : FenrirReward
	{
		public override void SetDefaults() {
			BaseStats();
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = Item.useAnimation = 20;
			Item.noMelee = true;
			Item.buffType = ModContent.BuffType<FilhoteDeFenrirBuff>();
			Item.buffTime = 3600;
			Item.UseSound = SoundID.Item2;
		}
	}

	public class TrofeuDeFenrir : FenrirReward
	{
		public override void SetDefaults() {
			BaseStats();
			Item.DefaultToPlaceableTile(ModContent.TileType<TrofeuDeFenrirTile>());
		}
	}
}
