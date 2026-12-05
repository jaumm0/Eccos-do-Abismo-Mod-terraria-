using EcosDoAbismo.Content.Projectiles.Lich;

namespace EcosDoAbismo.Content.Projectiles.Gigante
{
	/// <summary>Folhas dos golpes do Gigante Nórdico (pixelfx src/fx/gelo3, pixel 2x2). GERADO por gig3/export_cs.mjs.
	/// Cada uma tem a folha de pixels (Gig*.png) e a de brilho (Gig*_Luz.png), desenhada somando luz.</summary>
	public static class GiganteSheets
	{
		/// <summary>Meia-lua do golpe de machado (projétil, loop). gelo3/meialua</summary>
		public static readonly LichSheet MeiaLua = new(8, 8, 136, 160, 20, 80, 80, true);
		/// <summary>Espinhos: rachadura de aviso (0,35 s) → sobem → quebram. gelo3/espinhos</summary>
		public static readonly LichSheet Espinhos = new(23, 23, 126, 110, 20, 56, 102, false);
		/// <summary>Espinhos grandes (Invocação, Cataclismo). gelo3/espinhos</summary>
		public static readonly LichSheet EspinhosG = new(23, 23, 126, 130, 20, 56, 122, false);
		/// <summary>Estilhaço voando (loop). gelo3/estilhaco</summary>
		public static readonly LichSheet Estilhaco = new(6, 6, 56, 16, 20, 34, 8, true);
		/// <summary>Impacto no chão. gelo3/impacto</summary>
		public static readonly LichSheet Impacto = new(15, 14, 276, 66, 20, 138, 56, false);
		/// <summary>Anel do grito. gelo3/grito</summary>
		public static readonly LichSheet Grito = new(15, 12, 336, 302, 20, 168, 150, false);
		/// <summary>Floco da Nevasca (loop). gelo3/floco</summary>
		public static readonly LichSheet Floco = new(12, 12, 30, 30, 20, 14, 14, true);
		/// <summary>Gelo se juntando no machado (aviso). gelo3/formacao</summary>
		public static readonly LichSheet Formacao = new(11, 11, 140, 128, 20, 70, 58, false);
	}
}
