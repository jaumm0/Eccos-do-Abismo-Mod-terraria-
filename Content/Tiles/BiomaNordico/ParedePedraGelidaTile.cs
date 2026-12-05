using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Parede de Pedra Gélida: bloco sólido de pedra gelada azulada do
	/// Bioma Nórdico — funciona como tijolo/construção comum.
	/// Textura 54x54 (9 molduras uniformes de 16x16, pitch 18px).
	/// </summary>
	public class ParedePedraGelidaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.ParedePedraGelida>());
			AddMapEntry(new Color(72, 82, 112), Language.GetText("Mods.EcosDoAbismo.Tiles.ParedePedraGelida"));

			DustType = DustID.Ice;
			HitSound = SoundID.Tink;
		}
	}
}