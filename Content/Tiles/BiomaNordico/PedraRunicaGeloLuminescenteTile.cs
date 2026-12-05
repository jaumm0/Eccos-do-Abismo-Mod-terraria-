using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Pedra Rúnica de Gelo Luminescente: pedra nórdica antiga talhada com runas,
	/// com uma runa central de gelo luminescente que emite luz azulada. Bloco
	/// raro/mágico do bioma — o único nórdico que ilumina o entorno.
	/// </summary>
	public class PedraRunicaGeloLuminescenteTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true; // emite luz própria (ModifyLight abaixo)
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.PedraRunicaGeloLuminescente>());
			AddMapEntry(new Color(38, 96, 140), Language.GetText("Mods.EcosDoAbismo.Tiles.PedraRunicaGeloLuminescente"));

			DustType = DustID.Ice;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Luz azul-gelo suave emitida pela runa luminescente.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.08f;
			g = 0.22f;
			b = 0.34f;
		}
	}
}