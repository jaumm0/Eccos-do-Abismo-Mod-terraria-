using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Gelo Nórdico: cristal puro das geleiras do bioma — liso, escorregadio
	/// e quebradiço. Quem pisa sem cuidado desliza.
	/// </summary>
	public class GeloNordicoTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			TileID.Sets.Ices[Type] = true;  // atrito de gelo vanilla: escorregadio
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 0.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.GeloNordico>());
			AddMapEntry(new Color(138, 196, 230), Language.GetText("Mods.EcosDoAbismo.Tiles.GeloNordico"));

			DustType = DustID.Ice;
			HitSound = SoundID.Item27;      // o estalo do gelo rachando
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}