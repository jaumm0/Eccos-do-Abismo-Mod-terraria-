using System;
using System.Collections.Generic;
using EcosDoAbismo.Content.Tiles;
using EcosDoAbismo.Content.Tiles.BiomaNordico;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace EcosDoAbismo.Content.Subworlds
{
	/// <summary>
	/// Niflvar: o Reino da Névoa — a dimensão dos mortos esquecidos. Um mundo
	/// próprio (não é o Interlúnio): planícies gélidas sob um céu penumbroso,
	/// terra morta de Pedra Escura, lagos de gelo negro, florestas de árvores
	/// mortas, cemitérios com lápides e pilras, e túmulos gigantes selados com
	/// runas azuis. Chega-se a ele pelo item <c>PortalDeNiflvar</c> — e se sai
	/// dele pelo mesmo item (ou morrendo, como todos os mortos de Niflvar).
	/// Geração inteira em <see cref="NiflvarGenPass"/>. A classe existe para
	/// ter arquivo de mundo próprio: para regerar um mundo antigo, apague
	/// <c>Worlds\&lt;guid&gt;\EcosDoAbismo_NiflvarSubworld.*</c>.
	/// </summary>
	public class NiflvarSubworld : Subworld
	{
		/// <summary>Mesmo tamanho do Interlúnio: dimensão grande de verdade.</summary>
		public override int Width => 8400;
		public override int Height => 3150;

		/// <summary>O reino persiste entre visitas (mundo próprio por mundo principal).</summary>
		public override bool ShouldSave => true;

		public override List<GenPass> Tasks => new List<GenPass>() {
			new NiflvarGenPass()
		};

		// O progresso viaja com o jogador: chefes derrotados e o Hardmode valem nos dois mundos (as travas dos
		// minérios dependem deles). Ao voltar, o que foi conquistado em Niflvar soma no mundo principal.
		private static void Copiar() {
			SubworldSystem.CopyWorldData("eda_hrodvitnir", Systems.DownedBossSystem.downedHrodvitnir);
			SubworldSystem.CopyWorldData("eda_lich", Systems.DownedBossSystem.downedLichArcano);
			SubworldSystem.CopyWorldData("eda_gigante", Systems.DownedBossSystem.downedGiganteNordico);
			SubworldSystem.CopyWorldData("eda_hardmode", Main.hardMode);
		}
		private static void Somar() {
			Systems.DownedBossSystem.downedHrodvitnir |= SubworldSystem.ReadCopiedWorldData<bool>("eda_hrodvitnir");
			Systems.DownedBossSystem.downedLichArcano |= SubworldSystem.ReadCopiedWorldData<bool>("eda_lich");
			Systems.DownedBossSystem.downedGiganteNordico |= SubworldSystem.ReadCopiedWorldData<bool>("eda_gigante");
			Main.hardMode |= SubworldSystem.ReadCopiedWorldData<bool>("eda_hardmode");
		}
		public override void CopyMainWorldData() => Copiar();
		public override void ReadCopiedMainWorldData() => Somar();
		public override void CopySubworldData() => Copiar();
		public override void ReadCopiedSubworldData() => Somar();
	}

	/// <summary>
	/// GenPass único de Niflvar: planícies mortas sob névoa perpétua —
	/// relevo baixo e apagado, capa de neve sobre Pedra Escura, veios de gelo
	/// por toda parte, cemitérios, florestas de árvores mortas, pilras
	/// (túmulos gigantes selados com runas) e cavernas silenciosas.
	/// </summary>
	public class NiflvarGenPass : GenPass
	{
		public NiflvarGenPass() : base("Ecos do Abismo: Niflvar", 1f) {
		}

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "A névoa se abre... os mortos reconhecem você...";

			ushort contecao = (ushort)ModContent.TileType<PedraInterlunianaTile>();

			ushort neve = (ushort)ModContent.TileType<NeveNordicaTile>();
			ushort pedra = (ushort)ModContent.TileType<PedraNordicaTile>();
			ushort pedraEscura = (ushort)ModContent.TileType<PedraNordicaEscuraTile>();
			ushort gelo = (ushort)ModContent.TileType<GeloNordicoTile>();
			ushort madeira = (ushort)ModContent.TileType<MadeiraNordicaTile>();
			ushort tijolos = (ushort)ModContent.TileType<TijolosNordicosTile>();
			ushort runa = (ushort)ModContent.TileType<RunaAncestralPedraTile>();
			ushort runaAzul = (ushort)ModContent.TileType<RunaPedraAzulLuminosaTile>();
			ushort pedraRunica = (ushort)ModContent.TileType<PedraRunicaGeloLuminescenteTile>();
			ushort pilarGelo = (ushort)ModContent.TileType<PilarNordicoGeloTile>();
			ushort pilarPedra = (ushort)ModContent.TileType<PilarNordicoPedraGelidaTile>();

			int W = Main.maxTilesX;
			int H = Main.maxTilesY;

			// Contenção: casca não-minerável nas bordas; o topo fica aberto
			// (o céu de Niflvar é o teto da caverna do mundo).
			int side = 60;
			int shellTop = H - 60;
			int x0 = side + 20, x1 = W - side - 20;
			int deepY = H - 700;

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

			// ---------- 1) Relevo: planícies mortas, quase lisas ----------
			int[] surf = new int[W];
			double p1 = rand.NextDouble() * Math.PI * 2;
			double p2 = rand.NextDouble() * Math.PI * 2;
			double p3 = rand.NextDouble() * Math.PI * 2;
			int baseY = 420;
			int walk = 0;
			for (int x = 0; x < W; x++) {
				double h = baseY
					+ 34 * Math.Sin(x * 0.0045 + p1)
					+ 16 * Math.Sin(x * 0.016 + p2)
					+ 7 * Math.Sin(x * 0.05 + p3);
				walk += rand.Next(-1, 2);
				walk = Math.Clamp(walk, -14, 14);
				surf[x] = Math.Clamp((int)h + walk, 300, 580);
			}

			// Aterra o terreno numa janela: tira "buracos" e degraus para
			// estruturas (lápides, árvores) ficarem em pé.
			void Flatten(int cx, int half, ushort chao) {
				int s = surf[cx];
				for (int x = cx - half; x <= cx + half; x++) {
					if (x < x0 || x >= x1) continue;
					for (int y = s - 3; y < s; y++) Clear(x, y);
					for (int y = s; y <= s + 2; y++) Set(x, y, chao);
					surf[x] = s;
				}
			}

			// Faixas de "terra morta": trechos onde a neve não cobre e fica
			// só a Pedra Escura exposta (o estado dos mortos sem nome).
			bool[] morta = new bool[W];
			bool estado = rand.Next(2) == 0;
			int troca = rand.Next(30, 90);
			for (int x = 0; x < W; x++) {
				if (--troca <= 0) {
					estado = !estado;
					troca = rand.Next(30, 90);
				}
				morta[x] = estado;
			}

			// Preenche: casca de contenção nas bordas, ar no "céu" de névoa,
			// estratos no subsolo e paredes naturais atrás do terreno.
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
						tile.HasTile = false;
						tile.WallType = WallID.None;
						continue;
					}

					int d = y - surf[x];
					int capa = rand.Next(2, 6);

					ushort t;
					if (d <= capa) t = morta[x] ? pedraEscura : neve;
					else if (d <= capa + 14) t = pedraEscura;   // a terra dos mortos
					else if (y >= deepY) t = pedraEscura;
					else t = pedra;

					tile.TileType = t;
					tile.HasTile = true;
					tile.WallType = y < surf[x] + 26 ? WallID.SnowWallUnsafe : WallID.Stone;
				}

				progress.Set(x / (float)W * 0.45f);
			}

			// ---------- 2) Veios: gelo por toda parte + pedra rúnica rara ----------
			for (int k = 0; k < 1900; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 8, shellTop - 6);
				Blob(cx, cy, rand.Next(2, 9), gelo);
			}
			for (int k = 0; k < 700; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 8, shellTop - 6);
				Blob(cx, cy, rand.Next(2, 7), pedraEscura);
			}
			for (int k = 0; k < 350; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(deepY - 200, shellTop - 6);
				Blob(cx, cy, rand.Next(1, 5), pedraRunica);
			}
			progress.Set(0.55f);

			// ---------- 3) Cavernas: frias e silenciosas ----------
			for (int k = 0; k < 1700; k++) {
				int cx = rand.Next(x0, x1);
				int cy = rand.Next(surf[cx] + 10, shellTop - 4);
				CarveBlob(cx, cy, rand.Next(3, 11));
			}
			for (int k = 0; k < 45; k++) {
				int cx = rand.Next(x0 + 50, x1 - 50);
				int cy = rand.Next(deepY + 60, shellTop - 40);
				CarveBlob(cx, cy, rand.Next(13, 22));
			}
			progress.Set(0.66f);

			// ---------- 4) Lagos de gelo negro ----------
			for (int k = 0; k < 90; k++) {
				int cx = rand.Next(x0 + 30, x1 - 30);
				int w = rand.Next(10, 30);
				int fundo = 0;
				for (int x = cx; x < cx + w && x < x1; x++) fundo = Math.Max(fundo, surf[x]);
				for (int x = cx; x < cx + w && x < x1; x++) {
					for (int y = surf[x]; y <= fundo + rand.Next(2, 4); y++) Set(x, y, gelo);
					surf[x] = fundo + 1;
				}
			}
			progress.Set(0.70f);

			// ---------- 5) Cemitérios: lápides, pilras e cairns ----------
			// Lápide: laje vertical de Pedra Escura; 30% ganham runa azul.
			void Lapide(int x, int gy) {
				Flatten(x, 2, pedraEscura);
				int altura = rand.Next(2, 5);
				int largura = rand.Next(3) == 0 ? 2 : 1;
				for (int dy = 1; dy <= altura; dy++)
					for (int dx = 0; dx < largura; dx++)
						Set(x + dx, gy - dy, pedraEscura);
				if (rand.Next(10) < 3)
					Set(x + rand.Next(largura), gy - altura - 1, runaAzul);
			}

			// Pilar (cairn): monte de pedra baixo, amontoado pelo luto dos vivos.
			void Cairn(int x, int gy) {
				Flatten(x, 3, pedraEscura);
				int r = rand.Next(2, 4);
				for (int dy = 0; dy < r; dy++) {
					int larg = r - dy;
					for (int dx = -larg; dx <= larg; dx++) {
						if (rand.Next(8) == 0) continue; // pedras caídas
						Set(x + dx, gy - 1 - dy, pedraEscura);
					}
				}
			}

			// 12 cemitérios (clusters de 8-16 sepulturas) + 140 sepulturas soltas.
			for (int c = 0; c < 12; c++) {
				int cx = rand.Next(x0 + 60, x1 - 60);
				int n = rand.Next(8, 17);
				int px = cx - n * 2;
				for (int k = 0; k < n; k++) {
					px += rand.Next(2, 6);
					if (px >= x1 - 20) break;
					int gy = surf[px];
					if (rand.Next(2) == 0) Lapide(px, gy);
					else Cairn(px, gy);
				}
				// árvores mortas guardando o cemitério
				for (int t = 0; t < rand.Next(2, 5); t++) {
					int tx = cx + rand.Next(-30, 31);
					if (tx >= x0 && tx < x1) ArvoreMorta(tx, surf[tx]);
				}
				progress.Set(0.70f + (c + 1) / 12f * 0.08f);
			}
			for (int k = 0; k < 140; k++) {
				int px = rand.Next(x0 + 20, x1 - 20);
				int gy = surf[px];
				if (rand.Next(2) == 0) Lapide(px, gy);
				else Cairn(px, gy);
			}
			progress.Set(0.82f);

			// ---------- 6) Floresta morta: troncos nus, sem folhas ----------
			void ArvoreMorta(int x, int gy) {
				int h = rand.Next(6, 13);
				bool quebrada = rand.Next(3) == 0; // tronco partido no topo
				for (int y = gy - 1; y >= gy - h; y--) {
					if (rand.Next(9) == 0) continue; // tronco furado
					Set(x, y, madeira);
				}
				// 1-3 galhos curtos e tortos
				int galhos = quebrada ? rand.Next(1, 3) : rand.Next(1, 4);
				for (int g = 0; g < galhos; g++) {
					int gy2 = gy - rand.Next(2, h - 1);
					int dir = rand.Next(2) == 0 ? -1 : 1;
					Set(x + dir, gy2, madeira);
					if (rand.Next(2) == 0) Set(x + dir * 2, gy2 - 1, madeira);
				}
			}

			for (int k = 0; k < 420; k++) {
				int x = rand.Next(x0 + 10, x1 - 10);
				ArvoreMorta(x, surf[x]);
			}
			progress.Set(0.87f);

			// ---------- 7) Pilras: túmulos gigantes selados ----------
			for (int k = 0; k < 22; k++) {
				int cx = rand.Next(x0 + 70, x1 - 70);
				int r = rand.Next(8, 14);
				int gy = surf[cx];
				Flatten(cx, r + 3, pedraEscura);
				for (int dx = -r; dx <= r; dx++) {
					int altura = (int)Math.Sqrt(r * r - dx * dx) * 3 / 4;
					for (int dy = 0; dy < altura; dy++) {
						// borda irregular: a terra desmorona
						if (dy == altura - 1 && rand.Next(5) == 0) continue;
						Set(cx + dx, gy - 1 - dy, pedraEscura);
					}
				}
				// câmara selada no coração da pilra
				int cw = r / 2;
				for (int dx = -cw; dx <= cw; dx++) {
					for (int dy = -1; dy <= 2; dy++) {
						Clear(cx + dx, gy - 2 - dy);
					}
				}
				for (int dx = -cw; dx <= cw; dx++) Set(cx + dx, gy + 1, gelo);
				Set(cx, gy - 4, runaAzul);
				if (rand.Next(2) == 0) {
					int px = cx + (rand.Next(2) == 0 ? -cw + 1 : cw - 1);
					WorldGen.PlaceObject(px, gy - 2, pilarPedra, true);
				}
				progress.Set(0.87f + (k + 1) / 22f * 0.05f);
			}

			// ---------- 8) Ruínas de pedra: o que restou dos vivos ----------
			for (int k = 0; k < 9; k++) {
				int cx = rand.Next(x0 + 40, x1 - 40);
				int colunas = rand.Next(2, 5);
				for (int c = 0; c < colunas; c++) {
					int x = cx + c * rand.Next(4, 9);
					if (x >= x1 - 20) break;
					int altura = rand.Next(3, 8);
					Flatten(x, 1, pedraEscura);
					for (int y = surf[x] - 1; y > surf[x] - 1 - altura; y--) {
						if (rand.Next(4) == 0) continue; // tijolo caído
						Set(x, y, tijolos);
					}
				}
				progress.Set(0.92f + (k + 1) / 9f * 0.02f);
			}

			// ---------- 9) Decoração das cavernas ----------
			for (int k = 0; k < 1200; k++) {
				int x = rand.Next(x0, x1);
				int y = rand.Next(surf[x] + 12, shellTop - 4);
				if (Main.tile[x, y].HasTile) continue;

				if (WorldGen.SolidTile(x, y - 1)) {
					int len = rand.Next(1, 4);
					for (int dy = 0; dy < len && !Main.tile[x, y + dy].HasTile; dy++) {
						Set(x, y + dy, gelo);
					}
				}
				else if (WorldGen.SolidTile(x, y + 1)) {
					int len = rand.Next(1, 4);
					for (int dy = 0; dy < len && !Main.tile[x, y - dy].HasTile; dy++) {
						Set(x, y - dy, gelo);
					}
				}
			}
			for (int k = 0; k < 280; k++) {
				int x = rand.Next(x0, x1);
				int y = rand.Next(surf[x] + 12, shellTop - 4);
				Tile t = Main.tile[x, y];
				if (!t.HasTile && WorldGen.SolidTile(x, y + 1)) {
					Set(x, y, rand.Next(4) == 0 ? runa : runaAzul);
				}
			}
			for (int k = 0; k < 160; k++) {
				int x = rand.Next(x0, x1);
				int y = rand.Next(surf[x] + 12, shellTop - 4);
				if (WorldGen.SolidTile(x, y + 1) && !Main.tile[x, y].HasTile) {
					WorldGen.PlaceObject(x, y, pilarGelo, true);
				}
			}
			progress.Set(0.95f);

			// ---------- 10) Spawn: clareira no centro, onde a névoa é mais fina ----------
			int centro = W / 2;
			Flatten(centro, 7, neve);
			Main.spawnTileX = centro;
			Main.spawnTileY = surf[centro] - 3;

			// ---------- 11) Passe final de molduras ----------
			// Framing vanilla (WorldGen.TileFrame funciona durante a geração):
			// o próprio jogo decide moldura/merge a partir das tabelas
			// tileMerge/tileMergeDirt registradas pelo NordicMergeSystem.
			for (int x = x0; x < x1; x++) {
				for (int y = 0; y < H; y++) {
					Tile t = Main.tile[x, y];
					if (!t.HasTile) continue;

					if (t.TileType == contecao) continue;

					switch (t.TileType) {
						case var _ when t.TileType == neve || t.TileType == pedra
							|| t.TileType == pedraEscura || t.TileType == gelo
							|| t.TileType == madeira || t.TileType == tijolos
							|| t.TileType == runaAzul || t.TileType == pedraRunica:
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