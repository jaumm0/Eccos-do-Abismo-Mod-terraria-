using EcosDoAbismo.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Minério Celestial: veios dourados cristalizados na rocha do santuário.
	/// A matéria-prima pós-Buda — serenidade que se pode carregar no bolso.
	/// </summary>
	public class MinerioCelestialTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;
			Main.tileMergeDirt[Type] = true;
			Main.tileOreFinderPriority[Type] = 760;

			MineResist = 1.6f;
			MinPick = 70;

			AddMapEntry(new Color(255, 208, 96), Language.GetText("Mods.EcosDoAbismo.Tiles.MinerioCelestial"));

			DustType = DustID.GoldCoin;
			HitSound = SoundID.Tink;
			RegisterItemDrop(ModContent.ItemType<MinerioCelestial>());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.45f + 0.25f * (float)System.Math.Sin((i * 7 + j * 11 + Main.GameUpdateCount) * 0.045f);
			r = 0.55f * pulse;
			g = 0.40f * pulse;
			b = 0.12f * pulse;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}