using System;
using System.Collections.Generic;
using EcosDoAbismo.Content.Tiles.Arena;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace EcosDoAbismo.Content.Subworlds
{
	/// <summary>
	/// Arena Rúnica sob a Aurora Boreal: a dimensão onde Odin, o Pai de Todos, espera. A arena é a pintura do João
	/// (ArenaRunica.png) desenhada no mundo, atrás do jogador, ampliada para cobrir tudo o que a câmera alcança. Sob
	/// a ponte, as plataformas flutuantes, as sacadas e as torres pintadas há blocos invisíveis (sólidos ou
	/// plataformas), então se luta em cima da imagem. Entra-se e sai-se pela Runa de Bifröst.
	/// </summary>
	public class ArenaRunicaSubworld : Subworld
	{
		// A pintura (ampliada 2,33x = 3896 x 2192 px) fica entre as linhas 110 e 247: toda acima da superfície
		// (luz do céu, gravidade normal, longe da camada do Submundo, que começa em Height - 200). A câmera é presa
		// dentro dela (ArenaRunicaSystem.ModifyScreenPosition).
		public override int Width => 320;
		public override int Height => 470;
		public override bool ShouldSave => false;
		public override bool NoPlayerSaving => false;

		/// <summary>Escala da pintura no mundo e onde fica o canto de cima à esquerda dela (em pixels do mundo).</summary>
		public const float Escala = 2.33f;
		public static readonly Vector2 Origem = new(604f, 1760f);
		public static Vector2 Tamanho => new Vector2(LarguraImagem, AlturaImagem) * Escala;
		public const int LarguraImagem = 1672, AlturaImagem = 941;

		/// <summary>Ponto da pintura (em pixels da imagem) → posição no mundo.</summary>
		public static Vector2 Mundo(float ix, float iy) => Origem + new Vector2(ix, iy) * Escala;

		/// <summary>Onde o Odin aparece: no ar, sobre o meio da ponte.</summary>
		public static Vector2 CentroDaLuta => Mundo(836, 540);

		public override List<GenPass> Tasks => new() { new ArenaRunicaGenPass() };

		// O progresso viaja nos dois sentidos: o que libera a luta vem do mundo principal; a vitória volta para ele.
		private static void Copiar() {
			SubworldSystem.CopyWorldData("eda_odin", Systems.DownedBossSystem.downedOdin);
			SubworldSystem.CopyWorldData("eda_gigante", Systems.DownedBossSystem.downedGiganteNordico);
			SubworldSystem.CopyWorldData("eda_golem", NPC.downedGolemBoss);
			SubworldSystem.CopyWorldData("eda_hardmode", Main.hardMode);
		}
		private static void Somar() {
			Systems.DownedBossSystem.downedOdin |= SubworldSystem.ReadCopiedWorldData<bool>("eda_odin");
			Systems.DownedBossSystem.downedGiganteNordico |= SubworldSystem.ReadCopiedWorldData<bool>("eda_gigante");
			NPC.downedGolemBoss |= SubworldSystem.ReadCopiedWorldData<bool>("eda_golem");
			Main.hardMode |= SubworldSystem.ReadCopiedWorldData<bool>("eda_hardmode");
		}
		public override void CopyMainWorldData() => Copiar();
		public override void ReadCopiedMainWorldData() => Somar();
		public override void CopySubworldData() => Copiar();
		public override void ReadCopiedSubworldData() => Somar();

		public override void OnEnter() {
			Main.dayTime = false;
			Main.time = 16200;
		}
	}

	/// <summary>Coloca os blocos invisíveis sob cada parte pintada em que se pisa.</summary>
	public class ArenaRunicaGenPass : GenPass
	{
		public ArenaRunicaGenPass() : base("Ecos do Abismo: Arena Rúnica", 1f) { }

		// retângulos sólidos (x0, y-do-topo, x1, y-de-baixo) em pixels da imagem
		private static readonly int[,] Solidos = {
			{ 0, 278, 75, 941 },      // torrezinha da esquerda (braseiro do alto)
			{ 75, 335, 190, 941 },    // piso da estátua da esquerda
			{ 190, 357, 262, 941 },   // corpo da torre da esquerda
			{ 262, 357, 300, 430 },   // parte dos estandartes
			{ 262, 695, 330, 941 },   // degrau ao pé da torre, no nível da ponte
			{ 330, 697, 1342, 757 },  // a ponte
			{ 1342, 690, 1410, 941 }, // degrau ao pé da torre da direita
			{ 1372, 357, 1410, 430 },
			{ 1410, 357, 1482, 941 }, // corpo da torre da direita
			{ 1482, 335, 1597, 941 }, // piso da estátua da direita
			{ 1597, 278, 1672, 941 }, // torrezinha da direita
			{ 300, 928, 1372, 941 },  // fundo do vale, sob a ponte
		};
		// plataformas (x0, y, x1)
		private static readonly int[,] Plataformas = {
			{ 300, 354, 368 },   // sacada da esquerda (braseiro)
			{ 1304, 354, 1372 }, // sacada da direita
			{ 355, 487, 615 },   // plataforma flutuante da esquerda
			{ 1057, 487, 1317 }, // plataforma flutuante da direita
			{ 640, 344, 1035 },  // plataforma flutuante do alto (altar)
		};

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "A aurora se abre sobre a ponte de Odin...";
			int W = Main.maxTilesX, H = Main.maxTilesY;
			Main.worldSurface = 260;
			Main.rockLayer = 265;
			ushort solido = (ushort)ModContent.TileType<ColisaoDaArena>();
			ushort plataforma = (ushort)ModContent.TileType<PlataformaDaArena>();

			for (int x = 0; x < W; x++)
				for (int y = 0; y < H; y++) { Tile t = Main.tile[x, y]; t.ClearEverything(); }

			void Bloco(int tx, int ty, ushort tipo) {
				if (tx < 0 || ty < 0 || tx >= W || ty >= H) return;
				Tile t = Main.tile[tx, ty];
				t.TileType = tipo; t.HasTile = true; t.Slope = SlopeType.Solid; t.IsHalfBlock = false;
			}
			int TX(float ix) => (int)Math.Floor(ArenaRunicaSubworld.Mundo(ix, 0).X / 16f);
			int TY(float iy) => (int)Math.Round(ArenaRunicaSubworld.Mundo(0, iy).Y / 16f);

			for (int r = 0; r < Solidos.GetLength(0); r++) {
				int x0 = Math.Max(0, TX(Solidos[r, 0])), x1 = Math.Min(W - 1, TX(Solidos[r, 2]));
				int y0 = TY(Solidos[r, 1]), y1 = Math.Min(H - 1, TY(Solidos[r, 3]));
				if (Solidos[r, 0] == 0) x0 = 0;
				if (Solidos[r, 2] == ArenaRunicaSubworld.LarguraImagem) x1 = W - 1;
				for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) Bloco(x, y, solido);
			}
			for (int r = 0; r < Plataformas.GetLength(0); r++) {
				int x0 = TX(Plataformas[r, 0]), x1 = TX(Plataformas[r, 2]), y = TY(Plataformas[r, 1]);
				for (int x = x0; x <= x1; x++) Bloco(x, y, plataforma);
			}
			// teto invisível no alto da pintura e tudo fechado abaixo dela
			int teto = TY(0) - 1, chao = TY(ArenaRunicaSubworld.AlturaImagem);
			for (int x = 0; x < W; x++) {
				for (int y = teto - 3; y <= teto; y++) Bloco(x, y, solido);
				for (int y = chao; y < H; y++) Bloco(x, y, solido);
			}
			// laterais fechadas além da pintura
			for (int y = teto; y < chao; y++) {
				for (int x = 0; x <= TX(0); x++) Bloco(x, y, solido);
				for (int x = TX(ArenaRunicaSubworld.LarguraImagem); x < W; x++) Bloco(x, y, solido);
			}

			// nasce na ponte, à esquerda do emblema
			Vector2 nasce = ArenaRunicaSubworld.Mundo(520, 697);
			Main.spawnTileX = (int)(nasce.X / 16f);
			Main.spawnTileY = TY(697) - 1;
		}
	}
}
