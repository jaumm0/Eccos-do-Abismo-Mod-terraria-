using EcosDoAbismo.Content.Items.Placeable;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Vidro Vivo: bloco translúcido do Jardim Adormecido. Cresce como cicatriz
	/// de resina sobre cavernas antigas — dentro dele, luz verde dorme.
	/// Mineração livre (bioma early-game); ilumina levemente por conta própria.
	/// </summary>
	public class VidroVivoTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;

			AddMapEntry(new Color(74, 140, 112));

			DustType = DustID.Glass;
			HitSound = SoundID.Shatter;
			MineResist = 0.5f; // acessível desde o início do jogo
			RegisterItemDrop(ModContent.ItemType<VidroVivo>());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.55f + 0.15f * (float)System.Math.Sin((i * 7 + j * 13 + Main.GameUpdateCount) * 0.05f);
			r = 0.10f * pulse;
			g = 0.34f * pulse;
			b = 0.26f * pulse;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}