using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Pedra Nórdica Escura: a rocha azul-marinho profunda das partes mais
	/// frias do bioma — fragmentos antigos encaixados, rachados pelo gelo.
	/// A variação escura da Pedra Nórdica.
	/// </summary>
	public class PedraNordicaEscuraTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.PedraNordicaEscura>());
			AddMapEntry(new Color(42, 49, 64), Language.GetText("Mods.EcosDoAbismo.Tiles.PedraNordicaEscura"));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}