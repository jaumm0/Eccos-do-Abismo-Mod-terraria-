using EcosDoAbismo.Content.Items.Placeable;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Bloco da Iluminação: raro, entalhado com a mandala do despertar.
	/// Os núcleos das ilhas do Jardim o guardam — a memória física do chefe.
	/// </summary>
	public class BlocoDaIluminacaoTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;
			Main.tileMergeDirt[Type] = true;

			MineResist = 1.4f;
			MinPick = 70;

			AddMapEntry(new Color(255, 236, 150), Language.GetText("Mods.EcosDoAbismo.Tiles.BlocoDaIluminacao"));

			DustType = DustID.GoldCoin;
			HitSound = SoundID.Item8;
			RegisterItemDrop(ModContent.ItemType<BlocoDaIluminacao>());
		}

		// O mais luminoso do bioma: a mandala nunca apaga de vez.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.6f + 0.3f * (float)System.Math.Sin((i * 3 + j * 9 + Main.GameUpdateCount) * 0.05f);
			r = 0.75f * pulse;
			g = 0.60f * pulse;
			b = 0.25f * pulse;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}