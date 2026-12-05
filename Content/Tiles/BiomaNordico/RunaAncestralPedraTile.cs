using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Runa Ancestral em Pedra: pedra roxa-violeta antiga talhada com runas.
	/// A sheet tem 6 runas diferentes — o TileFrame escolhe a variação por
	/// hash determinístico da posição, então muros de runas ficam variados.
	/// </summary>
	public class RunaAncestralPedraTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileFrameImportant[Type] = true; // framing 100% custom (TileFrame abaixo)

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.RunaAncestralPedra>());
			AddMapEntry(new Color(104, 96, 126), Language.GetText("Mods.EcosDoAbismo.Tiles.RunaAncestralPedra"));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Framing custom sobre a sheet 54x54: 6 runas distintas espalhadas em
		// 9 molduras 16x16 (pitch 18px). Variação por hash de (i, j).
		public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) {
			int variant = (i * 7 + j * 13 + i * j) % 6;
			int col = variant % 3;
			int row = variant / 3;

			Tile tile = Main.tile[i, j];
			tile.TileFrameX = (short)(col * 18);
			tile.TileFrameY = (short)(row * 18);
			return false; // sem o framing padrão do jogo
		}
	}
}