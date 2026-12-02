using Terraria.Localization;

namespace EcosDoAbismo.Common.Races
{
	/// <summary>
	/// Definição pura (dados) das raças jogáveis — sem lógica de sistema.
	/// Os efeitos vivem em <see cref="EcosDoAbismo.Content.Systems.RacePlayer"/>;
	/// os textos, na Localization (Mods.EcosDoAbismo.Races.*).
	/// </summary>
	public static class Races
	{
		public const int None = 0;
		public const int Resonante = 1;
		public const int Aurora = 2;
		public const int Profunda = 3;
		public const int Cindida = 4;
		public const int Engrenada = 5;

		public const int Count = 5;

		public static string NameKey(int id) => $"Mods.EcosDoAbismo.Races.{IdName(id)}.Name";
		public static string DescKey(int id) => $"Mods.EcosDoAbismo.Races.{IdName(id)}.Desc";

		private static string IdName(int id) => id switch {
			Resonante => "Resonante",
			Aurora => "Aurora",
			Profunda => "Profunda",
			Cindida => "Cindida",
			Engrenada => "Engrenada",
			_ => "None"
		};

		/// <summary>Nome localizado da raça ("(sem raça)" para None).</summary>
		public static string DisplayName(int id) => Language.GetTextValue(NameKey(id));
	}
}