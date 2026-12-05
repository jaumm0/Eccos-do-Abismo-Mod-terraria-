using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco de Minério Rosa Fluorescente: nugget cristalino que brilha no
	/// escuro. A textura é a mesma arte 16×16 do item (fundo vazado), então
	/// cada bloco colocado aparece como o monte de cristais do sprite.
	/// Minérios diferentes NÃO mesclam entre si (cada um mantém seu contorno);
	/// Mescla só com o mesmo minério e com Terra/Pedra/Neve/Gelo vanilla (NordicMergeSystem).
	/// </summary>
	public class MinerioRosaFluorescenteTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true; // emite luz própria (ModifyLight abaixo)
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 3.5f;
			MinPick = 150;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.MinerioRosaFluorescente>());
			AddMapEntry(new Color(255, 46, 147), Language.GetText("Mods.EcosDoAbismo.Tiles.MinerioRosaFluorescente"));

			DustType = DustID.PinkTorch;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Brilho rosa fluorescente do cristal.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.36f;
			g = 0.10f;
			b = 0.24f;
		}
	}
}