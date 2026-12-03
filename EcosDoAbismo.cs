using System.IO;
using EcosDoAbismo.Content.Items.Eirik;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace EcosDoAbismo
{
	internal enum EcosPacket : byte { EirikProgress, WinterQuest, WinterSummon }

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

		public override void HandlePacket(BinaryReader reader, int whoAmI) {
			switch ((EcosPacket)reader.ReadByte()) {
				case EcosPacket.EirikProgress:
					Content.Systems.EirikProgressPlayer.ReceivePacket(reader, whoAmI);
					break;
				case EcosPacket.WinterQuest:
					Content.Systems.FimbulwinterPlayer.ReceiveQuest(reader.ReadByte(), whoAmI);
					break;
				case EcosPacket.WinterSummon:
					Content.Systems.FimbulwinterSystem.ReceiveSummon(whoAmI);
					break;
			}
		}
	}
}
