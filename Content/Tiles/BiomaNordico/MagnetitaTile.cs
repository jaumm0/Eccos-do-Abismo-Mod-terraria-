using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Minério Magnetita colocado: bloco 16x16 com MERGE vanilla
	/// (mesmo sistema do MangnitaAzul e dos blocos nórdicos).
	/// Minado, devolve o item Magnetita (que é o próprio colocável).
	/// </summary>
	public class MagnetitaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;             // colide: dá para pisar
			Main.tileMergeDirt[Type] = true;         // participa do merge
			TileID.Sets.ChecksForMerge[Type] = true; // recalcula moldura com vizinhos

			MineResist = 1.0f;
			MinPick = 35;

			RegisterItemDrop(ModContent.ItemType<Items.Materials.Magnetita>());
			AddMapEntry(new Color(72, 72, 78), Language.GetText("Mods.EcosDoAbismo.Tiles.Magnetita"));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}