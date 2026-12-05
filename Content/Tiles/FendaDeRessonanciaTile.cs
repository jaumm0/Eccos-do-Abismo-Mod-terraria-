using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Subworlds;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Fenda de Ressonância: portal 2x2 do mod. Interagir atravessa a Fenda:
	///   - No mundo principal: abre o Interlúnio (dimensão própria, submundo);
	///   - Dentro do Interlúnio: devolve ao mundo principal (ponto de spawn).
	/// A primeira Fenda fica no Santuário Esquecido; a segunda, na dimensão.
	/// </summary>
	public class FendaDeRessonanciaTile : ModTile
	{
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

			AddMapEntry(new Color(150, 110, 210), Language.GetText("Mods.EcosDoAbismo.Tiles.FendaDeRessonancia"));

			DustType = DustID.Demonite;
			HitSound = SoundID.Item8;
		}

		public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

		public override bool RightClick(int x, int y) {
			Player player = Main.LocalPlayer;

			// Rito da travessia: telegraph e flash antes de a Fenda engolir tudo.
			Fx.Ring(player.Center, 90f, 24, DustID.Demonite, 1.5f);
			Fx.Shake(4f);

			if (SubworldSystem.IsActive<InterlunioNordicoSubworld>() || SubworldSystem.IsActive<InterlunioSubworld>()) {
				// Dentro do entre-lugar: a Fenda devolve ao mundo principal.
				SubworldSystem.Exit();
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.FendaReturn"), Palette.Voice);
			}
			else {
				// No mundo principal: a Fenda abre o Interlúnio Nórdico.
				SubworldSystem.Enter<InterlunioNordicoSubworld>();
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.FendaTravel"), Palette.Voice);
			}

			return true;
		}

		public override void MouseOver(int i, int j) {
			Player player = Main.LocalPlayer;
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconText = Language.GetTextValue("Mods.EcosDoAbismo.Tiles.FendaDeRessonancia");
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}