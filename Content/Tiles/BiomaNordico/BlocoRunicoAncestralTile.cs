using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco Rúnico de Pedra Ancestral: macro-bloco 3x3 — a estrutura ancestral
	/// completa, com 8 pedras rúnicas talhadas e a runa central incandescente
	/// (que emite luz azul mais forte que as bordas).
	///
	/// Colocação: o item coloca a pedra âncora (canto sup. esq.) e o
	/// PlaceInWorld completa os outros 8 tiles com as molduras do 3x3.
	/// Mineração: quebrar qualquer pedra destrói o grupo inteiro e derruba
	/// 1 item (TileFrame detecta o grupo quebrado e colapsa).
	/// A posição de cada pedra no grupo vive no próprio frame (frameX/18, frameY/18).
	/// </summary>
	public class BlocoRunicoAncestralTile : ModTile
	{
		public const int Size = 3; // 3x3 tiles

		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true; // emite luz própria (ModifyLight abaixo)
			Main.tileFrameImportant[Type] = true; // framing 100% custom (TileFrame abaixo)

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(0); // sem drop automático: o colapso do grupo derruba 1 item
			AddMapEntry(new Color(96, 88, 130), Language.GetText("Mods.EcosDoAbismo.Tiles.BlocoRunicoAncestral"));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// A runa central incandescente brilha mais que as pedras das bordas.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			Tile tile = Main.tile[i, j];
			if (tile.TileFrameX == 18 && tile.TileFrameY == 18) {
				r = 0.14f;
				g = 0.34f;
				b = 0.55f;
			}
			else {
				r = 0.07f;
				g = 0.18f;
				b = 0.30f;
			}
		}

		// Chamado pelo jogo depois da pedra âncora ser colocada: completa o 3x3.
		public override void PlaceInWorld(int i, int j, Item item) {
			// (i, j) = origem da colocação = onde o vanilla colocou a âncora.
			if (!WorldGen.InWorld(i, j, 4))
				return;

			for (int dy = 0; dy < Size; dy++) {
				for (int dx = 0; dx < Size; dx++) {
					Tile t = Main.tile[i + dx, j + dy];
					if (dx == 0 && dy == 0) {
						t.HasTile = true;
						t.TileType = (ushort)Type;
						t.TileFrameX = 0;
						t.TileFrameY = 0;
						continue;
					}
					if (t.HasTile)
						continue; // espaço ocupado — o TileFrame colapsa o grupo depois

					t.HasTile = true;
					t.TileType = (ushort)Type;
					t.TileFrameX = (short)(dx * 18);
					t.TileFrameY = (short)(dy * 18);
				}
			}

			// Só sincroniza depois de escrever tudo, para o TileFrame validar
			// o grupo já completo (evita colapso durante a colocação).
			if (Main.netMode == NetmodeID.SinglePlayer) {
				for (int dy = 0; dy < Size; dy++)
					for (int dx = 0; dx < Size; dx++)
						WorldGen.SquareTileFrame(i + dx, j + dy);
			}
		}

		// Validação do grupo: intacto fica; incompleto colapsa inteiro com 1 drop.
		public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) {
			Tile tile = Main.tile[i, j];

			int dx = tile.TileFrameX / 18;
			int dy = tile.TileFrameY / 18;
			if (dx > Size - 1) dx = 0;
			if (dy > Size - 1) dy = 0;
			int ai = i - dx;
			int aj = j - dy;

			if (!WorldGen.InWorld(ai, aj, Size + 1)) {
				tile.TileFrameX = 0;
				tile.TileFrameY = 0;
				return false;
			}

			int count = 0;
			for (int y = 0; y < Size; y++)
				for (int x = 0; x < Size; x++)
					if (Main.tile[ai + x, aj + y].HasTile && Main.tile[ai + x, aj + y].TileType == Type)
						count++;

			if (count >= Size * Size)
				return false; // grupo intacto — nada a fazer

			if (count <= 1) {
				// pedra solitária (recém colocada / sobrou sozinha): fica como canto sup. esq.
				tile.TileFrameX = 0;
				tile.TileFrameY = 0;
				return false;
			}

			// Grupo quebrado: limpa tudo silenciosamente primeiro…
			for (int y = 0; y < Size; y++) {
				for (int x = 0; x < Size; x++) {
					Tile t = Main.tile[ai + x, aj + y];
					if (t.HasTile && t.TileType == Type)
						t.Clear(TileDataType.Tile);
				}
			}
			// …só então propaga (SquareTileFrame dispara TileFrame dos vizinhos;
			// sem reentrada porque não sobra pedra do grupo).
			for (int y = 0; y < Size; y++)
				for (int x = 0; x < Size; x++)
					WorldGen.SquareTileFrame(ai + x, aj + y);

			// 1 item pelo bloco inteiro (servidor/single — cliente autoritativo no MP).
			if (Main.netMode != NetmodeID.MultiplayerClient)
				Item.NewItem(new EntitySource_TileBreak(ai, aj), ai * 16, aj * 16, Size * 16, Size * 16,
					ModContent.ItemType<Items.Placeable.BiomaNordico.BlocoRunicoAncestral>());

			return false; // framing 100% custom
		}
	}
}