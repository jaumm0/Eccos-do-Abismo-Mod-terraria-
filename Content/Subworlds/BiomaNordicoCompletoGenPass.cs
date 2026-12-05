using System;
using EcosDoAbismo.Content.Tiles;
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
	/// GenPass do Interlúnio Nórdico completo: o mundo INTEIRO é um bioma
	/// nórdico único — o "Inverno Eterno". Nada de casca com salão do Vazio:
	/// céu aberto com sol, colinas de neve, montanhas, subsolo de Pedra
	/// Nórdica com veios de Gelo/Pedra Escura/Pedra Rúnica, cavernas gigantes,
	/// lagos congelados, estalactites de gelo, ruínas e torres na superfície,
	/// salões arruinados no subsolo, a Yggdrasil gigante no centro do mundo
	/// e, sob ela, o Santuário com a Fenda de saída.
	/// A única casca é a contenção nas bordas (Pedra Interluniana, não-minerável).
	/// </summary>
	public class BiomaNordicoCompletoGenPass : GenPass
	{
		public BiomaNordicoCompletoGenPass() : base("Ecos do Abismo: Inverno Eterno", 1f) {
		}

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "O inverno eterno reclama o entre-lugar...";

			ushort contecao = (ushort)ModContent.TileType<PedraInterlunianaTile>();
			ushort fenda = (ushort)ModContent.TileType<FendaDeRessonanciaTile>();

			ushort neve = (ushort)ModContent.TileType<NeveNordicaTile>();
			ushort pedraNeve = (ushort)ModContent.TileType<PedraNordicaComNeveTile>();
			ushort pedra = (ushort)ModContent.TileType<PedraNordicaTile>();
			ushort pedraEscura = (ushort)ModContent.TileType<PedraNordicaEscuraTile>();
			ushort gelo = (ushort)ModContent.TileType<GeloNordicoTile>();
			ushort madeira = (ushort)ModContent.TileType<MadeiraNordicaTile>();
			ushort tijolos = (ushort)ModContent.TileType<TijolosNordicosTile>();
			ushort madeiraViking = (ushort)ModContent.TileType<MadeiraVikingTile>();
			ushort runa = (ushort)ModContent.TileType<RunaAncestralPedraTile>();
			ushort runaAzul = (ushort)ModContent.TileType<RunaPedraAzulLuminosaTile>();
			ushort pedraRunica = (ushort)ModContent.TileType<PedraRunicaGeloLuminescenteTile>();
			ushort blocoRunico = (ushort)ModContent.TileType<BlocoRunicoAncestralTile>();
			ushort pilarPedra = (ushort)ModContent.TileType<PilarNordicoPedraGelidaTile>();
			ushort pilarGelo = (ushort)ModContent.TileType<PilarNordicoGeloTile>();
			ushort tronco = (ushort)ModContent.TileType<TroncoYggdrasilTile>();
			ushort folha = (ushort)ModContent.TileType<MadeiraYggdrasilTile>();

			int W = Main.maxTilesX;
			int H = Main.maxTilesY;

			// Contenção: casca não-minerável nas bordas; o topo fica aberto (céu).
			int side = 60;
			int shellTop = H - 60;
			int x0 = side + 20, x1 = W - side - 20;

			// Estratos: montanha -> pedra; deepY embaixo -> Pedra Escura.
			int deepY = H - 750;
			int midUnder = (deepY + 400) / 2;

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
						if (tx < x0 || tx >= x1 || ty < 0 || ty > shellTop) continue;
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
						if (tx < x0 || tx >= x1 || ty < 0 || ty > shellTop) continue;
						if (d2 > (r - 1) * (r - 1) && rand.Next(2) == 0) continue;
						Clear(tx, ty);
					}
				}
			}

			// ---------- 1) Relevo: colinas e montanhas de neve ----------
			int[] surf = new int[W];
			double p1 = rand.NextDouble() * Math.PI * 2;
			double p2 = rand.NextDouble() * Math.PI * 2;
			double p3 = rand.NextDouble() * Math.PI * 2;
			int baseY = 360;
			int walk = 0;
			for (int x = 0; x < W; x++) {
				double h = baseY
					+ 58 * Math.Sin(x * 0.0055 + p1)
					+ 24 * Math.Sin(x * 0.019 + p2)
					+ 9 * Math.Sin(x * 0.055 + p3);
				walk += rand.Next(-1, 2);
				walk = Math.Clamp(walk, -22, 22);
				surf[x] = Math.Clamp((int)h + walk, 190, 640);
			}

			// Preenche tudo: casca de contenção nas bordas, ar no céu, estratos
			// no subsolo e paredes de neve atrás do terreno.
			for (int x = 0; x < W; x++) {
				bool cascaLateral = x < side || x >= W - side;
				for (int y = 0; y < H; y++) {
					Tile tile = Main.tile[x, y];
					tile.LiquidAmount = 0;

					if (cascaLateral || y >= shellTop) {
						tile.TileType = contecao;
						tile.HasTile = true;
						tile.WallType = WallID.SnowWallUnsafe;
						continue;
					}

					if (y < surf[x]) {
						// céu aberto: ar puro, sol do submundo entra
						tile.HasTile = false;
						tile.WallType = WallID.None;
						continue;
					}

					int d = y - surf[x];
					// quanto mais alto o terreno, mais grossa a capa de neve
					int snowThick = 3 + Math.Max(0, (baseY - surf[x])) / 8;

					ushort t;
					if (d == 0) t = neve;
					else if (d <= snowThick) t = pedraNeve;
					else if (y >= deepY) t = pedraEscura;
					else t = pedra;

					tile.TileType = t;
					tile.HasTile = true;
					tile.WallType = WallID.SnowWallUnsafe;
				}

				progress.Set(x / (float)W * 0.45f);
			}

			// ---------- 2) Veios: Pedra Escura, Gelo e Pedra Rúnica ----------
			for (int k = 0; k < 1600; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 8, shellTop - 6);
				Blob(cx, cy, rand.Next(2, 8), pedraEscura);
			}
			for (int k = 0; k < 1100; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 8, deepY);
				Blob(cx, cy, rand.Next(2, 6), gelo);
			}
			for (int k = 0; k < 900; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(midUnder, shellTop - 6);
				Blob(cx, cy, rand.Next(1, 5), pedraRunica);
			}
			progress.Set(0.55f);

			// ---------- 3) Cavernas ----------
			for (int k = 0; k < 2800; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 10, shellTop - 4);
				CarveBlob(cx, cy, rand.Next(3, 12));
			}
			// megacavernas no fundo
			for (int k = 0; k < 70; k++) {
				int cx = rand.Next(x0 + 50, x1 - 50);
				int cy = rand.Next(deepY + 60, shellTop - 40);
				CarveBlob(cx, cy, rand.Next(14, 24));
			}
			progress.Set(0.66f);

			// ---------- 4) Lagos congelados na superfície ----------
			for (int k = 0; k < 150; k++) {
				int cx = rand.Next(x0 + 30, x1 - 30);
				int w = rand.Next(8, 28);
				for (int x = cx; x < cx + w && x < x1; x++) {
					int s = surf[x];
					for (int y = s; y <= s + 2; y++) Set(x, y, gelo);
				}
			}
			progress.Set(0.69f);

			// ---------- 5) Yggdrasil gigante no centro do mundo ----------
			// A Árvore-Mãe: tronco de TroncoYggdrasil com galhos, copa de
			// Madeira Yggdrasil nevada e raízes afundando no subsolo.
			int yggX = W / 2;
			int yggBase = surf[yggX];
			// aplaina a base da árvore
			for (int x = yggX - 6; x <= yggX + 6; x++) {
				int s = yggBase;
				for (int y = s - 4; y < s; y++) Clear(x, y);
				for (int y = s; y <= s + 3; y++) Set(x, y, pedraNeve);
				surf[x] = s;
			}
			// raízes
			for (int r = 0; r < 4; r++) {
				int dir = r % 2 == 0 ? -1 : 1;
				int rx = yggX + dir * (2 + r * 2);
				int ry = yggBase + 1 + r;
				for (int dx = 0; dx <= r + 1; dx++) {
					Set(rx + dir * dx, ry + dx / 2, tronco);
				}
			}
			// tronco 3 de largura com afunilamento no topo
			int trunkH = 120;
			for (int y = yggBase; y > yggBase - trunkH; y--) {
				int altura = yggBase - y;
				int half = altura > trunkH - 14 ? 1 : 2;
				for (int x = yggX - half; x <= yggX + half; x++) {
					// tronco irregular: aqui e ali falta uma tira lateral
					if (half == 2 && Math.Abs(x - yggX) == 2 && rand.Next(6) == 0) continue;
					Set(x, y, tronco);
				}
			}
			// galhos horizontais
			foreach (int bh in new[] { 45, 72, 96 }) {
				int by = yggBase - bh;
				for (int dir = -1; dir <= 1; dir += 2) {
					int len = rand.Next(5, 9);
					for (int dx = 3; dx < 3 + len; dx++) {
						Set(yggX + dir * dx, by + (dx % 3 == 0 ? 1 : 0), tronco);
					}
				}
			}
			// copa: elipse de Madeira Yggdrasil com bordas irregulares e neve
			int canCX = yggX, canCY = yggBase - trunkH - 8;
			int rxMax = 42, ryMax = 26;
			for (int dx = -rxMax; dx <= rxMax; dx++) {
				for (int dy = -ryMax; dy <= ryMax; dy++) {
					double dist = (dx / (double)rxMax) * (dx / (double)rxMax)
						+ (dy / (double)ryMax) * (dy / (double)ryMax);
					if (dist > 1.0) continue;
					if (dist > 0.72 && rand.Next(3) == 0) continue; // borda irregular
					int tx = canCX + dx, ty = canCY + dy;
					if (tx < x0 || tx >= x1) continue;
					Tile t = Main.tile[tx, ty];
					if (t.HasTile && t.TileType == contecao) continue;
					Set(tx, ty, folha);
					// neve pousada na parte de cima da copa
					if (!Main.tile[tx, ty - 1].HasTile && rand.Next(3) == 0) Set(tx, ty - 1, neve);
				}
			}
			// oco interno da copa (folha por cima do tronco, mas com clareira)
			for (int dx = -3; dx <= 3; dx++) {
				for (int dy = -3; dy <= 3; dy++) {
					if (dx * dx + dy * dy > 9) continue;
					Clear(canCX + dx, canCY + dy);
				}
			}
			progress.Set(0.73f);

			// ---------- 6) Santuário da Fenda (saída) + spawn ----------
			int shrineX = yggX + 24;
			if (shrineX >= x1 - 20) shrineX = yggX - 24;
			int shrineBase = surf[shrineX];
			for (int x = shrineX - 7; x <= shrineX + 7; x++) {
				int s = shrineBase;
				for (int y = s - 9; y < s; y++) Clear(x, y);
				for (int y = s; y <= s + 2; y++) Set(x, y, y == s ? tijolos : pedraNeve);
				surf[x] = s;
			}
			// postes de tijolos e runas azuis ladeando a plataforma
			Set(shrineX - 6, shrineBase - 1, tijolos);
			Set(shrineX + 6, shrineBase - 1, tijolos);
			Set(shrineX - 5, shrineBase - 2, runaAzul);
			Set(shrineX + 5, shrineBase - 2, runaAzul);
			// a Fenda de saída (2x2, ancorada no piso de tijolos)
			WorldGen.PlaceObject(shrineX, shrineBase - 2, fenda, true);

			Main.spawnTileX = shrineX + 3;
			Main.spawnTileY = shrineBase - 3;
			progress.Set(0.76f);

			// ---------- 7) Ruínas e torres na superfície ----------
			int nextRuin = x0 + 160;
			while (nextRuin < x1 - 160) {
				int cx = nextRuin + rand.Next(0, 120);
				bool pertoYgg = Math.Abs(cx - yggX) < 130;
				bool pertoSantu = Math.Abs(cx - shrineX) < 40;

				if (!pertoYgg && !pertoSantu) {
					int s = surf[cx];
					int hw = rand.Next(6, 12);
					int xa = cx - hw, xb = cx + hw;

					// plataforma nivelada de tijolos
					for (int x = xa; x <= xb; x++) {
						for (int y = s - 10; y < s; y++) Clear(x, y);
						for (int y = s; y <= s + 5; y++) Set(x, y, y == s ? tijolos : pedraNeve);
						surf[x] = s;
					}

					// paredes laterais quebradas
					for (int y = s - 6; y < s; y++) {
						if (rand.Next(4) != 0) Set(xa, y, tijolos);
						if (rand.Next(4) != 0) Set(xb, y, tijolos);
					}
					// restos de parede superior
					for (int x = xa + 2; x <= xb - 2; x++) {
						if (rand.Next(3) == 0) Set(x, s - 7, tijolos);
					}

					// às vezes, uma torre de vigia quebrada
					if (rand.Next(3) == 0) {
						int tx = cx - 1;
						int th = rand.Next(9, 14);
						for (int y = s - th; y < s - 5; y++) {
							if (rand.Next(5) == 0) continue; // lacunas
							Set(tx, y, tijolos);
							Set(tx + 2, y, tijolos);
						}
						// piso superior de madeira viking
						for (int x = tx; x <= tx + 2; x++) Set(x, s - th - 1, madeiraViking);
						Set(tx + 1, s - th - 2, runaAzul);
					}

					// pilares de pedra gélida guardando as laterais (2x3)
					WorldGen.PlaceObject(xa + 2, s - 1, pilarPedra, true);
					WorldGen.PlaceObject(xb - 3, s - 1, pilarPedra, true);

					// bloco rúnico 3x3 no centro (moldura = posição no grupo)
					for (int ddx = 0; ddx < 3; ddx++) {
						for (int ddy = 0; ddy < 3; ddy++) {
							int tx = cx - 1 + ddx;
							int ty = s - 4 + ddy;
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

				nextRuin += rand.Next(280, 480);
			}
			progress.Set(0.82f);

			// ---------- 8) Salões arruinados no subsolo ----------
			for (int k = 0; k < 16; k++) {
				int cx = rand.Next(x0 + 80, x1 - 80);
				int cy = rand.Next(Math.Max(surf[cx] + 90, 500), deepY - 40);
				int rx = rand.Next(12, 22);
				int ry = rand.Next(7, 11);

				// escava a elipse do salão
				for (int dx = -rx; dx <= rx; dx++) {
					for (int dy = -ry; dy <= ry; dy++) {
						double dist = (dx / (double)rx) * (dx / (double)rx)
							+ (dy / (double)ry) * (dy / (double)ry);
						if (dist > 1.0) continue;
						if (dist > 0.8 && rand.Next(2) == 0) continue;
						Clear(cx + dx, cy + dy);
					}
				}

				// piso de tijolos com falhas
				for (int dx = -rx + 2; dx <= rx - 2; dx++) {
					if (rand.Next(9) == 0) continue;
					int fy = cy + ry - 1;
					if (!Main.tile[cx + dx, fy].HasTile) Set(cx + dx, fy, tijolos);
				}

				// pilares segurando o teto
				for (int px = cx - rx + 5; px <= cx + rx - 6; px += rand.Next(6, 11)) {
					for (int py = cy - ry + 2; py <= cy + ry - 2; py++) {
						Set(px, py, rand.Next(2) == 0 ? tijolos : pedraNeve);
					}
				}

				// bloco rúnico central 3x3 sobre o piso
				int bx = cx - 1, by = cy + ry - 4;
				for (int ddx = 0; ddx < 3; ddx++) {
					for (int ddy = 0; ddy < 3; ddy++) {
						Set(bx + ddx, by + ddy, blocoRunico);
						Tile t = Main.tile[bx + ddx, by + ddy];
						t.TileFrameX = (short)(ddx * 18);
						t.TileFrameY = (short)(ddy * 18);
					}
				}

				// runas azuis nas paredes do salão — a luz do lugar
				for (int m = 0; m < 14; m++) {
					int ax = cx + rand.Next(-rx + 2, rx - 1);
					int ay = cy + rand.Next(-ry + 2, ry - 1);
					if (!Main.tile[ax, ay].HasTile && WorldGen.SolidTile(ax, ay + 1)) {
						Set(ax, ay, runaAzul);
					}
				}
			}
			progress.Set(0.87f);

			// ---------- 9) Pinheiros mortos e pilares soltos ----------
			for (int k = 0; k < 900; k++) {
				int x = rand.Next(x0 + 20, x1 - 20);
				if (Math.Abs(x - yggX) < 40 || Math.Abs(x - shrineX) < 20) continue;
				int s = surf[x];
				if (!WorldGen.SolidTile(x, s)) continue;
				int h = rand.Next(5, 11);
				for (int y = s - h; y < s; y++) Set(x, y, madeira);
				if (rand.Next(2) == 0) Set(x - 1, s - 3, madeira);
				if (rand.Next(2) == 0) Set(x + 1, s - 4, madeira);
				if (rand.Next(2) == 0) Set(x, s - h - 1, neve); // topo nevado
			}
			for (int k = 0; k < 220; k++) {
				int x = rand.Next(x0 + 30, x1 - 30);
				int s = surf[x];
				if (WorldGen.SolidTile(x, s)) WorldGen.PlaceObject(x, s - 1, pilarGelo, true);
			}
			progress.Set(0.9f);

			// ---------- 10) Cintilação da superfície: runas azuis embutidas ----------
			for (int k = 0; k < 1500; k++) {
				int x = rand.Next(x0, x1);
				int y = surf[x] + rand.Next(2, 18);
				if (y > shellTop - 4) continue;
				Tile t = Main.tile[x, y];
				if (t.HasTile && t.TileType != contecao) {
					t.TileType = runaAzul;
				}
			}

			// ---------- 11) Decoração de cavernas ----------
			// estalactites e estalagmites de gelo
			for (int k = 0; k < 2400; k++) {
				int x = rand.Next(x0, x1);
				int y = rand.Next(surf[x] + 12, shellTop - 4);
				if (Main.tile[x, y].HasTile) continue;

				if (WorldGen.SolidTile(x, y - 1)) {
					// pende do teto
					int len = rand.Next(1, 4);
					for (int dy = 0; dy < len && !Main.tile[x, y + dy].HasTile; dy++) {
						Set(x, y + dy, gelo);
					}
				}
				else if (WorldGen.SolidTile(x, y + 1)) {
					// sobe do chão
					int len = rand.Next(1, 4);
					for (int dy = 0; dy < len && !Main.tile[x, y - dy].HasTile; dy++) {
						Set(x, y - dy, gelo);
					}
				}
			}
			// runas em pisos de caverna
			for (int k = 0; k < 700; k++) {
				int x = rand.Next(x0, x1);
				int y = rand.Next(surf[x] + 12, shellTop - 4);
				Tile t = Main.tile[x, y];
				if (!t.HasTile && WorldGen.SolidTile(x, y + 1)) Set(x, y, rand.Next(3) == 0 ? runa : runaAzul);
			}
			// pilares de gelo em cavernas largas
			for (int k = 0; k < 300; k++) {
				int x = rand.Next(x0, x1);
				int y = rand.Next(surf[x] + 12, shellTop - 4);
				if (WorldGen.SolidTile(x, y + 1) && !Main.tile[x, y].HasTile) {
					WorldGen.PlaceObject(x, y, pilarGelo, true);
				}
			}
			progress.Set(0.95f);

			// ---------- 12) Passe final de molduras ----------
			// Framing vanilla (WorldGen.TileFrame funciona durante a geração):
			// minérios nórdicos (os antigos e os das armaduras de classe)
			Tiles.BiomaNordico.MineriosNordicos.Gerar(x0, x1, H / 3, H - 60);

			// o próprio jogo decide moldura/merge a partir das tabelas
			// tileMerge/tileMergeDirt registradas pelo NordicMergeSystem.
			for (int x = x0; x < x1; x++) {
				for (int y = 0; y < H; y++) {
					Tile t = Main.tile[x, y];
					if (!t.HasTile) continue;

					// bloco rúnico 3x3 já tem moldura explícita — pular
					if (t.TileType == blocoRunico || t.TileType == contecao) continue;

					switch (t.TileType) {
						case var _ when t.TileType == neve || t.TileType == pedra || t.TileType == pedraNeve
							|| t.TileType == pedraEscura || t.TileType == gelo || t.TileType == madeira
							|| t.TileType == runaAzul || t.TileType == pedraRunica
							|| t.TileType == folha || t.TileType == tronco
							|| t.TileType == madeiraViking || t.TileType == tijolos:
							WorldGen.TileFrame(x, y, true, true);
							break;
						case var _ when t.TileType == runa:
							FrameRuna(x, y);
							break;
					}
				}

				progress.Set(0.95f + (x - x0) / (float)(x1 - x0) * 0.05f);
			}
		}
	}
}