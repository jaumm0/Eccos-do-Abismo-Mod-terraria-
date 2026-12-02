using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Systems
{
	/// <summary>
	/// Registra as mesclagens de tiles do Bioma Nórdico no sistema vanilla
	/// (mesmo mecanismo dos blocos do jogo: Main.tileMerge + tileMergeDirt).
	///
	/// - Bloco ↔ Bloco: os 17 blocos do bioma mesclam entre si (emenda
	///   contínua, sem contorno — o visual de blocos "juntando").
	/// - Minério ↔ Minério: NUNCA entre tipos diferentes — cada minério
	///   mantém seu contorno ao encostar em outro (igual aos minérios do
	///   jogo). Minérios iguais sempre mesclam (comportamento vanilla).
	/// - Nórdico ↔ vanilla: Pedra (1), Neve (147) e Gelo (162) usam as
	///   molduras de transição tileMergeDirt (com contorno, igual Tijolo↔Pedra).
	/// </summary>
	public class NordicMergeSystem : ModSystem
	{
		// Os 17 blocos do bioma (Type é resolvido depois do carregamento).
		private static readonly string[] NordicTileNames = {
			"NeveNordicaTile",
			"PedraNordicaTile",
			"PedraNordicaComNeveTile",
			"PedraNordicaEscuraTile",
			"GeloNordicoTile",
			"PedraRunicaGeloLuminescenteTile",
			"RunaPedraAzulLuminosaTile",
			"MadeiraNordicaTile",
			"MadeiraVikingTile",
			"MadeiraYggdrasilTile",
			"TroncoYggdrasilTile",
			"BlocoMadeiraNordicaTile",
			"TabuaMadeiraNordicaTile",
			"PlacaMadeiraNordicaTile",
			"TabuasMadeiraTile",
			"TijolosNordicosTile",
			"ParedePedraGelidaTile",
		};

		// Os 8 minérios: só transição com vanilla (sem merge entre tipos
		// diferentes — cada um desenha seu contorno ao lado do outro).
		private static readonly string[] NordicOreTileNames = {
			"MinerioAzulBrilhanteTile",
			"MinerioRosaFluorescenteTile",
			"MinerioCriptonitaTile",
			"EstanhoNordicoTile",
			"AmbarNordicoTile",
			"FrostbiteTile",
			"MangnitaAzulTile",
			"MagnetitaTile",
			"PrataGlacialTile",
			"RubiDeBrasaTile",
			"AmetistaRunicaTile",
		};

		// Tiles vanilla que recebem transição com contorno vs os blocos nórdicos.
		private static readonly int[] VanillaMergePartners = {
			TileID.Dirt,      // 0
			TileID.Stone,     // 1
			TileID.SnowBlock, // 147
			TileID.IceBlock,  // 162
		};

		public override void PostSetupContent() {
			// Blocos: transição com vanilla + todos os pares bloco ↔ bloco.
			var nordic = new List<int>();
			foreach (string name in NordicTileNames) {
				int type = ModContent.Find<ModTile>("EcosDoAbismo/" + name).Type;
				nordic.Add(type);

				// No lado vanilla: nosso bloco cru (sem contorno), o vanilla
				// mantém seu contorno clássico (a terra vira -2 via tileMergeDirt).
				foreach (int v in VanillaMergePartners)
					SetMerge(type, v, true);
			}

			// Todos os pares nórdicos ↔ nórdicos (ambos os sentidos).
			for (int a = 0; a < nordic.Count; a++)
				for (int b = a + 1; b < nordic.Count; b++)
					SetMerge(nordic[a], nordic[b], true);

			// Minérios: só a transição com vanilla. Sem entrada na tabela, o
			// framing trata o minério vizinho de outro tipo como ar (contorno
			// desenhado — mesmo comportamento dos minérios do jogo).
			foreach (string name in NordicOreTileNames) {
				int type = ModContent.Find<ModTile>("EcosDoAbismo/" + name).Type;
				foreach (int v in VanillaMergePartners)
					SetMerge(type, v, true);
			}
		}

		/// <summary>
		/// Marca Main.tileMerge[a][b] e Main.tileMerge[b][a] com checagem de
		/// limites (a tabela do jogo é jagged e nem toda linha existe/é grande).
		/// </summary>
		private static void SetMerge(int a, int b, bool value) {
			if (a < 0 || b < 0)
				return;

			EnsureRow(ref Main.tileMerge, a, TileLoader.TileCount);
			if (b < Main.tileMerge[a].Length)
				Main.tileMerge[a][b] = value;

			EnsureRow(ref Main.tileMerge, b, TileLoader.TileCount);
			if (a < Main.tileMerge[b].Length)
				Main.tileMerge[b][a] = value;
		}

		private static void EnsureRow(ref bool[][] table, int row, int minLen) {
			if (table[row] == null)
				table[row] = new bool[minLen];
			else if (table[row].Length < minLen) {
				bool[] grown = new bool[minLen];
				table[row].CopyTo(grown, 0);
				table[row] = grown;
			}
		}
	}
}