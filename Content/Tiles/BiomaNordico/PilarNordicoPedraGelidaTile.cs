using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Pilar Nórdico de Pedra Gélida: objeto decorativo 2x3 (2 tiles de largura,
	/// 3 de altura) no estilo dos móveis/estátuas — ancorado no chão, quebra
	/// inteiro e derruba 1 item. Textura 32x48 fatiada em 6 molduras 16x16
	/// (sheet 34x52, pitch 18px com CoordinatePadding 2).
	/// </summary>
	public class PilarNordicoPedraGelidaTile : ModTile
	{
		public override void SetStaticDefaults() {
			// Sólido (estrutura de verdade, como um bloco): bloqueia passagem
			// e dá pra andar em cima — com colisão nas 3 camadas de altura.
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileFrameImportant[Type] = true; // essencial p/ TileObjectData
			Main.tileNoAttach[Type] = true;

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.PilarNordicoPedraGelida>());
			AddMapEntry(new Color(110, 115, 140), Language.GetText("Mods.EcosDoAbismo.Tiles.PilarNordicoPedraGelida"));

			DustType = DustID.Ice;
			HitSound = SoundID.Tink;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.Width = 2;
			TileObjectData.newTile.Height = 3;
			TileObjectData.newTile.Origin = new Point16(0, 2);
			// Base com 1 bloco de apoio basta (o pilar ocupa 2 de largura,
			// mas pode balançar apoiado em um só lado).
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, 1, 0);
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.addTile(Type);
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}