using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco de Minério Azul Brilhante: pedra rachada por veios de cristal
	/// azul que brilham no escuro. Minério raro do bioma — mescla com os
	/// outros blocos pelo sistema vanilla (NordicMergeSystem).
	/// </summary>
	public class MinerioAzulBrilhanteTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true; // emite luz própria (ModifyLight abaixo)
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 2.5f;
			MinPick = 60;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.MinerioAzulBrilhante>());
			AddMapEntry(new Color(40, 120, 230), Language.GetText("Mods.EcosDoAbismo.Tiles.MinerioAzulBrilhante"));

			DustType = DustID.Ice;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Brilho azul do cristal, mais discreto que a Runa de Pedra Azul.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.06f;
			g = 0.18f;
			b = 0.36f;
		}
	}
}