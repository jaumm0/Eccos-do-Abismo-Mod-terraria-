using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Placa de Madeira Nórdica: placa escura de tábuas finas cravadas com
	/// rebites — o forro robusto dos salões vikings.
	/// </summary>
	public class PlacaMadeiraNordicaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.PlacaMadeiraNordica>());
			AddMapEntry(new Color(78, 50, 28), Language.GetText("Mods.EcosDoAbismo.Tiles.PlacaMadeiraNordica"));

			DustType = DustID.WoodFurniture;
			HitSound = SoundID.Dig;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}