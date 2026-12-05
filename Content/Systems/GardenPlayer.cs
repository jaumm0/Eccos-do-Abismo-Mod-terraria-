using EcosDoAbismo.Common.Utilities;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// ModPlayer de detecção do Jardim Adormecido. Mantém a flag
	/// <see cref="ZoneGarden"/>, usada pelo ModBiome e pelas regras de spawn.
	/// </summary>
	public class GardenPlayer : ModPlayer
	{
		/// <summary>O jogador está atualmente dentro do Jardim Adormecido?</summary>
		public bool ZoneGarden;

		public override void PreUpdate() {
			ZoneGarden = false;
		}

		public override void PostUpdate() {
			ZoneGarden = CountGardenTiles();
		}

		/// <summary>
		/// Conta tiles do Jardim ao redor do jogador (amostragem com passo 2 para
		/// custo baixo). O bioma só existe na faixa subterrânea inicial — entre
		/// logo abaixo da superfície e o começo da camada de pedra.
		/// </summary>
		private bool CountGardenTiles() {
			int centerY = (int)(Player.Center.Y / 16f);

			// Faixa early-game: logo abaixo da superfície, terminando na camada rochosa.
			if (centerY < Main.worldSurface + 20 || centerY > Main.rockLayer + 40)
				return false;

			ushort vidro = (ushort)ModContent.TileType<Tiles.VidroVivoTile>();
			ushort musgo = (ushort)ModContent.TileType<Tiles.MusgoRessonanteTile>();

			int centerX = (int)(Player.Center.X / 16f);
			int count = 0;
			const int need = Tunables.GardenTileThreshold;

			for (int x = centerX - 20; x <= centerX + 20; x += 2) {
				if (x < 0 || x >= Main.maxTilesX)
					continue;

				for (int y = centerY - 14; y <= centerY + 14; y += 2) {
					if (y < 0 || y >= Main.maxTilesY)
						continue;

					Tile tile = Main.tile[x, y];
					if (tile.HasTile && (tile.TileType == vidro || tile.TileType == musgo)) {
						count++;
						if (count >= need)
							return true;
					}
				}
			}

			return false;
		}
	}
}