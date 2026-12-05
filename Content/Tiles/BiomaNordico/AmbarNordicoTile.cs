using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco de Âmbar Nórdico: nugget dourado caramelo queimado, com brilho
	/// morno de resina fossilizada. A textura é a mesma arte 16×16 do item
	/// (fundo vazado), então cada bloco colocado aparece como o monte de
	/// minério do sprite.
	/// Minérios diferentes NÃO mesclam entre si (cada um mantém seu contorno);
	/// Mescla só com o mesmo minério e com Terra/Pedra/Neve/Gelo vanilla (NordicMergeSystem).
	/// </summary>
	public class AmbarNordicoTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true; // brilho morno de âmbar (ModifyLight abaixo)
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.5f;
			MinPick = 45;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.AmbarNordico>());
			AddMapEntry(new Color(206, 140, 40), Language.GetText("Mods.EcosDoAbismo.Tiles.AmbarNordico"));

			DustType = DustID.GoldFlame;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Resina fossilizada: brilho morno bem sutil (bem mais fraco que a
		// criptonita — âmbar só "aquece" o entorno).
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.22f;
			g = 0.12f;
			b = 0.04f;
		}
	}
}