using System;
using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace EcosDoAbismo.Content.Subworlds
{
	/// <summary>
	/// GenPass do Bioma Nórdico no Interlúnio: transforma a metade superior da
	/// casca (hoje Pedra Interluniana maciça) numa superfície congelada —
	/// colinas de neve, subsolo de Pedra Nórdica com veios de Gelo, Pedra
	/// Escura e Pedra Rúnica luminescente, cavernas, lagos congelados, pinheiros,
	/// ruínas de Tijolos Nórdicos com pilares e blocos rúnicos, e poços
	/// enfeitados que descem até o salão do Vazio.
	/// </summary>
	public class BiomaNordicoGenPass : GenPass
	{
		public BiomaNordicoGenPass() : base("Ecos do Abismo: Bioma Nórdico", 1f) {
		}

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "O frio ecoa entre as runas...";

			ushort neve = (ushort)ModContent.TileType<NeveNordicaTile>();
			ushort pedraNeve = (ushort)ModContent.TileType<PedraNordicaComNeveTile>();
			ushort pedra = (ushort)ModContent.TileType<PedraNordicaTile>();
			ushort pedraEscura = (ushort)ModContent.TileType<PedraNordicaEscuraTile>();
			ushort gelo = (ushort)ModContent.TileType<GeloNordicoTile>();
			ushort madeira = (ushort)ModContent.TileType<MadeiraNordicaTile>();
			ushort tijolos = (ushort)ModContent.TileType<TijolosNordicosTile>();
			ushort runa = (ushort)ModContent.TileType<RunaAncestralPedraTile>();
			ushort runaAzul = (ushort)ModContent.TileType<RunaPedraAzulLuminosaTile>();
			ushort pedraRunica = (ushort)ModContent.TileType<PedraRunicaGeloLuminescenteTile>();
			ushort blocoRunico = (ushort)ModContent.TileType<BlocoRunicoAncestralTile>();
			ushort pilarPedra = (ushort)ModContent.TileType<PilarNordicoPedraGelidaTile>();
			ushort pilarGelo = (ushort)ModContent.TileType<PilarNordicoGeloTile>();

			int W = Main.maxTilesX;
			int H = Main.maxTilesY;
			int hallTop = H / 2;            // teto do salão do Vazio
			int x0 = 100, x1 = W - 100;     // margens da casca
			int y0 = 200;                   // teto da caverna nórdica
			int y1 = hallTop - 8;           // base do bioma (casca separa do salão)

			var rand = WorldGen.genRand;

			// ---------- ajudantes ----------
			void Set(int x, int y, ushort type) {
				if (x < 0 || x >= W || y < 0 || y >= H) return;
				Tile t = Main.tile[x, y];
				t.TileType = type;
				t.HasTile = true;
			}

			void Clear(int x, int y) {
				if (x < 0 || x >= W || y < 0 || y >= H) return;
				Tile t = Main.tile[x, y];
				t.HasTile = false;
				t.LiquidAmount = 0;
			}

			// Runas ancestrais: 6 variantes.
			void FrameRuna(int x, int y) {
				int variant = (x * 7 + y * 13 + x * y) % 6;
				int col = variant % 3;
				int row = variant / 3;
				Tile t = Main.tile[x, y];
				t.TileFrameX = (short)(col * 18);
				t.TileFrameY = (short)(row * 18);
			}

			void Blob(int cx, int cy, int r, ushort type) {
				for (int dx = -r; dx <= r; dx++) {
					for (int dy = -r; dy <= r; dy++) {
						if (dx * dx + dy * dy > r * r) continue;
						int tx = cx + dx, ty = cy + dy;
						if (tx < x0 || tx >= x1 || ty <= y0 || ty > y1) continue;
						Tile t = Main.tile[tx, ty];
						if (!t.HasTile) continue;
						t.TileType = type;
					}
				}
			}

			void CarveBlob(int cx, int cy, int r) {
				for (int dx = -r; dx <= r; dx++) {
					for (int dy = -r; dy <= r; dy++) {
						int d2 = dx * dx + dy * dy;
						if (d2 > r * r) continue;
						int tx = cx + dx, ty = cy + dy;
						if (tx < x0 || tx >= x1 || ty <= y0 || ty > y1) continue;
						// borda irregular
						if (d2 > (r - 1) * (r - 1) && rand.Next(2) == 0) continue;
						Clear(tx, ty);
					}
				}
			}

			// ---------- 1) Relevo: colinas de neve onduladas ----------
			int[] surf = new int[W];
			double p1 = rand.NextDouble() * Math.PI * 2;
			double p2 = rand.NextDouble() * Math.PI * 2;
			int baseY = y0 + 90;
			int walk = 0;
			for (int x = 0; x < W; x++) {
				double h = baseY
					+ 34 * Math.Sin(x * 0.013 + p1)
					+ 14 * Math.Sin(x * 0.041 + p2);
				walk += rand.Next(-1, 2);
				walk = Math.Clamp(walk, -12, 12);
				surf[x] = Math.Clamp((int)h + walk, y0 + 30, y1 - 60);
			}

			for (int x = x0; x < x1; x++) {
				for (int y = y0; y <= y1; y++) {
					Tile tile = Main.tile[x, y];
					if (y < surf[x]) {
						// "céu" congelado: ar com parede de neve ao fundo
						tile.HasTile = false;
						tile.LiquidAmount = 0;
						tile.WallType = WallID.SnowWallUnsafe;
						continue;
					}

					int d = y - surf[x];
					ushort t;
					if (d == 0) t = neve;
					else if (d <= 4) t = pedraNeve;
					else if (y >= y1 - 5) t = pedraEscura;
					else t = pedra;
					tile.TileType = t;
					tile.HasTile = true;
				}

				progress.Set((x - x0) / (float)(x1 - x0) * 0.35f);
			}

			// ---------- 2) Veios: Pedra Escura, Gelo e Pedra Rúnica ----------
			int midY = (y0 + y1) / 2;
			for (int k = 0; k < 900; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 8, y1 - 6);
				Blob(cx, cy, rand.Next(2, 7), pedraEscura);
			}
			for (int k = 0; k < 650; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 8, y1 - 6);
				Blob(cx, cy, rand.Next(2, 6), gelo);
			}
			for (int k = 0; k < 500; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(midY, y1 - 6);
				Blob(cx, cy, rand.Next(1, 4), pedraRunica);
			}
			progress.Set(0.45f);

			// ---------- 3) Cavernas ----------
			for (int k = 0; k < 850; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 10, y1 - 4);
				CarveBlob(cx, cy, rand.Next(3, 11));
			}
			progress.Set(0.6f);

			// ---------- 4) Lagos congelados na superfície ----------
			for (int k = 0; k < 90; k++) {
				int cx = rand.Next(x0 + 30, x1 - 30);
				int w = rand.Next(8, 24);
				for (int x = cx; x < cx + w && x < x1; x++) {
					int s = surf[x];
					Set(x, s, gelo);
					Set(x, s + 1, gelo);
					Set(x, s + 2, gelo);
				}
			}
			progress.Set(0.65f);

			// ---------- 5) Poços: da superfície até o salão do Vazio ----------
			int[] wellsX = new int[3];
			for (int k = 0; k < 3; k++) {
				int cx = x0 + (int)((k + 0.5) * (x1 - x0) / 3.0) + rand.Next(-250, 251);
				cx = Math.Clamp(cx, x0 + 60, x1 - 60);
				wellsX[k] = cx;

				int s = surf[cx];
				// plataforma nivelada com aro de tijolos
				for (int x = cx - 3; x <= cx + 3; x++) {
					for (int y = s - 6; y < s; y++) Clear(x, y);
					for (int y = s; y <= s + 2; y++) Set(x, y, y == s ? tijolos : pedraNeve);
					surf[x] = s;
				}
				// postes de tijolos nas bordas
				Set(cx - 3, s - 1, tijolos);
				Set(cx + 3, s - 1, tijolos);

				// descida: 5 de largura, atravessa o subsolo até o salão
				for (int y = s; y <= hallTop + 1; y++) {
					for (int x = cx - 2; x <= cx + 2; x++) Clear(x, y);
				}
				// degraus alternados para quebrar a queda, com runas azuis nas
				// paredes do poço a cada trecho — a descida fica iluminada
				bool alt = false;
				int nextGlow = s + 12;
				for (int y = s + 34; y < hallTop; y += 34) {
					int lx = alt ? cx + 2 : cx - 2;
					Set(lx, y, tijolos);
					Set(lx + (alt ? -1 : 1), y, tijolos);
					// runa luminosa incrustada na parede lateral do poço
					int wallX = alt ? cx + 3 : cx - 3;
					if (y > nextGlow) {
						Set(wallX, y - 2, runaAzul);
						nextGlow = y + 22;
					}
					alt = !alt;
				}
				// runa luminosa na boca do poço
				Set(cx - 3, s - 2, runaAzul);
				progress.Set(0.65f + k / 3f * 0.1f);
			}

			// ---------- 6) Ruínas nórdicas na superfície ----------
			int nextRuin = x0 + 180;
			while (nextRuin < x1 - 180) {
				int cx = nextRuin + rand.Next(0, 120);
				bool pertoPoco = false;
				foreach (int wx in wellsX) {
					if (Math.Abs(cx - wx) < 40) pertoPoco = true;
				}
				if (!pertoPoco) {
					int s = surf[cx];
					int hw = rand.Next(6, 11);
					int xa = cx - hw, xb = cx + hw;

					// plataforma nivelada de tijolos
					for (int x = xa; x <= xb; x++) {
						for (int y = s - 9; y < s; y++) Clear(x, y);
						for (int y = s; y <= s + 5; y++) Set(x, y, y == s ? tijolos : pedraNeve);
						surf[x] = s;
					}

					// paredes laterais quebradas
					for (int y = s - 5; y < s; y++) {
						if (rand.Next(4) != 0) Set(xa, y, tijolos);
						if (rand.Next(4) != 0) Set(xb, y, tijolos);
					}
					// restos de parede superior
					for (int x = xa + 2; x <= xb - 2; x++) {
						if (rand.Next(3) == 0) Set(x, s - 6, tijolos);
					}

					// pilares de pedra gélida guardando as laterais (2x3)
					WorldGen.PlaceObject(xa + 2, s - 1, pilarPedra, true);
					WorldGen.PlaceObject(xb - 3, s - 1, pilarPedra, true);

					// bloco rúnico 3x3 no centro (moldura = posição no grupo)
					for (int ddx = 0; ddx < 3; ddx++) {
						for (int ddy = 0; ddy < 3; ddy++) {
							int tx = cx - 1 + ddx;
							int ty = s - 3 + ddy;
							Set(tx, ty, blocoRunico);
							Tile t = Main.tile[tx, ty];
							t.TileFrameX = (short)(ddx * 18);
							t.TileFrameY = (short)(ddy * 18);
						}
					}

					// runas ancestrais espalhadas pelo chão da ruína
					for (int x = xa + 2; x <= xb - 2; x++) {
						if (rand.Next(6) == 0) Set(x, s - 1, runa);
					}
				}

				nextRuin += rand.Next(300, 520);
			}
			progress.Set(0.85f);

			// ---------- 7) Pinheiros mortos e pilares soltos ----------
			for (int k = 0; k < 500; k++) {
				int x = rand.Next(x0 + 20, x1 - 20);
				int s = surf[x];
				if (!WorldGen.SolidTile(x, s)) continue;
				int h = rand.Next(5, 10);
				for (int y = s - h; y < s; y++) Set(x, y, madeira);
				if (rand.Next(2) == 0) Set(x - 1, s - 3, madeira);
				if (rand.Next(2) == 0) Set(x + 1, s - 4, madeira);
				if (rand.Next(2) == 0) Set(x, s - h - 1, neve); // topo nevado
			}
			for (int k = 0; k < 100; k++) {
				int x = rand.Next(x0 + 30, x1 - 30);
				int s = surf[x];
				if (WorldGen.SolidTile(x, s)) WorldGen.PlaceObject(x, s - 1, pilarGelo, true);
			}

			// ---------- 7b) Cintilação na superfície: runas azuis embutidas ----------
			// Logo abaixo da relva, as colinas brilham em azul-gelo — a "aurora"
			// do bioma torna o horizonte navegável no breu.
			for (int k = 0; k < 700; k++) {
				int x = rand.Next(x0, x1);
				int y = surf[x] + rand.Next(2, 16);
				if (y > y1 - 4) continue;
				Tile t = Main.tile[x, y];
				if (t.HasTile) {
					t.TileType = runaAzul;
				}
			}
			progress.Set(0.9f);

			// ---------- 8) Decoração de cavernas: runas e pilares de gelo ----------
			for (int k = 0; k < 400; k++) {
				int x = rand.Next(x0, x1);
				int y = rand.Next(midY, y1 - 4);
				Tile t = Main.tile[x, y];
				if (!t.HasTile && WorldGen.SolidTile(x, y + 1)) Set(x, y, rand.Next(3) == 0 ? runa : runaAzul);
			}
			for (int k = 0; k < 200; k++) {
				int x = rand.Next(x0, x1);
				int y = rand.Next(surf[x] + 10, y1 - 4);
				if (WorldGen.SolidTile(x, y + 1) && !Main.tile[x, y].HasTile) WorldGen.PlaceObject(x, y, pilarGelo, true);
			}
			progress.Set(0.95f);

			// ---------- 9) Passe final de molduras ----------
			// Framing vanilla (WorldGen.TileFrame funciona durante a geração):
			// o próprio jogo decide moldura/merge a partir das tabelas
			// tileMerge/tileMergeDirt registradas pelo NordicMergeSystem.
			for (int x = x0; x < x1; x++) {
				for (int y = y0; y <= y1; y++) {
					Tile t = Main.tile[x, y];
					if (!t.HasTile) continue;
					switch (t.TileType) {
						case var _ when t.TileType == neve || t.TileType == pedra || t.TileType == pedraNeve
							|| t.TileType == pedraEscura || t.TileType == gelo || t.TileType == madeira
							|| t.TileType == runaAzul || t.TileType == pedraRunica
							|| t.TileType == tijolos:
							WorldGen.TileFrame(x, y, true, true);
							break;
						case var _ when t.TileType == runa:
							// runas: 6 variantes decorativas
							FrameRuna(x, y);
							break;
					}
				}

				progress.Set(0.95f + (x - x0) / (float)(x1 - x0) * 0.05f);
			}
		}
	}
}