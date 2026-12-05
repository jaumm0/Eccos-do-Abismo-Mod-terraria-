using EcosDoAbismo.Common.Utilities;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// ModPlayer responsavel pelos efeitos do Abismo sobre o jogador.
	/// Mantem a flag <see cref="ZoneAbyss"/>, usada pelo ModBiome, pelas regras
	/// de spawn de inimigos e por logica futura (camadas do Abismo, debuffs etc.).
	/// </summary>
	public class AbyssPlayer : ModPlayer
	{
		/// <summary>O jogador esta atualmente dentro do bioma Abismo?</summary>
		public bool ZoneAbyss;

		public override void PreUpdate() {
			// Zerada no inicio do tick e recalculada em PostUpdate.
			ZoneAbyss = false;
		}

		public override void PostUpdate() {
			ZoneAbyss = CountAbyssTiles();
		}

		/// <summary>
		/// Conta tiles do Abismo numa regiao amostrada ao redor do jogador.
		/// A amostragem (passo 2) mantem o custo baixo o suficiente para rodar todo frame.
		/// </summary>
		private bool CountAbyssTiles() {
			// O Abismo so existe nas profundezas do mundo.
			int centerY = (int)(Player.Center.Y / 16f);
			if (centerY < Main.maxTilesY * Tunables.AbyssMinDepthRatio)
				return false;

			ushort pedra = (ushort)ModContent.TileType<Tiles.PedraAbissalTile>();
			ushort cristal = (ushort)ModContent.TileType<Tiles.CristalDoVazioTile>();

			int centerX = (int)(Player.Center.X / 16f);
			int count = 0;
			const int need = Tunables.AbyssTileThreshold;

			for (int x = centerX - 25; x <= centerX + 25; x += 2) {
				if (x < 0 || x >= Main.maxTilesX)
					continue;

				for (int y = centerY - 18; y <= centerY + 18; y += 2) {
					if (y < 0 || y >= Main.maxTilesY)
						continue;

					Tile tile = Main.tile[x, y];
					if (tile.HasTile && (tile.TileType == pedra || tile.TileType == cristal)) {
						count++;
						if (count >= need)
							return true;
					}
				}
			}

			return count >= need;
		}
	}
}