using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Tijolos Nórdicos: tijolos de pedra azul-nórdica com rejunte navy escuro,
	/// no padrão clássico do Terraria (2 fiadas por tile, fiada de baixo
	/// deslocada meia tijola). Textura reconstruída do azulejo original em
	/// 16×16 — cada tijolo mantém o realce claro no topo.
	/// </summary>
	public class TijolosNordicosTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.TijolosNordicos>());
			AddMapEntry(new Color(90, 100, 125), Language.GetText("Mods.EcosDoAbismo.Tiles.TijolosNordicos"));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}