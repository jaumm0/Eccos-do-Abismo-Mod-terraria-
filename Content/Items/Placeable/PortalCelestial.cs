using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable
{
	/// <summary>
	/// Portal Celestial (item): usar o item É atravessar o portão. Sem
	/// colocação, sem falha silenciosa:
	///   - Fora do Jardim: ergue o santuário (sob demanda, em qualquer mundo)
	///     e teleporta para ele — e fixa um portal permanente junto ao spawn;
	///   - Dentro do Jardim: devolve ao ponto de renascimento.
	/// Fundido a partir dos espólios do próprio Buda.
	/// </summary>
	public class PortalCelestial : ModItem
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

			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 5);
			Item.UseSound = SoundID.Item8;
		}

		public override bool CanUseItem(Player player) {
			return true; // a travessia acontece em UseItem
		}

		public override bool? UseItem(Player player) {
			Microsoft.Xna.Framework.Point tilePos = player.Center.ToTileCoordinates();
			bool inPocket = BudaLocation.InterorRect.Contains(tilePos.X, tilePos.Y);

			Vector2 destination;
			string msgKey;

			if (inPocket) {
				// De volta ao mundo, no ponto de renascimento.
				destination = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 3) * 16f);
				msgKey = "Mods.EcosDoAbismo.Misc.BudaReturn";
			}
			else {
				// Mundos antigos não têm o bolsão — o Portal o ergue sob
				// demanda (só servidor/single gera) e garante a porta fixa
				// de entrada junto ao spawn.
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					BudaGenPass.EnsurePocket();
					BudaGenPass.EnsureEntryPortal();
				}

				Point c = BudaLocation.Center;
				Rectangle interior = BudaLocation.InterorRect;
				// Desembarca sobre o piso central do santuário.
				int floorTop = interior.Bottom - 6;
				destination = new Vector2(c.X * 16f, (floorTop - 3) * 16f);
				msgKey = "Mods.EcosDoAbismo.Misc.BudaTravel";
			}

			// Rito da travessia: ouro — a assinatura do Buda.
			Fx.Ring(player.Center, 90f, 24, DustID.GoldCoin, 1.5f);
			Fx.Shake(4f);
			player.Teleport(destination, 1);
			Fx.Burst(player.Center, 80f, 30, DustID.GoldCoin, 4f);
			Fx.Shake(4f);

			Main.NewText(Language.GetTextValue(msgKey), new Color(255, 220, 120));
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaIluminacao>(12)
				.AddIngredient<AlmaDoBudaCelestial>(3)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}