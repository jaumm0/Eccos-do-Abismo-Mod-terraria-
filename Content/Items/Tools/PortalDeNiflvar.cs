using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Subworlds;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Tools
{
	/// <summary>
	/// Portal de Niflvar: o clique principal finca uma passagem temporária no
	/// chão; o alternativo atravessa a passagem para Niflvar.
	/// </summary>
	public class PortalDeNiflvar : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 36;
			Item.maxStack = 1;
			Item.consumable = false;

			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 45;
			Item.useAnimation = 45;

			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1);
			Item.UseSound = SoundID.Item8;
		}

		public override bool CanUseItem(Player player) => true;

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player) {
			if (player.altFunctionUse == 2) {
				TryTeleport(player);
				return true;
			}

			PlacePortal(player);
			return true;
		}

		private void PlacePortal(Player player) {
			if (!FindGround(player, Main.MouseWorld, out Vector2 ground)) {
				if (player.whoAmI == Main.myPlayer)
					Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.NiflvarPortalNeedsGround"), new Color(220, 80, 70));
				return;
			}

			// Só há um portal ativo por jogador. O novo toma o lugar do anterior.
			foreach (Projectile projectile in Main.ActiveProjectiles) {
				if (projectile.owner == player.whoAmI && projectile.type == ModContent.ProjectileType<PortalDeNiflvarAtivo>())
					projectile.Kill();
			}

			if (Main.myPlayer == player.whoAmI) {
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), ground, Vector2.Zero,
					ModContent.ProjectileType<PortalDeNiflvarAtivo>(), 0, 0f, player.whoAmI);
			}
			Fx.Ring(ground + new Vector2(0, 40f), 30f, 8, DustID.RedTorch, 1.1f);
			Fx.Shake(3f);
		}

		private void TryTeleport(Player player) {
			Projectile portal = FindPortal(player);
			if (portal == null) {
				if (player.whoAmI == Main.myPlayer)
					Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.NiflvarNoPortal"), new Color(220, 80, 70));
				return;
			}
			// A passagem é o portal que foi aberto no chão — não um marcador de
			// teleporte. O efeito de saída nasce nele antes da troca de mundo.
			SpawnRedArc(player, portal.Center);
			Fx.Burst(portal.Center, 54f, 20, DustID.RedTorch, 3.5f);
			Fx.Shake(4f);

			Color voz = new Color(220, 70, 60);
			if (SubworldSystem.IsActive<NiflvarSubworld>()) {
				SubworldSystem.Exit();
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.NiflvarReturn"), voz);
			}
			else {
				SubworldSystem.Enter<NiflvarSubworld>();
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.NiflvarTravel"), voz);
			}
		}

		private static Projectile FindPortal(Player player) {
			foreach (Projectile projectile in Main.ActiveProjectiles) {
				if (projectile.owner == player.whoAmI && projectile.type == ModContent.ProjectileType<PortalDeNiflvarAtivo>())
					return projectile;
			}
			return null;
		}

		private static bool FindGround(Player player, Vector2 cursor, out Vector2 ground) {
			Point start = cursor.ToTileCoordinates();
			int x = Utils.Clamp(start.X, 10, Main.maxTilesX - 11);
			int startY = Utils.Clamp(start.Y, 10, Main.maxTilesY - 11);
			for (int y = startY; y < Math.Min(startY + 40, Main.maxTilesY - 10); y++) {
				if (WorldGen.SolidTile(x, y)) {
					Vector2 candidate = new Vector2(x * 16f + 8f, y * 16f - 42f);
					Vector2 topLeft = candidate + new Vector2(-player.width * 0.5f, 21f - player.height * 0.5f);
					if (!Collision.SolidCollision(topLeft, player.width, player.height)) {
						ground = candidate;
						return true;
					}
				}
			}
			ground = Vector2.Zero;
			return false;
		}

		private void SpawnRedArc(Player player, Vector2 center) {
			if (Main.netMode == NetmodeID.Server)
				return;

			Projectile.NewProjectile(player.GetSource_ItemUse(Item), center, Vector2.Zero,
				ModContent.ProjectileType<ArcoDeNiflvar>(), 0, 0f, player.whoAmI);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Placeable.BiomaNordico.Frostbite>(8)
				.AddIngredient<Placeable.BiomaNordico.NeveNordica>(20)
				.AddIngredient<Placeable.BiomaNordico.PedraNordicaEscura>(15)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
