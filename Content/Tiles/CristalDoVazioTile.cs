using EcosDoAbismo.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Cristal do Vazio: "minerio" do Abismo. Brilha no escuro e, ao ser minerado,
	/// quebra-se em Fragmentos do Vazio, o material base do mod.
	/// </summary>
	public class CristalDoVazioTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = false;
			Main.tileLighted[Type] = true;
			Main.tileSpelunker[Type] = true; // aparece com a poção Spelunker

			AddMapEntry(new Color(140, 80, 210));

			DustType = DustID.PurpleCrystalShard;
			HitSound = SoundID.Tink;
			MineResist = 2.5f;
			MinPick = 65;
			RegisterItemDrop(ModContent.ItemType<FragmentoDoVazio>());
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 4;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.10f;
			g = 0.03f;
			b = 0.16f;
		}
	}
}