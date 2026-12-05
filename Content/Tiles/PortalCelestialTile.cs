using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Portal Celestial: o portão 2x2 dourado para o Jardim Celestial.
	///   - Fora do bolsão: leva ao santuário flutuante;
	///   - Dentro do bolsão: devolve ao ponto de renascimento do mundo.
	/// Obtido ao fundir os espólios do Buda — a dimensão abre a quem já o
	/// atravessou em batalha.
	/// </summary>
	public class PortalCelestialTile : ModTile
	{
		/// <summary>Sheet horizontal com 8 frames de 96x144 do portal girando.</summary>
		private const int SheetFrames = 8;
		private const int FrameWidth = 96;
		private const int FrameHeight = 144;

		private static Asset<Texture2D> _sheet;

		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLavaDeath[Type] = false;

			// Portal 2x2 (configuração manual para controlar âncora no chão).
			TileObjectData.newTile.Width = 2;
			TileObjectData.newTile.Height = 2;
			TileObjectData.newTile.Origin = new Terraria.DataStructures.Point16(0, 1);
			TileObjectData.newTile.AnchorBottom = new Terraria.DataStructures.AnchorData(
				Terraria.Enums.AnchorType.SolidTile, 2, 0);
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
			// Sem isto, CoordinateWidth/CoordinatePadding ficam em 0 ->
			// CoordinateFullWidth calcula 0 e o TileFrame divide por zero
			// (CheckModTile), quebrando a colocação de QUALQUER bloco vizinho.
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(255, 214, 130), Language.GetText("Mods.EcosDoAbismo.Tiles.PortalCelestial"));

			DustType = DustID.GoldCoin;
			HitSound = SoundID.Item8;
			RegisterItemDrop(ModContent.ItemType<PortalCelestial>());

			_sheet = ModContent.Request<Texture2D>(
				"EcosDoAbismo/Content/Tiles/PortalCelestialTile_Sheet", AssetRequestMode.ImmediateLoad);
		}

		public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

		public override bool RightClick(int x, int y) {
			Player player = Main.LocalPlayer;
			bool inPocket = BudaLocation.InterorRect.Contains(x, y);

			Vector2 destination;
			string msgKey;

			if (inPocket) {
				// De volta ao mundo, no ponto de renascimento.
				destination = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 3) * 16f);
				msgKey = "Mods.EcosDoAbismo.Misc.BudaReturn";
			}
			else {
				// Mundos antigos não têm o bolsão — o Portal o ergue sob
				// demanda antes da travessia (só o servidor/single gera),
				// e garante a porta de entrada de pé junto ao spawn.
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

			// Rito da travessia: ouro desta vez — a assinatura do Buda.
			Fx.Ring(player.Center, 90f, 24, DustID.GoldCoin, 1.5f);
			Fx.Shake(4f);
			player.Teleport(destination, 1);
			Fx.Burst(player.Center, 80f, 30, DustID.GoldCoin, 4f);
			Fx.Shake(4f);

			Main.NewText(Language.GetTextValue(msgKey), new Color(255, 220, 120));
			return true;
		}

		public override void MouseOver(int i, int j) {
			Player player = Main.LocalPlayer;
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconText = Language.GetTextValue("Mods.EcosDoAbismo.Tiles.PortalCelestial");
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.55f + 0.25f * (float)System.Math.Sin((i * 4 + j * 6 + Main.GameUpdateCount) * 0.05f);
			r = 0.70f * pulse;
			g = 0.52f * pulse;
			b = 0.18f * pulse;
		}

		/// <summary>
		/// Desenho animado do portal: a sheet de 8 frames é desenhada UMA vez
		/// por multitile (no canto superior-esquerdo), centrada no footprint
		/// 2x2 com um pequeno respiro para cima.
		/// </summary>
		public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData) {
			Tile tile = Main.tile[i, j];
			// Só o canto superior-esquerdo desenha (frameX/frameY zerados).
			if (tile.TileFrameX != 0 || tile.TileFrameY != 0)
				return;

			// Visibilidade: não desenhar fora da tela.
			Vector2 worldCenter = new Vector2(i * 16f + 16f, j * 16f + 18f - 6f);
			Vector2 screenPos = worldCenter - Main.screenPosition;
			if (screenPos.X < -100 || screenPos.Y < -160
				|| screenPos.X > Main.screenWidth + 100 || screenPos.Y > Main.screenHeight + 160)
				return;

			int frame = (int)(Main.GameUpdateCount / 6f) % SheetFrames;
			Rectangle src = new Rectangle(frame * FrameWidth, 0, FrameWidth, FrameHeight);

			spriteBatch.Draw(_sheet.Value, screenPos, src, Color.White, 0f,
				new Vector2(FrameWidth, FrameHeight) * 0.5f, 0.5f, SpriteEffects.None, 0f);
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}