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
	/// Pilar Nórdico de Gelo Robusto: pilar decorativo 2x4 — arte original
	/// veio em 22x50 (conteúdo útil 14x42), encaixada sem reescala em
	/// 32x64, centrada. Fuste de gelo luminescente que emite luz azulada.
	/// Textura 32x64 em 8 molduras 16x16 (sheet 34x70, pitch 18px).
	/// </summary>
	public class PilarNordicoGeloRobustoTile : ModTile
	{
		public override void SetStaticDefaults() {
			// Não-sólido (decorativo): o jogador atravessa.
			Main.tileFrameImportant[Type] = true; // essencial p/ TileObjectData
			Main.tileNoAttach[Type] = true;
			Main.tileLighted[Type] = true; // emite luz própria (ModifyLight abaixo)

			MineResist = 1.5f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.PilarNordicoGeloRobusto>());
			AddMapEntry(new Color(120, 150, 190), Language.GetText("Mods.EcosDoAbismo.Tiles.PilarNordicoGeloRobusto"));

			DustType = DustID.Ice;
			HitSound = SoundID.Tink;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.Width = 2;
			TileObjectData.newTile.Height = 4;
			TileObjectData.newTile.Origin = new Point16(0, 3);
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, 1, 0);
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16 };
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.addTile(Type);
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		// O fuste de gelo luminescente emite luz azul-gelo suave.
		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.10f;
			g = 0.22f;
			b = 0.38f;
		}
	}
}