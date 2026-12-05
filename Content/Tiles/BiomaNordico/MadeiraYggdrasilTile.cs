using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Madeira Yggdrasil: seção do tronco da Árvore-Mãe — anéis dourados
	/// com cantos entalhados em madeira escura, sagrada e viva.
	/// </summary>
	public class MadeiraYggdrasilTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.MadeiraYggdrasil>());
			AddMapEntry(new Color(168, 128, 72), Language.GetText("Mods.EcosDoAbismo.Tiles.MadeiraYggdrasil"));

			DustType = DustID.WoodFurniture;
			HitSound = SoundID.Dig;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}