using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Pedra Interluniana: a contenção entre o mundo e o bolsão do Interlúnio.
	/// Não cede a picareta — atravessá-la só é possível pela Fenda.
	/// </summary>
	public class PedraInterlunianaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;

			AddMapEntry(new Color(28, 44, 78));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;

			// Inquebrável na prática: contenção da "dimensão".
			MineResist = 4f;
			MinPick = 999;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			// Brilho de luar preso nas fisuras da contenção.
			r = 0.05f;
			g = 0.12f;
			b = 0.28f;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}