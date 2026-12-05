using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Madeira Nórdica: tábuas do pinheiro congelado, com grão marcado e
	/// geada acumulada na borda de cima. A madeira das cabanas do norte.
	/// </summary>
	public class MadeiraNordicaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.MadeiraNordica>());
			AddMapEntry(new Color(110, 74, 40), Language.GetText("Mods.EcosDoAbismo.Tiles.MadeiraNordica"));

			DustType = DustID.WoodFurniture;
			HitSound = SoundID.Dig;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}