using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Madeira Viking: pranchas de madeira marrom-escura em vigas horizontais
	/// com emendas e pregos, no estilo das construções nórdicas.
	/// Textura 16×16 feita na grade certa — entra pixel a pixel.
	/// </summary>
	public class MadeiraVikingTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.MadeiraViking>());
			AddMapEntry(new Color(122, 82, 48), Language.GetText("Mods.EcosDoAbismo.Tiles.MadeiraViking"));

			DustType = DustID.t_LivingWood;
			HitSound = SoundID.Dig;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}