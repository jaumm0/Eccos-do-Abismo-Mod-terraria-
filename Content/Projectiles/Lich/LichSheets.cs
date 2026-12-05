using System;
using Microsoft.Xna.Framework;

namespace EcosDoAbismo.Content.Projectiles.Lich
{
	/// <summary>
	/// Uma folha de animação exportada do pixelfx: quadros em grade (esquerda→direita, cima→baixo),
	/// arte em 2x, pivô = ponto que o jogo ancora (centro do corpo, ponto de impacto ou o chão).
	/// </summary>
	public readonly struct LichSheet
	{
		public readonly int Frames, Cols, FW, FH, Fps, PivotX, PivotY;
		public readonly bool Loop;

		public LichSheet(int frames, int cols, int fw, int fh, int fps, int pivotX, int pivotY, bool loop) {
			Frames = frames; Cols = cols; FW = fw; FH = fh; Fps = fps; PivotX = pivotX; PivotY = pivotY; Loop = loop;
		}

		/// <summary>Quadro da animação depois de <paramref name="ticks"/> ticks (60 por segundo).</summary>
		public int FrameAt(float ticks) {
			int f = (int)(ticks * Fps / 60f);
			return Loop ? f % Frames : Math.Min(f, Frames - 1);
		}

		/// <summary>Duração de uma passada da animação, em ticks.</summary>
		public int LengthTicks => (int)Math.Ceiling(Frames * 60f / Fps);

		public Rectangle Source(int frame) => new Rectangle(frame % Cols * FW, frame / Cols * FH, FW, FH);
		public Vector2 Pivot => new Vector2(PivotX, PivotY);
	}

	/// <summary>
	/// Folhas do Lich Arcano. GERADO por scripts/export_lich.mjs a partir do pixelfx —
	/// se reexportar as PNGs, regenere estes números junto.
	/// </summary>
	public static class LichSheets
	{
		/// <summary>critters/arcane-lich — 36 quadros a 15 fps (loop).</summary>
		public static readonly LichSheet Idle = new(36, 19, 206, 280, 15, 102, 202, true);
		/// <summary>critters/arcane-lich — 36 quadros a 15 fps (loop).</summary>
		public static readonly LichSheet Cast = new(36, 16, 250, 280, 15, 124, 202, true);
		/// <summary>critters/arcane-lich — 36 quadros a 15 fps (loop).</summary>
		public static readonly LichSheet Slam = new(36, 21, 190, 288, 15, 94, 202, true);
		/// <summary>critters/arcane-lich-2 — a segunda forma (Lich Desperto): fogo violeta, costelas e filactério à mostra,
		/// halo de runas, coroa de pontas quebradas e quatro orbes. 36 quadros a 15 fps (loop).</summary>
		public static readonly LichSheet Idle2 = new(36, 15, 262, 280, 15, 132, 326, true);
		public static readonly LichSheet Cast2 = new(36, 15, 268, 280, 15, 134, 326, true);
		public static readonly LichSheet Slam2 = new(36, 15, 266, 288, 15, 134, 326, true);
		/// <summary>critters/flying-skull — 24 quadros a 10 fps (loop).</summary>
		public static readonly LichSheet CaveiraArcana = new(24, 24, 78, 202, 10, 42, 160, true);
		/// <summary>projectiles/plasma-shot — 12 quadros a 15 fps (loop).</summary>
		public static readonly LichSheet MisselArcano = new(12, 12, 176, 94, 15, 154, 42, true);
		/// <summary>impacts/hit-spark — 11 quadros a 20 fps.</summary>
		public static readonly LichSheet ImpactoArcano = new(11, 11, 202, 130, 20, 22, 86, false);
		/// <summary>shadow/grasping-hands — 32 quadros a 10 fps.</summary>
		public static readonly LichSheet MaosSombrias = new(32, 19, 212, 166, 10, 106, 144, false);
		/// <summary>lightning/lightning-strike — 31 quadros a 10 fps.</summary>
		public static readonly LichSheet RaioArcano = new(31, 10, 402, 486, 10, 200, 456, false);
		/// <summary>spawn/spawn-portal — 39 quadros a 10 fps.</summary>
		public static readonly LichSheet PortalArcano = new(39, 10, 386, 202, 10, 184, 170, false);
		/// <summary>arcane/mana-burst — 23 quadros a 12 fps.</summary>
		public static readonly LichSheet ExplosaoRunica = new(23, 12, 320, 254, 12, 166, 182, false);
		/// <summary>shadow/dark-explosion — 39 quadros a 10 fps.</summary>
		public static readonly LichSheet MorteDoLich = new(39, 8, 496, 438, 10, 248, 282, false);
	}
}
