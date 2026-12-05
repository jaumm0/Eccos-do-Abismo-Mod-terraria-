using System.Collections.Generic;
using EcosDoAbismo.Content.Tiles;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace EcosDoAbismo.Content.Subworlds
{
	/// <summary>
	/// O Interlúnio como dimensão real (SubworldLibrary): um mundo separado —
	/// o "entre-lugar" fora do mapa, onde A Quietude não alcança. Chega-se a
	/// ele somente pelas Fendas (<see cref="FendaDeRessonanciaTile"/>) e a
	/// única saída é a Fenda plantada no centro da sala.
	/// A sala inteira é gerada por <see cref="InterlunioRoomGenPass"/>: casca
	/// de Pedra Interluniana (não-minerável), interior oco com paredes do
	/// Vazio ao fundo, piso de Vidro Vivo e a flora ressonante do bolsão.
	/// </summary>
	public class InterlunioSubworld : Subworld
	{
		/// <summary>
		/// Mesmo tamanho de um mundo vanilla "large": dimensão grande de
		/// verdade, com casca de sobra para expansões futuras (cavernas,
		/// ruínas, poços...).
		/// </summary>
		public override int Width => 8400;
		public override int Height => 3150;

		/// <summary>
		/// O hub persiste entre visitas (mundo próprio por mundo principal) —
		/// construções do jogador, baús e ajustes sobrevivem à saída.
		/// </summary>
		public override bool ShouldSave => true;

		public override List<GenPass> Tasks => new List<GenPass>() {
			new InterlunioRoomGenPass(),
			new BiomaNordicoGenPass()
		};

		public override void OnEnter() {
			// A travessia recolhe o ruído do mundo: sem chuva/tempo vanilla
			// vazando para o entre-lugar (a biblioteca já reseta o retorno).
		}
	}

	/// <summary>
	/// GenPass único do Interlúnio-dimensão: preenche o mundo com a casca de
	/// contenção, escava o salão, pavimenta o piso e fixa a Fenda de saída.
	/// </summary>
	public class InterlunioRoomGenPass : GenPass
	{
		public InterlunioRoomGenPass() : base("Ecos do Abismo: Interlúnio (dimensão)", 1f) {
		}

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = "Entre fases da lua, existe um lugar...";

			ushort contecao = (ushort)ModContent.TileType<PedraInterlunianaTile>();
			ushort vidro = (ushort)ModContent.TileType<VidroVivoTile>();
			ushort musgo = (ushort)ModContent.TileType<MusgoRessonanteTile>();
			ushort cristal = (ushort)ModContent.TileType<CristalDoVazioTile>();
			ushort fenda = (ushort)ModContent.TileType<FendaDeRessonanciaTile>();
			ushort wall = (ushort)ModContent.WallType<PedraAbissalWall>();

			int W = Main.maxTilesX;
			int H = Main.maxTilesY;

			// Geometria da sala (determinística a partir do tamanho do mundo):
			// o salão ocupa a metade inferior inteira da dimensão.
			int left = 90;
			int right = W - 90;
			int top = H / 2;
			int floorY = H - 60; // última linha do salão; abaixo, casca sólida

			// 1) Casca: todo o mundo sólido de Pedra Interluniana, paredes do
			//    Vazio ao fundo — o entre-lugar não tem céu.
			for (int x = 0; x < W; x++) {
				for (int y = 0; y < H; y++) {
					Tile tile = Main.tile[x, y];
					tile.HasTile = false;
					tile.LiquidAmount = 0;
					tile.WallType = wall;
					tile.TileType = contecao;
					tile.HasTile = true;
				}

				progress.Set(x / (float)W * 0.5f);
			}

			// 2) Salão oco com piso de Vidro Vivo (três camadas).
			for (int x = left; x < right; x++) {
				for (int y = top; y <= floorY; y++) {
					Tile tile = Main.tile[x, y];
					tile.HasTile = false;
					tile.LiquidAmount = 0;

					if (y >= floorY - 2) {
						tile.TileType = vidro;
						tile.HasTile = true;
					}
				}

				progress.Set(0.5f + (x - left) / (float)(right - left) * 0.5f);
			}

			// 3) Flora ressonante: musgo luminoso e cristais do Vazio brotando
			//    do piso — a única luz do entre-lugar.
			for (int x = left + 3; x < right - 3; x++) {
				int chance = WorldGen.genRand.Next(9);
				if (chance < 3) {
					WorldGen.PlaceTile(x, floorY - 3, musgo, true, true);
				}
				else if (chance < 4) {
					Main.tile[x, floorY - 2].TileType = cristal;
				}
			}

			// 4) Fenda de saída: ao lado do centro, ancorada no piso.
			WorldGen.PlaceObject(W / 2 + 6, floorY - 2, fenda, true);

			// 5) Spawn: centro do salão, sobre o piso (a biblioteca aponta
			//    para o centro bruto do mundo — corrigimos para a sala).
			Main.spawnTileX = W / 2;
			Main.spawnTileY = floorY - 3;
		}
	}
}