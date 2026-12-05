using EcosDoAbismo.Content.Projectiles.Lich;

namespace EcosDoAbismo.Content.Items.Elementais
{
	/// <summary>Folhas dos efeitos elementais (pixelfx src/fx/elementos). GERADO por tools/efeitos-elementais/export_fx.mjs —
	/// índice = (int)Elemento. Cada efeito tem a folha de pixels e a de brilho (_Luz), desenhada somando luz.</summary>
	public static class FxElementais
	{
		public static readonly LichSheet[] Corte = {
			new(8, 1, 94, 116, 20, 54, 58, true), // CorteFogo
			new(8, 1, 88, 122, 20, 52, 54, true), // CorteGelo
			new(8, 1, 84, 124, 20, 48, 56, true), // CorteNatureza
		};
		public static readonly LichSheet[] Flecha = {
			new(6, 1, 118, 34, 20, 90, 22, true), // FlechaFogo
			new(6, 1, 120, 26, 20, 90, 12, true), // FlechaGelo
			new(6, 1, 120, 26, 20, 90, 12, true), // FlechaNatureza
		};
		public static readonly LichSheet[] Orbe = {
			new(8, 1, 114, 60, 20, 88, 36, true), // OrbeFogo
			new(8, 1, 138, 42, 20, 100, 24, true), // OrbeGelo
			new(8, 1, 122, 48, 20, 96, 24, true), // OrbeNatureza
		};
		public static readonly LichSheet[] Escudo = {
			new(15, 1, 190, 188, 20, 96, 96, false), // EscudoFogo
			new(15, 1, 190, 192, 20, 96, 96, false), // EscudoGelo
			new(15, 1, 192, 192, 20, 96, 96, false), // EscudoNatureza
		};
		public static readonly LichSheet[] Anel = {
			new(18, 1, 102, 56, 15, 50, 40, true), // AnelFogo
			new(18, 1, 98, 60, 15, 50, 44, true), // AnelGelo
			new(18, 1, 108, 62, 15, 54, 46, true), // AnelNatureza
		};
		public static readonly LichSheet[] Pocao = {
			new(19, 1, 86, 120, 20, 42, 88, false), // PocaoFogo
			new(19, 1, 90, 120, 20, 44, 88, false), // PocaoGelo
			new(19, 1, 92, 120, 20, 44, 88, false), // PocaoNatureza
		};
	}
}
