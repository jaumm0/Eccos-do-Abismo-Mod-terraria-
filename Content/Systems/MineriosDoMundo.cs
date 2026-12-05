using System;
using System.IO;
using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Níveis dos minérios do mod, do mais fraco ao melhor, no espírito do Terraria (picareta mínima + travas de chefe):
	///   1 · Estanho Nórdico (neve, raso) e Magnetita (mundo todo, raso) ........................ picareta 35
	///   2 · Âmbar Nórdico (cavernas da neve) e Frostbite (gelo das cavernas) .................. picareta 45 / 50
	///   3 · Mangnita Azul (cavernas do mundo todo) ............................................ picareta 55
	///   4 · Minério Azul Brilhante (cavernas fundas) — só depois de derrotar o Hrodvitnir ...... picareta 60
	///   5 · Prata Glacial, Rubi de Brasa, Ametista Rúnica e Esmeralda Nórdica — só depois do Lich Arcano. picareta 65
	///   6 · Minério Rosa Fluorescente (profundezas) — Hardmode e depois do Gigante Nórdico ...... picareta 150
	/// Os níveis travados nem aparecem no mundo principal até a trava cair: quando o chefe morre (ou o Hardmode chega),
	/// os veios nascem nas cavernas com um aviso no chat, como os minérios do Hardmode no Terraria. Em Niflvar eles
	/// já existem desde a criação, mas a picareta não os quebra (nem explosivos) até a trava cair.
	/// </summary>
	public static class NiveisDosMinerios
	{
		public static bool Nivel4 => DownedBossSystem.downedHrodvitnir;
		public static bool Nivel5 => DownedBossSystem.downedLichArcano;
		public static bool Nivel6 => DownedBossSystem.downedOdin;

		/// <summary>Este tile de minério já pode ser quebrado?</summary>
		public static bool Liberado(int tipo) {
			if (tipo == ModContent.TileType<MinerioAzulBrilhanteTile>()) return Nivel4;
			if (tipo == ModContent.TileType<PrataGlacialTile>() || tipo == ModContent.TileType<RubiDeBrasaTile>()
				|| tipo == ModContent.TileType<AmetistaRunicaTile>() || tipo == ModContent.TileType<MinerioCriptonitaTile>()) return Nivel5;
			if (tipo == ModContent.TileType<MinerioRosaFluorescenteTile>()) return Nivel6;
			return true;
		}
	}

	/// <summary>A trava: picareta e explosivos não quebram um minério de nível ainda não liberado.</summary>
	public class TravaDosMinerios : GlobalTile
	{
		public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged) => NiveisDosMinerios.Liberado(type);
		public override bool CanExplode(int i, int j, int type) => NiveisDosMinerios.Liberado(type);
	}

	/// <summary>Espalha os minérios pelo mundo principal: os níveis 1–3 no primeiro carregamento (mundos novos e
	/// antigos) e cada nível travado quando a sua trava cai. Guarda no mundo o que já foi gerado.</summary>
	public class MineriosDoMundo : ModSystem
	{
		private static bool base_, n4, n5, n6;

		public override void OnWorldLoad() => base_ = n4 = n5 = n6 = false;
		public override void OnWorldUnload() => base_ = n4 = n5 = n6 = false;

		public override void SaveWorldData(TagCompound tag) {
			tag["mineriosBase"] = base_; tag["minerios4"] = n4; tag["minerios5"] = n5; tag["minerios6"] = n6;
		}
		public override void LoadWorldData(TagCompound tag) {
			base_ = tag.GetBool("mineriosBase"); n4 = tag.GetBool("minerios4"); n5 = tag.GetBool("minerios5"); n6 = tag.GetBool("minerios6");
		}

		public override void PostUpdateWorld() {
			if (Main.netMode == NetmodeID.MultiplayerClient || SubworldSystem.AnyActive()) return;
			if (!base_) { base_ = true; GerarBase(); }
			if (!n4 && NiveisDosMinerios.Nivel4) { n4 = true; GerarNivel4(); Avisar("Mods.EcosDoAbismo.Misc.Minerios4", new Color(90, 170, 255)); }
			if (!n5 && NiveisDosMinerios.Nivel5) { n5 = true; GerarNivel5(); Avisar("Mods.EcosDoAbismo.Misc.Minerios5", new Color(170, 210, 255)); }
			if (!n6 && NiveisDosMinerios.Nivel6) { n6 = true; GerarNivel6(); Avisar("Mods.EcosDoAbismo.Misc.Minerios6", new Color(255, 90, 170)); }
		}

		private static void Avisar(string chave, Color cor) {
			if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(NetworkText.FromKey(chave), cor);
			else Main.NewText(Language.GetTextValue(chave), cor);
		}

		// ------------------------------------------------------------ o que cada veio pode substituir
		private static bool Neve(int t) => t == TileID.SnowBlock || t == TileID.IceBlock || t == TileID.CorruptIce || t == TileID.FleshIce || t == TileID.HallowedIce;
		private static bool Gelo(int t) => t == TileID.IceBlock || t == TileID.CorruptIce || t == TileID.FleshIce || t == TileID.HallowedIce;
		private static bool Pedra(int t) => t == TileID.Stone || t == TileID.Ebonstone || t == TileID.Crimstone || t == TileID.Pearlstone;
		private static bool Raso(int t) => t == TileID.Stone || t == TileID.Dirt || t == TileID.ClayBlock;
		private static bool Lama(int t) => t == TileID.Mud;
		private static bool Inferno(int t) => t == TileID.Stone || t == TileID.Ash;

		private static float Escala => Main.maxTilesX / 4200f;
		private static int Superficie => (int)Main.worldSurface;
		private static int Rocha => (int)Main.rockLayer;
		private static int Inferior => Main.UnderworldLayer;

		private static void GerarBase() {
			Espalhar(ModContent.TileType<EstanhoNordicoTile>(), 70, 3, 5, Superficie, Rocha + 60, Neve);
			Espalhar(ModContent.TileType<MagnetitaTile>(), 110, 2, 4, Superficie + 10, Rocha, Raso);
			Espalhar(ModContent.TileType<AmbarNordicoTile>(), 55, 3, 5, Rocha, Inferior - 200, Neve);
			Espalhar(ModContent.TileType<FrostbiteTile>(), 55, 3, 5, Superficie + 20, Inferior - 200, Gelo);
			Espalhar(ModContent.TileType<MangnitaAzulTile>(), 90, 2, 4, Rocha, Inferior - 150, Pedra);
		}

		private static void GerarNivel4() =>
			Espalhar(ModContent.TileType<MinerioAzulBrilhanteTile>(), 85, 2, 4, (Rocha + Inferior) / 2, Inferior - 80, Pedra);

		private static void GerarNivel5() {
			Espalhar(ModContent.TileType<PrataGlacialTile>(), 50, 3, 4, Rocha, Inferior - 150, Neve);
			Espalhar(ModContent.TileType<RubiDeBrasaTile>(), 60, 2, 4, Inferior - 220, Inferior + 30, Inferno);
			Espalhar(ModContent.TileType<AmetistaRunicaTile>(), 60, 2, 4, Rocha + 100, Inferior - 100, Pedra);
			Espalhar(ModContent.TileType<MinerioCriptonitaTile>(), 55, 2, 4, Rocha, Inferior - 120, Lama);
		}

		private static void GerarNivel6() =>
			Espalhar(ModContent.TileType<MinerioRosaFluorescenteTile>(), 75, 2, 4, Rocha + (Inferior - Rocha) / 2, Inferior - 40, Pedra);

		/// <summary>Procura <paramref name="veios"/> pontos (no máximo muitas tentativas) num bloco que o minério pode
		/// substituir e cresce um veio irregular ali, trocando só os blocos permitidos.</summary>
		private static void Espalhar(int tipo, int veios, int rMin, int rMax, int yMin, int yMax, Func<int, bool> pode) {
			var rand = WorldGen.genRand;
			int alvo = (int)(veios * Escala), feitos = 0;
			yMin = Utils.Clamp(yMin, 40, Main.maxTilesY - 40); yMax = Utils.Clamp(yMax, yMin + 1, Main.maxTilesY - 40);
			for (int tent = 0; tent < alvo * 60 && feitos < alvo; tent++) {
				int x = rand.Next(60, Main.maxTilesX - 60), y = rand.Next(yMin, yMax);
				Tile t = Main.tile[x, y];
				if (!t.HasTile || !pode(t.TileType)) continue;
				int r = rand.Next(rMin, rMax + 1);
				Veio(x, y, r, tipo, pode);
				feitos++;
			}
		}

		/// <summary>Veio em forma de caminhada: alguns discos pequenos encadeados, como os minérios do Terraria.</summary>
		private static void Veio(int x, int y, int r, int tipo, Func<int, bool> pode) {
			var rand = WorldGen.genRand;
			float px = x, py = y, ang = rand.NextFloat(MathHelper.TwoPi);
			int passos = rand.Next(3, 6), x0 = x, x1 = x, y0 = y, y1 = y;
			for (int s = 0; s < passos; s++) {
				float raio = r * rand.NextFloat(0.5f, 1f);
				for (int dx = -r; dx <= r; dx++)
					for (int dy = -r; dy <= r; dy++) {
						if (dx * dx + dy * dy > raio * raio) continue;
						int tx = (int)px + dx, ty = (int)py + dy;
						if (!WorldGen.InWorld(tx, ty, 20)) continue;
						Tile t = Main.tile[tx, ty];
						if (!t.HasTile || !pode(t.TileType)) continue;
						t.TileType = (ushort)tipo;
						x0 = Math.Min(x0, tx); x1 = Math.Max(x1, tx); y0 = Math.Min(y0, ty); y1 = Math.Max(y1, ty);
					}
				ang += rand.NextFloat(-0.9f, 0.9f);
				px += (float)Math.Cos(ang) * r * 0.8f; py += (float)Math.Sin(ang) * r * 0.6f;
			}
			WorldGen.RangeFrame(x0 - 1, y0 - 1, x1 + 1, y1 + 1);
			if (Main.netMode == NetmodeID.Server)
				NetMessage.SendTileSquare(-1, x0 - 1, y0 - 1, x1 - x0 + 3, y1 - y0 + 3);
		}
	}
}
