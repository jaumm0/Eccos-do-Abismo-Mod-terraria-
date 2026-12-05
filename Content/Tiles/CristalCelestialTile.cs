using EcosDoAbismo.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Cristal Celestial: estilhaços de serenidade crescidos sobre as ilhas.
	/// Quebrar libera um Fragmento Da Iluminação — a fazenda pós-chefe do mod.
	/// </summary>
	public class CristalCelestialTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = false;
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;

			AddMapEntry(new Color(255, 222, 120), Language.GetText("Mods.EcosDoAbismo.Tiles.CristalCelestial"));

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.AnchorBottom = new Terraria.DataStructures.AnchorData(
				Terraria.Enums.AnchorType.SolidBottom, 1, 0);
			TileObjectData.addTile(Type);

			DustType = DustID.GoldCoin;
			HitSound = SoundID.Shatter;
			RegisterItemDrop(ModContent.ItemType<FragmentoDaIluminacao>());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.5f + 0.3f * (float)System.Math.Sin((i * 7 + j * 13 + Main.GameUpdateCount) * 0.05f);
			r = 0.55f * pulse;
			g = 0.42f * pulse;
			b = 0.14f * pulse;
		}
	}
}