using System;
using System.Collections.Generic;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Sistema de geracao de mundo do mod. Insere os GenPasses do Jardim
	/// Adormecido (early-game) e do Abismo (deep) na cadeia de geracao vanilla,
	/// logo apos "Shinies", quando os minérios ja existem.
	/// </summary>
	public class AbyssWorldSystem : ModSystem
	{
		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			int shiniesIndex = tasks.FindIndex(genPass => genPass.Name.Equals("Shinies"));
			if (shiniesIndex != -1) {
				// Jardim primeiro (regiao superficial); Abismo depois (profundas);
				// Chegada por fim (cicatriz que só desperta pós-Colosso).
				// O Interlúnio não é mais bolsão: virou dimensão própria
				// (SubworldLibrary — ver Content/Subworlds/InterlunioSubworld.cs).
				tasks.Insert(shiniesIndex + 1, new GardenGenPass());
				tasks.Insert(shiniesIndex + 2, new AbyssGenPass());
				tasks.Insert(shiniesIndex + 3, new ChegadaGenPass());
				tasks.Insert(shiniesIndex + 4, new BudaGenPass());
			}
		}
	}

	/// <summary>
	/// GenPass do Jardim Adormecido: planta 2-4 manchas de Vidro Vivo na faixa
	/// subterranea inicial (logo abaixo da superficie), com Musgo Ressonante
	/// brotando sobre o vidro. O bioma early-game do mod.
	/// </summary>
	public class GardenGenPass : GenPass
	{
		public GardenGenPass() : base("Ecos do Abismo: Jardim Adormecido", 121.7f) {
		}

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "Um jardim sonha sob a terra...";

			ushort vidro = (ushort)ModContent.TileType<VidroVivoTile>();
			ushort musgo = (ushort)ModContent.TileType<MusgoRessonanteTile>();

			int patches = WorldGen.genRand.Next(Tunables.GardenPatchCountMin, Tunables.GardenPatchCountMax + 1);
			int done = 0;

			for (int p = 0; p < patches; p++) {
				// Centro na faixa early-game: abaixo da superficie, antes da rocha funda.
				int cx = WorldGen.genRand.Next(80, Main.maxTilesX - 80);
				int cy = WorldGen.genRand.Next((int)Main.worldSurface + 30, (int)(Main.worldSurface + (Main.rockLayer - Main.worldSurface) * 0.75f));
				int rx = WorldGen.genRand.Next(28, 44);
				int ry = WorldGen.genRand.Next(14, 22);

				for (int x = cx - rx; x <= cx + rx; x++) {
					if (x < 10 || x >= Main.maxTilesX - 10)
						continue;

					for (int y = cy - ry; y <= cy + ry; y++) {
						if (y < 10 || y >= Main.maxTilesY - 10)
							continue;

						float nx = (x - cx) / (float)rx;
						float ny = (y - cy) / (float)ry;
						float dist = nx * nx + ny * ny;
						if (dist > 1f)
							continue;

						// Nucleo denso, bordas rotas: textura organica em vez de elipse pura.
						float density = 1f - dist;
						if (WorldGen.genRand.NextFloat() > density * 1.35f)
							continue;

						Tile tile = Main.tile[x, y];
						if (!tile.HasTile || !Main.tileSolid[tile.TileType] || tile.TileType == vidro)
							continue;

						// Nao invade minérios raros nem o Santuario.
						if (!WorldGen.InWorld(x, y, 10))
							continue;

						tile.TileType = vidro;

						// Musgo brota onde ha teto aberto sobre o vidro.
						if (WorldGen.genRand.NextFloat() < 0.05f && !Main.tile[x, y - 1].HasTile) {
							WorldGen.PlaceTile(x, y - 1, musgo, true, true);
						}
					}
				}

				done++;
				progress.Set(done / (float)patches);
			}
		}
	}

	/// <summary>
	/// GenPass que escava o Abismo: uma regiao subterranea profunda composta por
	/// Pedra Abissal, Cristais do Vazio e o Santuario Esquecido.
	/// Estrutura em tres camadas (silencio -> sonhador -> nucleo), com paredes
	/// proprias e a Garganta: um poco de descida que desemboca no Santuario.
	/// </summary>
	public class AbyssGenPass : GenPass
	{
		public AbyssGenPass() : base("Ecos do Abismo: Abismo", 237.429f) {
		}

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "Sussurros ecoam nas profundezas...";

			// A regiao do Abismo fica entre as cavernas normais e o submundo.
			int minY = (int)(Main.maxTilesY * 0.70f);
			int maxY = Main.maxTilesY - 260;
			int centerX = Main.maxTilesX / 2 + WorldGen.genRand.Next(-Main.maxTilesX / 12, Main.maxTilesX / 12);
			int halfWidth = Main.maxTilesX / 7;

			ushort pedra = (ushort)ModContent.TileType<PedraAbissalTile>();
			ushort cristal = (ushort)ModContent.TileType<CristalDoVazioTile>();
			ushort wall = (ushort)ModContent.WallType<PedraAbissalWall>();

			int total = (halfWidth * 2 + 1) * (maxY - minY);

			for (int x = centerX - halfWidth; x <= centerX + halfWidth; x++) {
				float nx = (x - centerX) / (float)halfWidth; // -1 .. 1
				float edge = 1f - nx * nx; // 0 nas bordas, 1 no centro

				for (int y = minY; y < maxY; y++) {
					float ny = (y - minY) / (float)(maxY - minY); // 0 .. 1

					Tile tile = Main.tile[x, y];

					// Parede propria em toda a regiao (inclusive salas escavadas).
					tile.WallType = wall;

					if (!tile.HasTile || !Main.tileSolid[tile.TileType])
						continue;

					// Perfil suave: mais denso no centro da regiao, esparso nas bordas.
					float density = edge * (0.55f + 0.45f * (float)Math.Sin(ny * Math.PI)) * 0.95f;

					if (WorldGen.genRand.NextFloat() < density) {
						tile.TileType = pedra;
						// Estratificacao: cristais ficam mais frequentes com a
						// profundidade (Silencio -> Sonhador -> Nucleo).
						float cristalChance = 0.004f + 0.014f * ny;
						if (WorldGen.genRand.NextFloat() < cristalChance)
							tile.TileType = cristal;
					}
				}

				progress.Set((x - (centerX - halfWidth)) * (float)(maxY - minY) / total);
			}

			CarveThroat(centerX, minY, maxY, pedra, cristal, wall);
			BuildSanctuary(centerX, minY + (maxY - minY) / 2, pedra, cristal);
		}

		/// <summary>
		/// A Garganta: poco vertical de descida que liga as cavernas superiores
		/// ao coracao do Abismo, desembocando sobre o Santuario. Degraus de
		/// cristal em zigue-zague controlam a queda.
		/// </summary>
		private void CarveThroat(int cx, int minY, int maxY, ushort pedra, ushort cristal, ushort wall) {
			int top = minY - 90; // abre na camada de cavernas acima do bioma
			int bottom = minY + (maxY - minY) / 2 - 10; // desemboca no teto do Santuario

			for (int y = top; y <= bottom; y++) {
				// Largura ondulante (quase engolindo o que passa).
				int halfW = 3 + (int)(1.5f * Math.Sin(y * 0.07f) + 1.5f * Math.Sin(y * 0.013f));

				for (int x = cx - halfW; x <= cx + halfW; x++) {
					Tile tile = Main.tile[x, y];
					tile.HasTile = false;
					tile.WallType = wall; // poço cercado pela parede do bioma
				}

				// Degraus de cristal a cada 16 tiles, alternando os lados.
				if ((y - top) % 16 == 0) {
					bool side = ((y - top) / 16) % 2 == 0;
					int start = side ? cx - halfW : cx + 1;
					for (int x = start; x < start + Math.Max(3, halfW); x++) {
						Tile tile = Main.tile[x, y];
						tile.HasTile = true;
						tile.TileType = cristal;
					}
				}
			}
		}

		/// <summary>
		/// Constrói o Santuario Esquecido: uma camara de pedra abissal no coracao
		/// da regiao, com a Estatua Quebrada que inicia a historia do mod.
		/// </summary>
		private void BuildSanctuary(int cx, int cy, ushort pedra, ushort cristal) {
			int halfW = 14;
			int halfH = 7;

			ushort wall = (ushort)ModContent.WallType<PedraAbissalWall>();

			for (int x = cx - halfW; x <= cx + halfW; x++) {
				for (int y = cy - halfH; y <= cy + halfH; y++) {
					bool border = x == cx - halfW || x == cx + halfW || y == cy - halfH || y == cy + halfH;
					Tile tile = Main.tile[x, y];
					if (border) {
						tile.HasTile = true;
						tile.TileType = pedra;
					}
					else {
						tile.ClearTile();
						tile.WallType = wall;
					}
				}
			}

			// Cristais nos cantos para iluminar a camara.
			for (int i = 0; i < 6; i++) {
				int x = WorldGen.genRand.Next(cx - halfW + 2, cx + halfW - 2);
				int y = cy - halfH + 1;
				Tile tile = Main.tile[x, y];
				tile.HasTile = true;
				tile.TileType = cristal;
			}

			// A Estatua Quebrada no centro, apoiada no piso.
			WorldGen.PlaceTile(cx, cy + halfH - 1, ModContent.TileType<EstatuaQuebradaTile>(), true, true);

			// A Fenda de Ressonância do Santuário — primeira porta para o
			// Interlúnio, a dois passos da Estátua.
			WorldGen.PlaceObject(cx - 8, cy + halfH - 2, ModContent.TileType<FendaDeRessonanciaTile>(), true);
		}
	}

	/// <summary>
	/// GenPass da Cicatriz da Chegada: converte uma faixa determinística do
	/// subterrâneo médio em Pedra Da Chegada com cristais. O terreno existe
	/// desde a criação do mundo, mas o bioma só acorda quando o Colosso cai
	/// (DownedBossSystem.downedColosso) — antes disso é fundura normal.
	/// </summary>
	public class ChegadaGenPass : GenPass
	{
		public ChegadaGenPass() : base("Ecos do Abismo: A Chegada", 88.7f) {
		}

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "Algo chegou sob as funduras...";

			ushort chegada = (ushort)ModContent.TileType<PedraDaChegadaTile>();
			ushort cristal = (ushort)ModContent.TileType<CristalDaChegadaTile>();
			ushort wall = (ushort)ModContent.WallType<PedraAbissalWall>();

			Rectangle scar = ChegadaLocation.ScarRect;
			float midX = scar.X + scar.Width / 2f;
			float midY = scar.Y + scar.Height / 2f;
			float radiusX = scar.Width * 0.5f;
			float radiusY = scar.Height * 0.5f;

			for (int x = scar.X; x < scar.Right; x++) {
				for (int y = scar.Y; y < scar.Bottom; y++) {
					// Elipse com borda rasgada: 1.0 no centro, sangrando para fora.
					float ny = (y - midY) / radiusY;
					float nx = (x - midX) / radiusX;
					float dist = nx * nx + ny * ny;
					float density = 1.35f - dist * 3f;

					if (density <= Tunables.ChegadaEdgeDensity && WorldGen.genRand.NextBool(2))
						continue;

					Tile tile = Main.tile[x, y];

					// Converte a parede junto — a cicatriz tem atmosfera própria.
					tile.WallType = wall;

					if (tile.HasTile && tile.TileType == Terraria.ID.TileID.Stone) {
						tile.TileType = chegada;
					}
					else if (
						!tile.HasTile && WorldGen.genRand.NextFloat() < Tunables.ChegadaCrystalChance) {
						WorldGen.PlaceTile(x, y, cristal, true, true);
					}

					progress.Set((x - scar.X) / (float)scar.Width);
				}
			}
		}
	}

	/// <summary>
	/// GenPass do Jardim Celestial: sela um bolsão no alto do céu com Pedra
	/// Interluniana, abre o interior e suspende ilhas de Pedra Celestial com
	/// veios de Minério Celestial, Blocos da Iluminação, cristais e lótus.
	/// O Portal de volta fica no centro do piso principal. A entrada é o
	/// Portal Celestial (fundido com os espólios do Buda) — colocado pelo
	/// próprio jogador.
	/// </summary>
	public class BudaGenPass : GenPass
	{
		public BudaGenPass() : base("Ecos do Abismo: Jardim Celestial", 88.6f) {
		}

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "Um santuário sonha no alto do céu...";
			BuildPocket(f => progress.Set(f));
		}

		/// <summary>
		/// Garante que o santuário existe — mundos gerados antes do bioma não
		/// têm o bolsão; o Portal o constrói sob demanda no primeiro uso.
		/// </summary>
		public static void EnsurePocket() {
			if (BudaLocation.IsGenerated())
				return;
			BuildPocket(null);
		}

		/// <summary>Constrói o bolsão celestial inteiro (casca, interior, ilhas, portais).</summary>
		public static void BuildPocket(Action<float> setProgress) {

			ushort contencao = (ushort)ModContent.TileType<PedraInterlunianaTile>();
			ushort pedra = (ushort)ModContent.TileType<PedraCelestialTile>();
			ushort minerio = (ushort)ModContent.TileType<MinerioCelestialTile>();
			ushort bloco = (ushort)ModContent.TileType<BlocoDaIluminacaoTile>();
			ushort cristal = (ushort)ModContent.TileType<CristalCelestialTile>();
			ushort flor = (ushort)ModContent.TileType<FlorDeLotosTile>();
			ushort portal = (ushort)ModContent.TileType<PortalCelestialTile>();

			Rectangle shell = BudaLocation.ShellRect;
			Rectangle interior = BudaLocation.InterorRect;

			// 1) Casca de contenção: a dimensão selada, suspensa no céu.
			for (int x = shell.X; x < shell.Right; x++) {
				for (int y = shell.Y; y < shell.Bottom; y++) {
					if (interior.Contains(x, y))
						continue;

					Tile tile = Main.tile[x, y];
					tile.LiquidAmount = 0;
					tile.TileType = contencao;
					tile.HasTile = true;
				}

				setProgress?.Invoke((x - shell.X) / (float)shell.Width * 0.4f);
			}

			// 2) Interior: céu aberto — o santuário respira altura.
			for (int x = interior.X; x < interior.Right; x++) {
				for (int y = interior.Y; y < interior.Bottom; y++) {
					Tile tile = Main.tile[x, y];
					tile.HasTile = false;
					tile.LiquidAmount = 0;
				}
			}

			// 3) O santuário, desenhado à mão: leiaute fixo e simétrico —
			//    piso em faixas com mandala gravada, colunas do templo,
			//    altar central escalonado com o Portal no topo e três
			//    jardins suspensos. Nada é aleatório: o santuário nasce
			//    igual (e bonito) em qualquer mundo.
			StampSanctuary(interior, pedra, minerio, bloco, cristal, flor, portal, setProgress);

			// 6) A porta de entrada: um Portal Celestial plantado no mundo,
			//    em solo plano perto do spawn.
			EnsureEntryPortal();
		}

		/// <summary>
		/// Garante um Portal de entrada perto do spawn — mundos antigos
		/// inclusive: o primeiro uso de qualquer Portal o planta lá.
		/// </summary>
		public static void EnsureEntryPortal() {
			ushort portal = (ushort)ModContent.TileType<PortalCelestialTile>();

			// Já existe um portal na região do spawn?
			int start = System.Math.Max(10, (int)Main.worldSurface - 30);
			for (int dx = 8; dx < 80; dx++) {
				foreach (int dir in new[] { 1, -1 }) {
					int x = Main.spawnTileX + dir * dx;
					if (x < 40 || x >= Main.maxTilesX - 40)
						continue;

					for (int y = start; y < start + 100; y++) {
						Tile tile = Main.tile[x, y];
						if (tile.HasTile && tile.TileType == portal)
							return; // a porta de entrada já está de pé
					}
				}
			}

			PlaceEntryPortal(portal);
		}

		/// <summary>Procura chão plano perto do spawn e fixa o Portal de entrada.</summary>
		private static void PlaceEntryPortal(ushort portal) {
			for (int dx = 12; dx < 80; dx += 4) {
				foreach (int dir in new[] { 1, -1 }) {
					int x = Main.spawnTileX + dir * dx;
					if (x < 40 || x >= Main.maxTilesX - 40)
						continue;

					int surfaceY = FindFlatGround(x);
					if (surfaceY == -1)
						continue;

					// Limpa vegetação no vão 2x3 acima do chão — plantas e
					// mudas do Terraria bloqueiam a âncora do portal.
					for (int ox = 0; ox < 2; ox++) {
						for (int oy = 1; oy <= 3; oy++) {
							Tile plant = Main.tile[x + ox, surfaceY - oy];
							if (plant.HasTile && !Main.tileSolid[plant.TileType])
								WorldGen.KillTile(x + ox, surfaceY - oy);
						}
					}

					// Duas tentativas de altura: exatamente sobre o chão ou
					// uma linha acima (PlaceObject valida a âncora sozinho).
					if (WorldGen.PlaceObject(x, surfaceY, portal, true)
						|| WorldGen.PlaceObject(x, surfaceY - 1, portal, true))
						return;
				}
			}
		}

		/// <summary>Primeira linha de chão sólido (2 colunas de largura, 2 de profundidade) a partir de x.</summary>
		private static int FindFlatGround(int x) {
			int start = System.Math.Max(10, (int)Main.worldSurface - 20);
			for (int y = start; y < start + 80; y++) {
				// Chão de verdade: 2 colunas x 2 linhas de sólido.
				if (!IsSolid(x, y) || !IsSolid(x + 1, y) || !IsSolid(x, y + 1) || !IsSolid(x + 1, y + 1))
					continue;

				// E o vão acima livre de blocos sólidos (plantas são limpas depois).
				Tile aUp = Main.tile[x, y - 2];
				Tile bUp = Main.tile[x + 1, y - 2];
				Tile aUp2 = Main.tile[x, y - 3];
				Tile bUp2 = Main.tile[x + 1, y - 3];
				if (!IsSolid(x, y - 2) && !IsSolid(x + 1, y - 2) && !IsSolid(x, y - 3) && !IsSolid(x + 1, y - 3)
					&& !aUp.HasTile && !bUp.HasTile && !aUp2.HasTile && !bUp2.HasTile)
					return y;
			}
			return -1;
		}

		private static bool IsSolid(int x, int y) {
			Tile tile = Main.tile[x, y];
			return tile.HasTile && Main.tileSolid[tile.TileType];
		}

		/// <summary>
		/// Desenha o santuário inteiro com leiaute fixo — nada aleatório.
		/// Piso em faixas com mandala de luz gravada, colunas do templo,
		/// altar central com o Portal no topo e jardins suspensos com
		/// lótus e cristais.
		/// </summary>
		private static void StampSanctuary(Rectangle interior, ushort pedra, ushort minerio, ushort bloco,
			ushort cristal, ushort flor, ushort portal, Action<float> setProgress) {

			int left = interior.X + 6;
			int right = interior.Right - 6;
			int floorTop = interior.Bottom - 6;
			int centerX = BudaLocation.Center.X;

			// Piso em faixas: pedra, filete de luz, pedra, veios de ouro.
			for (int x = left; x < right; x++) {
				for (int y = floorTop; y < interior.Bottom; y++) {
					int depth = y - floorTop;
					ushort type = pedra;
					if (depth == 1)
						type = (x % 2 == 0) ? bloco : pedra;
					else if (depth == 3 && x % 7 == 0)
						type = minerio;
					else if (depth >= 4 && (x + y) % 11 == 0)
						type = minerio;

					Tile tile = Main.tile[x, y];
					tile.TileType = type;
					tile.HasTile = true;
				}

				setProgress?.Invoke((x - left) / (float)(right - left) * 0.55f);
			}

			// Mandala central gravada no piso: um anel achatado de luz.
			for (int x = left; x < right; x++) {
				for (int y = floorTop; y < interior.Bottom; y++) {
					int dx = x - centerX;
					int dy = (y - floorTop) * 2 - 5;
					int d2 = dx * dx + dy * dy;

					if (d2 >= 49 && d2 <= 110 && (dx + dy) % 2 == 0)
						Main.tile[x, y].TileType = bloco;
				}
			}

			// Colunas do templo, sustentando o céu do santuário.
			for (int x = left + 10; x < right - 12; x += 18) {
				if (System.Math.Abs(x - centerX) < 12)
					continue; // o altar ocupa o centro

				for (int y = floorTop - 14; y < floorTop; y++) {
					int rise = floorTop - y;
					ushort type = rise < 2 ? bloco : (rise > 6 && rise < 9 ? minerio : pedra);

					Tile a = Main.tile[x, y];
					Tile b = Main.tile[x + 1, y];
					a.TileType = type; a.HasTile = true;
					b.TileType = type; b.HasTile = true;
				}
			}

			// Altar central: pirâmide escalonada com topo luminoso — e o
			// Portal de volta ao mundo ancorado nele.
			StampSlab(centerX - 6, floorTop - 1, 13, 1, pedra);
			StampSlab(centerX - 4, floorTop - 2, 9, 1, pedra);
			StampSlab(centerX - 2, floorTop - 3, 5, 1, bloco);
			WorldGen.PlaceObject(centerX, floorTop - 3, portal, true);

			// Jardins suspensos: esquerda com lótus, direita com cristais
			// e, no alto sobre o altar, a plataforma-mandala.
			StampHangingIsland(interior.X + interior.Width / 4, floorTop - 24, 8, pedra, bloco, flor, false);
			StampHangingIsland(interior.X + interior.Width * 3 / 4, floorTop - 32, 7, pedra, bloco, cristal, false);
			StampHangingIsland(centerX, floorTop - 54, 6, pedra, bloco, cristal, true);

			setProgress?.Invoke(1f);
		}

		/// <summary>Preenche um retângulo de blocos com o tipo dado.</summary>
		private static void StampSlab(int x, int y, int width, int height, ushort type) {
			for (int ix = x; ix < x + width; ix++) {
				for (int iy = y; iy < y + height; iy++) {
					Tile tile = Main.tile[ix, iy];
					tile.TileType = type;
					tile.HasTile = true;
				}
			}
		}

		/// <summary>
		/// Jardim suspenso: plataforma reta de duas linhas (com topo em
		/// mandala opcional), afunilamento pendente nas pontas e decoração
		/// fixa de lótus ou cristais a cada quatro blocos.
		/// </summary>
		private static void StampHangingIsland(int cx, int topRow, int halfWidth, ushort pedra, ushort bloco, ushort decor, bool mandalaTop) {
			for (int dx = -halfWidth; dx <= halfWidth; dx++) {
				int x = cx + dx;

				// Corpo da plataforma, com topo luminoso quando pedido.
				StampSlab(x, topRow, 1, 2, pedra);
				if (mandalaTop && dx % 2 == 0)
					Main.tile[x, topRow].TileType = bloco;

				// Afunilamento pendente nas pontas da ilha.
				int edge = halfWidth - System.Math.Abs(dx);
				int drop = System.Math.Min(3, edge / 3 + 1);
				for (int dy = 0; dy < drop; dy++)
					StampSlab(x, topRow + 2 + dy, 1, 1, pedra);

				// Decoração determinística: um broto a cada quatro blocos.
				if (dx != 0 && System.Math.Abs(dx) % 4 == 2)
					WorldGen.PlaceTile(x, topRow - 1, decor, true, true);
			}
		}

	}
}