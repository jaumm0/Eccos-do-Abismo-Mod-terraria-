using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Neve Nórdica: neve compactada pelo inverno interminável, macia e
	/// fácil de escavar. O chão fofinho da tundra.
	/// </summary>
	public class NeveNordicaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 0.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.NeveNordica>());
			AddMapEntry(new Color(236, 244, 252), Language.GetText("Mods.EcosDoAbismo.Tiles.NeveNordica"));

			DustType = DustID.Snow;
			HitSound = SoundID.Dig;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}