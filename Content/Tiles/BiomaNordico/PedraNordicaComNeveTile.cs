using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Pedra Nórdica com Neve: a pedra do bioma com o manto de neve espesso
	/// por cima — a variação de superfície, a "pele" do chão congelado.
	/// </summary>
	public class PedraNordicaComNeveTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.PedraNordicaComNeve>());
			AddMapEntry(new Color(158, 168, 186), Language.GetText("Mods.EcosDoAbismo.Tiles.PedraNordicaComNeve"));

			DustType = DustID.Snow;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}