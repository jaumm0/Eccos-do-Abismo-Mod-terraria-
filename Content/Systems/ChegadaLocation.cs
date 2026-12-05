using EcosDoAbismo.Common.Utilities;
using Microsoft.Xna.Framework;
using Terraria;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Localização determinística da Cicatriz da Chegada — a região do mundo
	/// onde o Vazio tomou as funduras depois do Colosso. Como o Interlúnio,
	/// deriva só de proporções do mundo: sem persistência, todos os sistemas
	/// chegam ao mesmo retângulo.
	/// </summary>
	public static class ChegadaLocation
	{
		/// <summary>Retângulo da cicatriz (em tiles).</summary>
		public static Rectangle ScarRect {
			get {
				int left = (int)(Main.maxTilesX * Tunables.ChegadaLeftRatio);
				int right = (int)(Main.maxTilesX * Tunables.ChegadaRightRatio);
				int top = (int)(Main.maxTilesY * Tunables.ChegadaTopRatio);
				int bottom = (int)(Main.maxTilesY * Tunables.ChegadaBottomRatio);
				return new Rectangle(left, top, right - left, bottom - top);
			}
		}

		public static Point Center {
			get {
				Rectangle r = ScarRect;
				return new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
			}
		}
	}
}