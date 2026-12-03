using EcosDoAbismo.Content.Items.Eirik;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles.Eirik
{
	public abstract class EirikFurnitureTile : ModTile
	{
		protected abstract int Columns { get; }
		protected abstract int Rows { get; }
		protected abstract string StockItem { get; }
		protected abstract Color MapColor { get; }

		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			TileID.Sets.DisableSmartCursor[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.Width = Columns;
			TileObjectData.newTile.Height = Rows;
			TileObjectData.newTile.Origin = new Point16(Columns / 2, Rows - 1);
			TileObjectData.newTile.CoordinateHeights = Rows == 2 ? new[] { 16, 16 } : new[] { 16, 16, 16 };
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, Columns, 0);
			TileObjectData.addTile(Type);
			RegisterItemDrop(EirikWare.TypeOf(StockItem));
			AddMapEntry(MapColor, CreateMapEntryName());
		}
	}

	public class NordicCampfireTile : EirikFurnitureTile
	{
		protected override int Columns => 3;
		protected override int Rows => 2;
		protected override string StockItem => "FogueiraNordica";
		protected override Color MapColor => new(231, 127, 61);

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.tileLighted[Type] = true;
			AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = .85f;
			g = .45f;
			b = .21f;
		}
	}

	public class NordicWarBannerTile : EirikFurnitureTile
	{
		protected override int Columns => 2;
		protected override int Rows => 3;
		protected override string StockItem => "EstandarteNordico";
		protected override Color MapColor => new(56, 107, 173);

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			AnimationFrameHeight = 54;
		}

		public override void AnimateTile(ref int frame, ref int frameCounter) {
			if (++frameCounter < 10)
				return;
			frame = (frame + 1) % 4;
			frameCounter = 0;
		}
	}
}
