using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco de Madeira Nórdica: bloco de madeira escura de veios verticais,
	/// talhado em toras — a alvenaria de madeira das construções do norte.
	/// </summary>
	public class BlocoMadeiraNordicaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.BlocoMadeiraNordica>());
			AddMapEntry(new Color(112, 70, 36), Language.GetText("Mods.EcosDoAbismo.Tiles.BlocoMadeiraNordica"));

			DustType = DustID.WoodFurniture;
			HitSound = SoundID.Dig;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}