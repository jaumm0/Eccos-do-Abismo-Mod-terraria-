using EcosDoAbismo.Content.Projectiles.Lich;

namespace EcosDoAbismo.Content.Projectiles.Dragao
{
	/// <summary>
	/// Folhas dos Dragões Gêmeos (Jade e Rubro). GERADO por scripts/export_dragao.mjs: tudo desenhado no pixelfx
	/// (src/fx/dragao/*, efeitos e partes originais). As partes olham para a DIREITA: o jogo gira pela direção e
	/// espelha na vertical quando vai para a esquerda.
	/// </summary>
	public static class DragaoSheets
	{
		public static readonly LichSheet Cabeca = new(12, 1, 126, 92, 10, 68, 52, true);
		public static readonly LichSheet CabecaCarga = new(12, 1, 126, 92, 10, 68, 52, true);
		public static readonly LichSheet Faixa = new(12, 1, 96, 56, 10, 0, 34, true);
		public static readonly LichSheet Pata = new(12, 1, 40, 54, 10, 20, 10, true);
		public static readonly LichSheet Ponta = new(12, 1, 54, 40, 10, 48, 20, true);
		public static readonly LichSheet CabecaRubra = new(12, 1, 126, 92, 10, 68, 52, true);
		public static readonly LichSheet CabecaRubraCarga = new(12, 1, 126, 92, 10, 68, 52, true);
		public static readonly LichSheet FaixaRubra = new(12, 1, 96, 56, 10, 0, 34, true);
		public static readonly LichSheet PataRubra = new(12, 1, 40, 54, 10, 20, 10, true);
		public static readonly LichSheet PontaRubra = new(12, 1, 54, 40, 10, 48, 20, true);
		public static readonly LichSheet PerolaDagua = new(24, 24, 68, 44, 15, 32, 22, true);
		public static readonly LichSheet JatoDagua = new(12, 12, 64, 54, 30, 0, 28, true);
		public static readonly LichSheet JatoDaguaPonta = new(10, 10, 110, 82, 20, 22, 26, true);
		public static readonly LichSheet Bolha = new(12, 12, 40, 40, 15, 20, 20, true);
		public static readonly LichSheet Respingo = new(16, 16, 98, 100, 30, 54, 32, false);
		public static readonly LichSheet OndaGigante = new(16, 16, 238, 156, 20, 164, 152, true);
		public static readonly LichSheet LaminaDeVento = new(6, 6, 84, 64, 20, 60, 32, true);
		public static readonly LichSheet GotaPesada = new(6, 6, 28, 64, 20, 14, 50, true);
		public static readonly LichSheet GeiserDoDragao = new(29, 19, 210, 254, 20, 112, 242, false);
		public static readonly LichSheet ExplosaoDagua = new(19, 16, 248, 226, 20, 130, 106, false);
		public static readonly LichSheet PerolaDeFogo = new(24, 24, 68, 44, 15, 32, 22, true);
		public static readonly LichSheet JatoDeFogo = new(12, 12, 64, 52, 30, 0, 32, true);
		public static readonly LichSheet BolaDeFogo = new(8, 8, 88, 34, 20, 72, 16, true);
		public static readonly LichSheet PilarDeFogo = new(21, 21, 84, 220, 20, 42, 214, false);
		public static readonly LichSheet ExplosaoDeFogo = new(17, 17, 240, 186, 20, 120, 78, false);
		public static readonly LichSheet LaminaDeBrasa = new(6, 6, 84, 64, 20, 60, 32, true);
		public static readonly LichSheet Corpo = new(12, 1, 56, 62, 10, 28, 36, true);
		public static readonly LichSheet Patas = new(12, 1, 56, 88, 10, 28, 36, true);
		public static readonly LichSheet Cauda = new(12, 1, 90, 62, 10, 62, 36, true);
	}
}
