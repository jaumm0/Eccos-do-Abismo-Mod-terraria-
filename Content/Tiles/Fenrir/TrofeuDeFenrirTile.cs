using EcosDoAbismo.Content.Items.FenrirRewards;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles.FenrirDecor
{
	public class TrofeuDeFenrirTile : ModTile
	{
		public override string Texture => "EcosDoAbismo/Content/Tiles/Fenrir/TrofeuDeFenrirTile";
		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			DustType = DustID.WoodFurniture;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
			TileObjectData.addTile(Type);
			RegisterItemDrop(ModContent.ItemType<TrofeuDeFenrir>());
			AddMapEntry(new Color(147, 99, 90), CreateMapEntryName());
		}
	}
}
