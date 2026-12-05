using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Runa de Pedra Azul Luminosa: pedra azul-viva talhada com runas menores
	/// e a runa central incandescente em azul-gelo. Bloco mágico raro do bioma
	/// — emite luz azul mais forte que a Pedra Rúnica de Gelo.
	/// </summary>
	public class RunaPedraAzulLuminosaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true; // emite luz própria (ModifyLight abaixo)
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.RunaPedraAzulLuminosa>());
			AddMapEntry(new Color(30, 90, 200), Language.GetText("Mods.EcosDoAbismo.Tiles.RunaPedraAzulLuminosa"));

			DustType = DustID.Ice;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Luz azul mágica mais intensa que a da Pedra Rúnica de Gelo.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.10f;
			g = 0.28f;
			b = 0.48f;
		}
	}
}