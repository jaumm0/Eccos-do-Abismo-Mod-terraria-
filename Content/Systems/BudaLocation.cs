using EcosDoAbismo.Common.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Localização determinística do Jardim Celestial — o bolsão flutuante no
	/// alto do céu, santuário deixado pelo Buda Celestial. Como as coordenadas
	/// derivam só do tamanho do mundo, worldgen, teleporte e detecção de bioma
	/// chegam ao mesmo retângulo sem persistência extra. O bolsão é selado por
	/// Pedra Interluniana — a única entrada é o Portal Celestial.
	/// </summary>
	public static class BudaLocation
	{
		/// <summary>Retângulo INTERIOR do bolsão (em tiles), onde o jogador anda.</summary>
		public static Rectangle InterorRect {
			get {
				int left = (int)(Main.maxTilesX * Tunables.BudaLeftRatio);
				int right = (int)(Main.maxTilesX * Tunables.BudaRightRatio);
				int top = (int)(Main.maxTilesY * Tunables.BudaTopRatio);
				int bottom = (int)(Main.maxTilesY * Tunables.BudaBottomRatio);
				return new Rectangle(left, top, right - left, bottom - top);
			}
		}

		public static Point Center {
			get {
				Rectangle r = InterorRect;
				return new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
			}
		}

		/// <summary>Retângulo com a casca de contenção (barreira) incluída.</summary>
		public static Rectangle ShellRect {
			get {
				Rectangle r = InterorRect;
				return new Rectangle(r.X - 6, r.Y - 8, r.Width + 12, r.Height + 14);
			}
		}

		/// <summary>O retângulo intersecta o interior do bolsão?</summary>
		public static bool IsInside(Rectangle rect) => InterorRect.Intersects(rect);

		/// <summary>
		/// O bolsão já existe neste mundo? Amostra a casca de contenção em
		/// quatro pontos — mundos gerados antes do bioma não a têm.
		/// </summary>
		public static bool IsGenerated() {
			Rectangle shell = ShellRect;
			ushort contencao = (ushort)ModContent.TileType<Tiles.PedraInterlunianaTile>();

			Point[] probes = {
				new Point(shell.X + 2, shell.Y + shell.Height / 2),
				new Point(shell.Right - 3, shell.Y + shell.Height / 2),
				new Point(shell.X + shell.Width / 2, shell.Y + 2),
				new Point(shell.X + shell.Width / 2, shell.Bottom - 3),
			};

			int hits = 0;
			foreach (Point p in probes) {
				Tile tile = Main.tile[p.X, p.Y];
				if (tile.HasTile && tile.TileType == contencao)
					hits++;
			}
			return hits >= 3;
		}
	}
}