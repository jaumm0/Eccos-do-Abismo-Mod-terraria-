using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco de Frostbite: nugget azul gelo com frio próprio. A textura é a
	/// mesma arte 16×16 do item (fundo vazado), então cada bloco colocado
	/// aparece como o monte de minério do sprite.
	/// Minérios diferentes NÃO mesclam entre si (cada um mantém seu contorno);
	/// Mescla só com o mesmo minério e com Terra/Pedra/Neve/Gelo vanilla (NordicMergeSystem).
	/// </summary>
	public class FrostbiteTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true; // brilho gélido sutil (ModifyLight abaixo)
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.5f;
			MinPick = 50;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.Frostbite>());
			AddMapEntry(new Color(110, 168, 220), Language.GetText("Mods.EcosDoAbismo.Tiles.Frostbite"));

			DustType = DustID.BlueTorch;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Frio visível: brilho azul bem sutil ao redor do bloco.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.05f;
			g = 0.13f;
			b = 0.24f;
		}
	}
}