using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Flor De Lótus: o lótus dourado que floresceu onde o Buda passou.
	/// Decoração do Jardim — quebrá-la solta pétalas de luz, nada mais.
	/// </summary>
	public class FlorDeLotosTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = false;
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;

			AddMapEntry(new Color(250, 200, 110), Language.GetText("Mods.EcosDoAbismo.Tiles.FlorDeLotos"));

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.AnchorBottom = new Terraria.DataStructures.AnchorData(
				Terraria.Enums.AnchorType.SolidBottom, 1, 0);
			TileObjectData.addTile(Type);

			DustType = DustID.GoldCoin;
			HitSound = SoundID.Grass;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.20f;
			g = 0.14f;
			b = 0.04f;
		}
	}
}