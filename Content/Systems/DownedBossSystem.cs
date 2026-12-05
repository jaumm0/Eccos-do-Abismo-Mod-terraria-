using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Guarda o progresso do mundo dentro do mod (quais chefes ja foram derrotados).
	/// Os dados persistem no arquivo do mundo e sao sincronizados com clientes
	/// em multiplayer. Novos chefes devem adicionar flags aqui seguindo o padrao.
	/// </summary>
	public class DownedBossSystem : ModSystem
	{
		/// <summary>O Guardiao Esquecido ja foi derrotado neste mundo?</summary>
		public static bool downedGuardiao;

		/// <summary>A Rainha do Vazio ja foi derrotada neste mundo?</summary>
		public static bool downedRainha;

		/// <summary>O Colosso Abissal ja foi derrotado neste mundo?</summary>
		public static bool downedColosso;

		/// <summary>A Origem ja foi derrotada neste mundo?</summary>
		public static bool downedOrigem;

		/// <summary>Zhyros, o Dragão Psiônico, ja foi derrotado neste mundo?</summary>
		public static bool downedZhyros;

		/// <summary>O Buda Celestial ja foi derrotado neste mundo?</summary>
		public static bool downedBudaCelestial;

		/// <summary>Fenrir, o Lobo do Ragnarok, ja foi derrotado neste mundo?</summary>
		public static bool downedFenrir;
		public static bool downedHrodvitnir;
		public static bool downedGuardiaoCelestial;
		public static bool downedJormund;

		/// <summary>O Guardiao Corrompido (mini-chefe do Nucleo do Abismo) ja caiu?</summary>
		public static bool downedGuardiaoCorrompido;

		/// <summary>A Bencao que Caiu (mini-chefe de A Chegada) ja caiu?</summary>
		public static bool downedBencao;

		/// <summary>O Lich Arcano ja foi derrotado neste mundo?</summary>
		public static bool downedLichArcano;

		/// <summary>O Dragão de Jade já foi derrotado neste mundo?</summary>
		public static bool downedDragaoDeJade;

		/// <summary>O Gigante Nórdico já foi derrotado neste mundo?</summary>
		public static bool downedGiganteNordico;

		/// <summary>Odin, o Pai de Todos, já foi derrotado neste mundo?</summary>
		public static bool downedOdin;

		public override void OnWorldLoad() {
			downedGuardiaoCelestial = false;
			downedJormund = false;
			downedHrodvitnir = false;
			downedGuardiao = false;
			downedRainha = false;
			downedColosso = false;
			downedOrigem = false;
			downedZhyros = false;
			downedBudaCelestial = false;
			downedFenrir = false;
			downedGuardiaoCorrompido = false;
			downedBencao = false;
			downedLichArcano = false;
			downedDragaoDeJade = false;
			downedGiganteNordico = false;
			downedOdin = false;
		}

		public override void OnWorldUnload() {
			downedGuardiaoCelestial = false;
			downedJormund = false;
			downedHrodvitnir = false;
			downedGuardiao = false;
			downedRainha = false;
			downedColosso = false;
			downedOrigem = false;
			downedZhyros = false;
			downedBudaCelestial = false;
			downedFenrir = false;
			downedGuardiaoCorrompido = false;
			downedBencao = false;
			downedLichArcano = false;
			downedDragaoDeJade = false;
			downedGiganteNordico = false;
			downedOdin = false;
		}

		public override void SaveWorldData(TagCompound tag) {
			var downed = new List<string>();
			if (downedGuardiaoCelestial) downed.Add("downedGuardiaoCelestial");
			if (downedJormund) downed.Add("downedJormund");
			if (downedHrodvitnir) downed.Add("downedHrodvitnir");
			if (downedGuardiao)
				downed.Add("downedGuardiao");
			if (downedRainha)
				downed.Add("downedRainha");
			if (downedColosso)
				downed.Add("downedColosso");
			if (downedOrigem)
				downed.Add("downedOrigem");
			if (downedZhyros)
				downed.Add("downedZhyros");
			if (downedBudaCelestial)
				downed.Add("downedBudaCelestial");
			if (downedFenrir)
				downed.Add("downedFenrir");
			if (downedGuardiaoCorrompido)
				downed.Add("downedGuardiaoCorrompido");
			if (downedBencao)
				downed.Add("downedBencao");
			if (downedLichArcano)
				downed.Add("downedLichArcano");
			if (downedDragaoDeJade)
				downed.Add("downedDragaoDeJade");
			if (downedGiganteNordico)
				downed.Add("downedGiganteNordico");
			if (downedOdin)
				downed.Add("downedOdin");

			tag["downed"] = downed;
		}

		public override void LoadWorldData(TagCompound tag) {
			var downed = tag.GetList<string>("downed");
			downedGuardiaoCelestial = downed.Contains("downedGuardiaoCelestial");
			downedJormund = downed.Contains("downedJormund");
			downedHrodvitnir = downed.Contains("downedHrodvitnir");
			downedGuardiao = downed.Contains("downedGuardiao");
			downedRainha = downed.Contains("downedRainha");
			downedColosso = downed.Contains("downedColosso");
			downedOrigem = downed.Contains("downedOrigem");
			downedZhyros = downed.Contains("downedZhyros");
			downedBudaCelestial = downed.Contains("downedBudaCelestial");
			downedFenrir = downed.Contains("downedFenrir");
			downedGuardiaoCorrompido = downed.Contains("downedGuardiaoCorrompido");
			downedBencao = downed.Contains("downedBencao");
			downedLichArcano = downed.Contains("downedLichArcano");
			downedDragaoDeJade = downed.Contains("downedDragaoDeJade");
			downedGiganteNordico = downed.Contains("downedGiganteNordico");
			downedOdin = downed.Contains("downedOdin");
		}

		public override void NetSend(BinaryWriter writer) {
			var flags = new BitsByte();
			flags[0] = downedGuardiao;
			flags[1] = downedRainha;
			flags[2] = downedColosso;
			flags[3] = downedOrigem;
			flags[4] = downedZhyros;
			flags[5] = downedBudaCelestial;
			flags[6] = downedFenrir;
			flags[7] = downedHrodvitnir;
			writer.Write((byte)flags);
			writer.Write(downedGuardiaoCelestial);
			writer.Write(downedJormund);
			// BitsByte (8 bits) esta cheio: flags novas vao como bool solto, na
			// MESMA ordem do NetReceive — fora de ordem, o cliente le lixo.
			writer.Write(downedGuardiaoCorrompido);
			writer.Write(downedBencao);
			writer.Write(downedLichArcano);
			writer.Write(downedDragaoDeJade);
			writer.Write(downedGiganteNordico);
			writer.Write(downedOdin);
		}

		public override void NetReceive(BinaryReader reader) {
			BitsByte flags = reader.ReadByte();
			downedHrodvitnir = flags[7];
			downedGuardiao = flags[0];
			downedRainha = flags[1];
			downedColosso = flags[2];
			downedOrigem = flags[3];
			downedZhyros = flags[4];
			downedBudaCelestial = flags[5];
			downedFenrir = flags[6];
			downedGuardiaoCelestial = reader.ReadBoolean();
			downedJormund = reader.ReadBoolean();
			downedGuardiaoCorrompido = reader.ReadBoolean();
			downedBencao = reader.ReadBoolean();
			downedLichArcano = reader.ReadBoolean();
			downedDragaoDeJade = reader.ReadBoolean();
			downedGiganteNordico = reader.ReadBoolean();
			downedOdin = reader.ReadBoolean();
		}
	}
}
