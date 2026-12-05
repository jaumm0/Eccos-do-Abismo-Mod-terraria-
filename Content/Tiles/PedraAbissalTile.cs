using EcosDoAbismo.Content.Items.Placeable;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Pedra Abissal: o bloco base do Abismo. Solida, escura, dificil de minerar.
	/// </summary>
	public class PedraAbissalTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;

			AddMapEntry(new Color(35, 24, 48));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
			MineResist = 1.5f;
			MinPick = 65; // exige picareta de nivel hardmode (Cobalto ou melhor)
			RegisterItemDrop(ModContent.ItemType<PedraAbissal>());
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}