using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Bloco de Tronco Yggdrasil: tora bruta da Árvore-Mãe — casca clara
	/// com cipós verdes serpenteando até o miolo de anéis dourados.
	/// </summary>
	public class TroncoYggdrasilTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.TroncoYggdrasil>());
			AddMapEntry(new Color(128, 96, 56), Language.GetText("Mods.EcosDoAbismo.Tiles.TroncoYggdrasil"));

			DustType = DustID.WoodFurniture;
			HitSound = SoundID.Dig;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}