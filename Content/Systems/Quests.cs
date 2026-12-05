using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using EcosDoAbismo.Content.Items.BossItems;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.NPCs.Enemies;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Registro de dados das quests (puro dado, sem lógica). As chaves de texto
	/// vivem em Mods.EcosDoAbismo.Quests.{Key}.Name/.Desc — "lógica" de objetivo
	/// fica em <see cref="QuestGoalType"/>.
	/// </summary>
	public enum QuestGoalType
	{
		/// <summary>Matar GoalCount do NPC TargetId.</summary>
		Kill,
		/// <summary>Coletar GoalCount do item TargetId (conta pilha).</summary>
		Gather,
		/// <summary>Visitar o Interlúnio (condição fixa, TargetId ignorado).</summary>
		VisitInterlunio
	}

	public sealed class QuestDef
	{
		public int Id;
		public string Key;
		public QuestGoalType GoalType;
		public int TargetId;
		public int GoalCount;
		public int RewardItemId;
		public int RewardCount;

		/// <summary>Resumo curto do objetivo, para exibição no diário.</summary>
		public string GoalSummary => GoalType switch {
			QuestGoalType.Kill => $"{GoalCount}x abates",
			QuestGoalType.Gather => $"{GoalCount}x coleção",
			_ => "visita"
		};
	}

	public static class Quests
	{
		// Ids estáveis (persistem no save) — nunca reordenar.
		public const int JardimSonha = 1;
		public const int EcosNoVidro = 2;
		public const int SombraFunduras = 3;
		public const int VozAcordada = 4;
		public const int SentinelaSilenciosa = 5;

		public static readonly QuestDef[] All = new QuestDef[] {
			new QuestDef {
				Id = JardimSonha,
				Key = "JardimSonha",
				GoalType = QuestGoalType.Kill,
				TargetId = ModContent.NPCType<BrotoOco>(),
				GoalCount = 8,
				RewardItemId = ModContent.ItemType<FragmentoDoVazio>(),
				RewardCount = 5
			},
			new QuestDef {
				Id = EcosNoVidro,
				Key = "EcosNoVidro",
				GoalType = QuestGoalType.Gather,
				TargetId = ModContent.ItemType<VidroVivo>(),
				GoalCount = 20,
				RewardItemId = ModContent.ItemType<FragmentoDoVazio>(),
				RewardCount = 15
			},
			new QuestDef {
				Id = SombraFunduras,
				Key = "SombraFunduras",
				GoalType = QuestGoalType.Kill,
				TargetId = ModContent.NPCType<SoldadoEsquecido>(),
				GoalCount = 5,
				RewardItemId = ModContent.ItemType<FragmentoDoVazio>(),
				RewardCount = 25
			},
			new QuestDef {
				Id = VozAcordada,
				Key = "VozAcordada",
				GoalType = QuestGoalType.VisitInterlunio,
				TargetId = 0,
				GoalCount = 1,
				RewardItemId = ItemID.SilverCoin,
				RewardCount = 50
			},
			new QuestDef {
				Id = SentinelaSilenciosa,
				Key = "SentinelaSilenciosa",
				GoalType = QuestGoalType.Kill,
				TargetId = ModContent.NPCType<GuardiaoEsquecido>(),
				GoalCount = 1,
				RewardItemId = ModContent.ItemType<SeloDoGuardiao>(),
				RewardCount = 1
			}
		};

		public static QuestDef Get(int id) {
			foreach (var q in All) {
				if (q.Id == id)
					return q;
			}
			return null;
		}

		/// <summary>Primeira quest ainda não completada nem ativa, em ordem (linha de evolução).</summary>
		public static int NextAvailable(int activeId, HashSet<int> completed) {
			foreach (var q in All) {
				if (q.Id != activeId && !completed.Contains(q.Id))
					return q.Id;
			}
			return 0;
		}
	}
}