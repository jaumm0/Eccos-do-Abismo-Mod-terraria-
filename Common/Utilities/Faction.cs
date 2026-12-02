using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace EcosDoAbismo.Common.Utilities
{
	/// <summary>
	/// Registro central de IDENTIDADE VISUAL por facção (revisão visual v1.0).
	/// Regra do projeto: nada de roxo-único — cada facção tem par (cor de glow,
	/// dust temático); tudo que brilha, morre ou é segurado consulta aqui em vez
	/// de inventar cor inline. Chave = <see cref="ModType.Name"/> do item/NPC.
	/// </summary>
	public static class Faction
	{
		// Facções: Vazio (roxo-assinatura), Abismo (cristal azul-frio),
		// Jardim (vidro-verde), Rainha (marfim), Colosso (âmbar-forja),
		// Chegada (âmbar-pó), Interlúnio (prata-lunar), Origem (marfim+vazio).
		private struct Mark
		{
			public readonly Color Glow;
			public readonly int Dust;

			public Mark(Color glow, int dust) {
				Glow = glow;
				Dust = dust;
			}
		}

		// ---------- Facções (constantes reutilizáveis no conteúdo) ----------
		public static readonly Color Abismo = Palette.Crystal;
		/// <summary>Glow do Vazio: assinatura do mod, reservada à linha do Vazio.</summary>
		public static readonly Color Vazio = Palette.VoidCore;

		// ---------- Registro de itens (nome do ModItem) ----------
		private static readonly Dictionary<string, Mark> Items = new Dictionary<string, Mark> {
			// Abismo — pedra + cristal azul-frio
			{ "EspadaDoVazio", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "MachadoAbissal", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "RifleDoVazio", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "GrimorioDoVazio", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "CajadoDoGuardiao", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "CajadoDosEsquecidos", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "SeloDoGuardiao", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "SacoDoGuardiao", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "OlhoAbissal", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "PedraAbissal", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },

			// Jardim — vidro verde-orgânico
			{ "PunhalDeVidro", new Mark(Palette.GlassBloom, DustID.Grass) },
			{ "VidroVivo", new Mark(Palette.GlassBloom, DustID.Grass) },

			// Rainha — marfim-seda
			{ "SedaDoVazio", new Mark(Palette.RainhaIvory, DustID.Web) },
			{ "ChamadoDaRainha", new Mark(Palette.RainhaIvory, DustID.Web) },
			{ "SacoDaRainha", new Mark(Palette.RainhaIvory, DustID.Web) },

			// Colosso — pedra + âmbar de forja
			{ "NucleoFundido", new Mark(Palette.ForjaEmber, DustID.Torch) },
			{ "SacoDoColosso", new Mark(Palette.ForjaEmber, DustID.Torch) },

			// Chegada — pó âmbar vivo
			{ "FuzilDaChegada", new Mark(Palette.ChegadaEmber, DustID.AmberBolt) },
			{ "FoiceDaChegada", new Mark(Palette.ChegadaEmber, DustID.AmberBolt) },
			{ "PoDaChegada", new Mark(Palette.ChegadaEmber, DustID.AmberBolt) },
			{ "PedraDaChegada", new Mark(Palette.ChegadaEmber, DustID.AmberBolt) },

			// Interlúnio — prata-lunar
			{ "SininhoDoSilencio", new Mark(Palette.InterlunioPrata, DustID.SnowflakeIce) },

			// Vazio — energia assinatura (itens do bioma/Vazio puro)
			{ "FragmentoDoVazio", new Mark(Palette.VoidCore, DustID.PurpleCrystalShard) },
			{ "ArcoDoEclipse", new Mark(Palette.VoidCore, DustID.PurpleCrystalShard) },
			{ "CajadoDoColapso", new Mark(Palette.VoidCore, DustID.PurpleCrystalShard) },
			{ "CoracaoDoVazio", new Mark(Palette.VoidCore, DustID.PurpleCrystalShard) },
			{ "NucleoInstavel", new Mark(Palette.VoidCore, DustID.PurpleCrystalShard) },

			// Origem — marfim cósmico com canal violeta (linha final)
			{ "FragmentoDaOrigem", new Mark(Palette.RainhaIvory, DustID.Shadowflame) },
			{ "SeloDaOrigem", new Mark(Palette.RainhaIvory, DustID.Shadowflame) },
			{ "SacoDaOrigem", new Mark(Palette.RainhaIvory, DustID.Shadowflame) },
			{ "CoracaoDaOrigem", new Mark(Palette.RainhaIvory, DustID.Shadowflame) },
			{ "EcoCapuz", new Mark(Palette.RainhaIvory, DustID.Shadowflame) },
			{ "EcoPeitoral", new Mark(Palette.RainhaIvory, DustID.Shadowflame) },
			{ "EcoPernas", new Mark(Palette.RainhaIvory, DustID.Shadowflame) },

			// Iluminação — linha celestial do Buda (ouro-solar)
			{ "FragmentoDaIluminacao", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "EssenciaDeLuz", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "LotoEterno", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "CristalCelestial", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "EstilhacoSolar", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "ChamaDaIluminacao", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "SeloDoLoto", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "LaminaDaIluminacao", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "ArcoDosMilSois", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "TridenteDoEquilibrio", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "CajadoDoLotoCelestial", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "OrbeDaCompaxao", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "CoroaCelestial", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "MantoDaCompaxao", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "GrevasCelestiais", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "NucleoDaIluminacao", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "SementeDoLoto", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "OlhoCelestial", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
			{ "CoracaoDoBuda", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
		};

		// ---------- Registro de NPCs (nome do ModNPC) ----------
		private static readonly Dictionary<string, Mark> Npcs = new Dictionary<string, Mark> {
			{ "GuardiaoEsquecido", new Mark(Palette.Crystal, DustID.BlueCrystalShard) },
			{ "RainhaDoVazio", new Mark(Palette.RainhaIvory, DustID.Web) },
			{ "ColossoAbissal", new Mark(Palette.ForjaEmber, DustID.Torch) },
			{ "AOrigem", new Mark(Palette.RainhaIvory, DustID.Shadowflame) },
			{ "BudaCelestial", new Mark(Palette.Iluminacao, DustID.GoldCoin) },
		};

		/// <summary>Busca o par (glow, dust) de um item por nome; false se o item não tem identidade própria.</summary>
		public static bool TryGetItem(string itemName, out Color glow, out int dustType) {
			if (itemName != null && Items.TryGetValue(itemName, out Mark m)) {
				glow = m.Glow;
				dustType = m.Dust;
				return true;
			}
			glow = default;
			dustType = 0;
			return false;
		}

		/// <summary>Dust de morte/ataque de um NPC do mod; fallback = energia do Vazio.</summary>
		public static int NpcDust(NPC npc) {
			string name = npc.ModNPC?.Name;
			if (name != null && Npcs.TryGetValue(name, out Mark m))
				return m.Dust;
			return DustID.Demonite;
		}
	}
}