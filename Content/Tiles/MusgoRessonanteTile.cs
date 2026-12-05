using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Musgo Ressonante: vegetação decorativa do Jardim Adormecido. Cresce sobre
	/// o Vidro Vivo e vibra com luz própria — é o "coração" visível do bioma.
	/// Decorativo (não da colisão), precisam de piso sólido.
	/// </summary>
	public class MusgoRessonanteTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = false;
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;

			AddMapEntry(new Color(120, 200, 130));

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.AnchorBottom = new Terraria.DataStructures.AnchorData(
				Terraria.Enums.AnchorType.SolidBottom, 1, 0);
			TileObjectData.addTile(Type);

			DustType = DustID.Grass;
			HitSound = SoundID.Grass;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.6f + 0.4f * (float)System.Math.Sin((i * 5 + j * 11 + Main.GameUpdateCount) * 0.08f);
			r = 0.12f * pulse;
			g = 0.45f * pulse;
			b = 0.30f * pulse;
		}
	}
}