using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Utilities
{
	/// <summary>
	/// Constantes de balance/tuning globais do mod. Deve crescer por especialização
	/// (ex.: Tunables.Abyss.MoveSpeed...) conforme sistemas se multiplicam —
	/// objetivo: nenhum número mágico solto em classes de conteúdo.
	/// </summary>
	public static class Tunables
	{
		// ---------- Deteção do bioma Abismo (AbyssPlayer) ----------
		/// <summary>Profundidade mínima (fração de maxTilesY) para o Abismo existir.</summary>
		public const float AbyssMinDepthRatio = 0.65f;
		/// <summary>Tiles de amostra necessários para o bioma ativar.</summary>
		public const int AbyssTileThreshold = 40;

		// ---------- Deteção do bioma Jardim Adormecido (GardenPlayer) ----------
		/// <summary>Tiles de amostra necessários para o bioma ativar.</summary>
		public const int GardenTileThreshold = 26;
		/// <summary>Passos (número de manchas geradas por mundo) do jardim.</summary>
		public const int GardenPatchCountMin = 2;
		public const int GardenPatchCountMax = 4;

		// ---------- Noite do Vazio ----------
		/// <summary>Chance de cada noite do Hardmode virar Noite do Vazio.</summary>
		public const float VoidNightStartChance = 0.2f;

		// ---------- Interlúnio (dimensão própria — Content/Subworlds) ----------
		// O bolsão in-world virou submundo (SubworldLibrary); as proporções
		// do antigo bolsão não existem mais.

		// ---------- A Chegada (cicatriz portal pós-Colosso) ----------
		/// <summary>Bordas da Cicatriz da Chegada, frações do tamanho do mundo.</summary>
		public const float ChegadaLeftRatio = 0.56f;
		public const float ChegadaRightRatio = 0.63f;
		public const float ChegadaTopRatio = 0.50f;
		public const float ChegadaBottomRatio = 0.64f;
		/// <summary>Chance de cada tile converter do núcleo da cicatriz virar cristal.</summary>
		public const float ChegadaCrystalChance = 0.015f;
		/// <summary>Densidade da conversão fora do núcleo (0..1) — bordas rasgadas.</summary>
		public const float ChegadaEdgeDensity = 0.35f;

		// ---------- Jardim Celestial (dimensão flutuante do Buda) ----------
		/// <summary>Bordas do bolsão celestial, frações do tamanho do mundo.</summary>
		public const float BudaLeftRatio = 0.86f;
		public const float BudaRightRatio = 0.905f;
		public const float BudaTopRatio = 0.10f;
		public const float BudaBottomRatio = 0.155f;
		/// <summary>Chance de um tile da ilha virar Minério Celestial.</summary>
		public const float BudaOreChance = 0.10f;
		/// <summary>Chance de um tile do interior da ilha virar Bloco da Iluminação.</summary>
		public const float BudaBlocoChance = 0.02f;
		/// <summary>Chance de cada coluna do piso abrigar um cristal celestial.</summary>
		public const float BudaCrystalChance = 0.08f;
	}
}