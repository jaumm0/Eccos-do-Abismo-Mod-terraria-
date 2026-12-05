using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	// Três minérios novos do Niflvar, feitos a partir dos que já existiam:
	// Prata Glacial (do Estanho Nórdico), Rubi de Brasa (do Âmbar Nórdico) e Ametista Rúnica (da Mangnita Azul).

	public abstract class MinerioNordicoTile : ModTile
	{
		protected abstract int Drop { get; }
		protected abstract Color Mapa { get; }
		protected abstract int Poeira { get; }
		protected abstract Vector3 Luz { get; }
		protected virtual int Picareta => 65; // nível 5: só depois do Lich Arcano (ver NiveisDosMinerios)

		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = true;
			Main.tileMergeDirt[Type] = true;
			Main.tileSpelunker[Type] = true;
			Main.tileOreFinderPriority[Type] = 420;
			TileID.Sets.Ore[Type] = true;
			TileID.Sets.ChecksForMerge[Type] = true;
			MineResist = 3f;
			MinPick = Picareta;
			RegisterItemDrop(Drop);
			AddMapEntry(Mapa, CreateMapEntryName());
			DustType = Poeira;
			HitSound = SoundID.Tink;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = Luz.X; g = Luz.Y; b = Luz.Z;
		}
	}

	public class PrataGlacialTile : MinerioNordicoTile
	{
		protected override int Drop => ModContent.ItemType<Items.Placeable.BiomaNordico.PrataGlacial>();
		protected override Color Mapa => new Color(150, 220, 235);
		protected override int Poeira => DustID.IceTorch;
		protected override Vector3 Luz => new Vector3(0.10f, 0.22f, 0.30f);
	}

	public class RubiDeBrasaTile : MinerioNordicoTile
	{
		protected override int Drop => ModContent.ItemType<Items.Placeable.BiomaNordico.RubiDeBrasa>();
		protected override Color Mapa => new Color(210, 40, 40);
		protected override int Poeira => DustID.Torch;
		protected override Vector3 Luz => new Vector3(0.32f, 0.08f, 0.04f);
	}

	public class AmetistaRunicaTile : MinerioNordicoTile
	{
		protected override int Drop => ModContent.ItemType<Items.Placeable.BiomaNordico.AmetistaRunica>();
		protected override Color Mapa => new Color(150, 70, 220);
		protected override int Poeira => DustID.PurpleTorch;
		protected override Vector3 Luz => new Vector3(0.22f, 0.08f, 0.32f);
	}

	/// <summary>Espalha os minérios nórdicos (os 4 antigos e os 3 novos) pela pedra do Niflvar.</summary>
	public static class MineriosNordicos
	{
		public static void Gerar(int x0, int x1, int y0, int y1) {
			int[] pedras = {
				ModContent.TileType<PedraNordicaTile>(), ModContent.TileType<PedraNordicaEscuraTile>(),
				ModContent.TileType<PedraNordicaComNeveTile>(), ModContent.TileType<NeveNordicaTile>(), TileID.Stone, TileID.SnowBlock, TileID.IceBlock,
			};
			(int tipo, int veios, int tamanho)[] minerios = {
				(ModContent.TileType<EstanhoNordicoTile>(), 60, 6),
				(ModContent.TileType<AmbarNordicoTile>(), 45, 5),
				(ModContent.TileType<MangnitaAzulTile>(), 45, 5),
				(ModContent.TileType<MinerioCriptonitaTile>(), 40, 5),
				(ModContent.TileType<PrataGlacialTile>(), 35, 5),
				(ModContent.TileType<RubiDeBrasaTile>(), 30, 5),
				(ModContent.TileType<AmetistaRunicaTile>(), 30, 5),
			};
			int area = (x1 - x0) * (y1 - y0) / 40000 + 1;
			foreach (var (tipo, veios, tamanho) in minerios)
				for (int n = 0; n < veios * area / 4 + 6; n++) {
					int x = WorldGen.genRand.Next(x0 + 5, x1 - 5), y = WorldGen.genRand.Next(y0, y1);
					if (!WorldGen.InWorld(x, y, 10) || !Main.tile[x, y].HasTile || System.Array.IndexOf(pedras, (int)Main.tile[x, y].TileType) < 0) continue;
					int raio = tamanho + WorldGen.genRand.Next(-1, 3);
					for (int dx = -raio; dx <= raio; dx++)
						for (int dy = -raio; dy <= raio; dy++) {
							if (dx * dx + dy * dy > raio * raio * WorldGen.genRand.NextFloat(0.4f, 1f)) continue;
							Tile t = Main.tile[x + dx, y + dy];
							if (t.HasTile && System.Array.IndexOf(pedras, (int)t.TileType) >= 0) t.TileType = (ushort)tipo;
						}
				}
		}
	}
}
