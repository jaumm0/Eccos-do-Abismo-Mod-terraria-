using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco de Minério Criptonita: nugget verde radioativo que brilha no
	/// escuro. A textura é a mesma arte 16×16 do item (fundo vazado), então
	/// cada bloco colocado aparece como o monte de minério do sprite.
	/// Minérios diferentes NÃO mesclam entre si (cada um mantém seu contorno);
	/// Mescla só com o mesmo minério e com Terra/Pedra/Neve/Gelo vanilla (NordicMergeSystem).
	/// </summary>
	public class MinerioCriptonitaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true; // emite luz própria (ModifyLight abaixo)
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 3.0f;
			MinPick = 65;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.MinerioCriptonita>());
			AddMapEntry(new Color(72, 190, 88), Language.GetText("Mods.EcosDoAbismo.Tiles.MinerioCriptonita"));

			DustType = DustID.GreenTorch;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Brilho verde radioativo da criptonita.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.10f;
			g = 0.36f;
			b = 0.16f;
		}
	}
}