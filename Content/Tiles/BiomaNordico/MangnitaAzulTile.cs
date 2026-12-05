using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Minério Mangnita Azul colocado: bloco 16x16 com MERGE vanilla
	/// (mesmo sistema do Minério Azul Brilhante e dos blocos nórdicos).
	/// Minado, devolve o item MangnitaAzul (que é o próprio colocável).
	/// </summary>
	public class MangnitaAzulTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;             // colide: dá para pisar
			Main.tileLighted[Type] = true;           // o cristal brilha no escuro
			Main.tileMergeDirt[Type] = true;         // participa do merge
			TileID.Sets.ChecksForMerge[Type] = true; // recalcula moldura com vizinhos

			MineResist = 2.0f;
			MinPick = 55;

			RegisterItemDrop(ModContent.ItemType<Items.Materials.MangnitaAzul>());
			AddMapEntry(new Color(40, 110, 235), Language.GetText("Mods.EcosDoAbismo.Tiles.MangnitaAzul"));

			DustType = DustID.Ice;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// Brilho azul do cristal de Mangnita.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.08f;
			g = 0.22f;
			b = 0.42f;
		}
	}
}