using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Pedra Da Chegada: a rocha ressuscitada pela cicatriz — antiga fundura
	/// que agora respira pó vivo. Solida, levemente luminosa; minerável
	/// (post-Colosso o jogador merece explorar a região).
	/// </summary>
	public class PedraDaChegadaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;

			// Mais dura que a pedra abissal: progressão pós-Colosso exige.
			Main.tileMergeDirt[Type] = true;
			MineResist = 1.6f;
			MinPick = 80;

			AddMapEntry(new Color(104, 72, 140));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.28f + 0.12f * (float)System.Math.Sin((i * 3 + j * 7 + Main.GameUpdateCount) * 0.03f);
			r = 0.18f * pulse;
			g = 0.08f * pulse;
			b = 0.34f * pulse;
		}
	}
}