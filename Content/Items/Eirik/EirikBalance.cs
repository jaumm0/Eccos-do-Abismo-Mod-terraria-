using System.Collections.Generic;
using Terraria.ModLoader.Config;

namespace EcosDoAbismo.Content.Items.Eirik
{
	public class EirikBalance : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public Dictionary<string, int> PricesInCopper = new();
		public Dictionary<string, int> Powers = new();
		public Dictionary<string, int> DurationsInSeconds = new();
	}
}
