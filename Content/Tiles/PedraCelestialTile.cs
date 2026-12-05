using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Pedra Celestial: o mármore do santuário — rocha convertida em ouro
	/// sereno pela presença do Buda. Solida, minerável; o chão das ilhas
	/// flutuantes do Jardim.
	/// </summary>
	public class PedraCelestialTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;
			Main.tileMergeDirt[Type] = true;

			MineResist = 1.4f;
			MinPick = 70;

			AddMapEntry(new Color(212, 168, 92), Language.GetText("Mods.EcosDoAbismo.Tiles.PedraCelestial"));

			DustType = DustID.GoldCoin;
			HitSound = SoundID.Tink;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			// A pedra guarda um quê do brilho que a tocou.
			float pulse = 0.25f + 0.10f * (float)System.Math.Sin((i * 5 + j * 3 + Main.GameUpdateCount) * 0.035f);
			r = 0.30f * pulse;
			g = 0.22f * pulse;
			b = 0.08f * pulse;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}