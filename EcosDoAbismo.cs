using System.IO;
using EcosDoAbismo.Content.Items.Eirik;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace EcosDoAbismo
{
	public class EcosDoAbismo : Mod
	{
		public static readonly Color VoidColor = new Color(140, 80, 210);

		public override void Load() {
			foreach (var stock in EirikCatalog.All) {
				var ware = new EirikWare(stock);
				AddContent(ware);
				if (stock.AlternateId != null)
					ModTypeLookup<ModItem>.RegisterLegacyNames(ware, stock.AlternateId);
			}
		}

		public override void HandlePacket(BinaryReader reader, int whoAmI) =>
			Content.Systems.EirikProgressPlayer.ReceivePacket(reader, whoAmI);
	}
}
