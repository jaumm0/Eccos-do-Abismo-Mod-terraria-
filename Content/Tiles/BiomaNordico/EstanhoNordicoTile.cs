using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco de Estanho Nórdico: nugget prateado metálico. A textura é a
	/// mesma arte 16×16 do item (fundo vazado), então cada bloco colocado
	/// aparece como o monte de minério do sprite.
	/// Minérios diferentes NÃO mesclam entre si (cada um mantém seu contorno);
	/// Mescla só com o mesmo minério e com Terra/Pedra/Neve/Gelo vanilla (NordicMergeSystem).
	/// </summary>
	public class EstanhoNordicoTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.0f;
			MinPick = 35;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.EstanhoNordico>());
			AddMapEntry(new Color(158, 168, 184), Language.GetText("Mods.EcosDoAbismo.Tiles.EstanhoNordico"));

			DustType = DustID.Silver;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}