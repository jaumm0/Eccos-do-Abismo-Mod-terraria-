using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Cristal Da Chegada: cristais do bioma crescidos nas funduras ativadas.
	/// Quebrar libera Pó Da Chegada — a matéria-prima do fim do mid-game.
	/// </summary>
	public class CristalDaChegadaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = false;
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;

			AddMapEntry(new Color(196, 142, 236));

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.AnchorBottom = new Terraria.DataStructures.AnchorData(
				Terraria.Enums.AnchorType.SolidBottom, 1, 0);
			TileObjectData.addTile(Type);

			DustType = DustID.Shadowflame;
			HitSound = SoundID.Shatter;
			RegisterItemDrop(ModContent.ItemType<Items.Materials.PoDaChegada>());
		}

		// O cristal pulsa mais forte que a pedra ao redor.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.5f + 0.3f * (float)System.Math.Sin((i * 7 + j * 13 + Main.GameUpdateCount) * 0.05f);
			r = 0.30f * pulse;
			g = 0.16f * pulse;
			b = 0.55f * pulse;
		}
	}
}