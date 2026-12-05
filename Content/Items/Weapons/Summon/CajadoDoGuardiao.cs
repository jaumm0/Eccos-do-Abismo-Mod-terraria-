using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Summon
{
	/// <summary>
	/// Cajado do Guardião (Summon, REFEITO): invoca a miniatura do Guardião.
	/// Botão alternativo: alterna todos os seus Guardiões entre o modo
	/// <b>Guarda</b> (flutua perto, dispara Fagulhas) e o modo
	/// <b>Agressivo</b> (mergulha no alvo, dano de contato).
	/// </summary>
	public class CajadoDoGuardiao : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}

		public override void SetDefaults() {
			Item.damage = 36;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 10;
			Item.width = 40;
			Item.height = 40;

			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.knockBack = 2f;
			Item.noMelee = true;
			Item.channel = true;
			Item.noUseGraphic = true;

			Item.value = Item.buyPrice(gold: 6);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item44;

			Item.buffType = ModContent.BuffType<GuardiaoMinionBuff>();
			Item.buffTime = 18000;
			Item.shoot = ModContent.ProjectileType<GuardiaoMinion>();
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player) {
			// Modo alternativo não invoca novo minion: alterna o modo dos existentes.
			if (player.altFunctionUse == 2) {
				GuardiaoMinion.ToggleModeAll(player);
				return true;
			}
			return null;
		}

		// O buff/shoot do vanilla cuida do fluxo de invocação normal; para o modo
		// alternativo impedimos a invocação duplicada via Shoot.
		public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
			Vector2 position, Vector2 velocity, int type, int damage, float knockBack) {
			return player.altFunctionUse != 2;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(12)
				.AddIngredient<PedraAbissal>(10)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}