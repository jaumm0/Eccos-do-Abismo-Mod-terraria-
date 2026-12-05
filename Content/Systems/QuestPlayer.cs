using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Estado de quests do jogador: uma quest ativa por vez (linha evolutiva),
	/// progresso simples e conjunto de concluídas — tudo persistido.
	/// </summary>
	public class QuestPlayer : ModPlayer
	{
		/// <summary>Quest atualmente aceita (0 = nenhuma).</summary>
		public int ActiveQuestId;

		/// <summary>Progresso do objetivo atual (abates/itens/visita).</summary>
		public int Progress;

		public HashSet<int> Completed = new HashSet<int>();

		public static QuestPlayer Get(Player player) => player.GetModPlayer<QuestPlayer>();

		/// <summary>Objetivo já atingido? (pronto para entregar)</summary>
		public bool Ready {
			get {
				var def = Quests.Get(ActiveQuestId);
				return def != null && Progress >= def.GoalCount;
			}
		}

		/// <summary>Aceita a próxima quest disponível. Retorna o Id aceito (0 = nada a aceitar).</summary>
		public int AcceptNext() {
			if (ActiveQuestId != 0)
				return 0;

			int next = Quests.NextAvailable(0, Completed);
			if (next == 0)
				return 0;

			ActiveQuestId = next;
			Progress = 0;
			return next;
		}

		/// <summary>Entrega recompensa e marca como concluída. Retorna a quest entregue (null se não pronta).</summary>
		public QuestDef TurnIn() {
			var def = Quests.Get(ActiveQuestId);
			if (def == null || Progress < def.GoalCount)
				return null;

			Completed.Add(def.Id);
			ActiveQuestId = 0;
			Progress = 0;

			if (!Main.dedServ)
				Player.QuickSpawnItem(Player.GetSource_FromThis(), def.RewardItemId, def.RewardCount);

			return def;
		}

		/// <summary>Soma progresso (abates/coleções); avisa quando a quest fica pronta.</summary>
		public void AddProgress(int amount) {
			var def = Quests.Get(ActiveQuestId);
			if (def == null || Progress >= def.GoalCount)
				return;

			Progress += amount;

			if (Progress >= def.GoalCount && Player.whoAmI == Main.myPlayer) {
				// Sinal sonoro leve: o canto do Ressonário.
				Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.Grab, Player.Center);
			}
		}

		public override void PreUpdate() {
			// Diário abre com a tecla configurada (padrão: J).
			if (QuestSystem.JournalKey?.JustPressed == true)
				QuestSystem.ToggleJournal();
		}

		/// <summary>Quests de coleta: creditadas na hora do pickup.</summary>
		public override bool OnPickup(Item item) {
			QuestSystem.NotifyPickup(Player, item);
			return true;
		}

		public override void SaveData(Terraria.ModLoader.IO.TagCompound tag) {
			tag["questActive"] = ActiveQuestId;
			tag["questProgress"] = Progress;
			tag["questCompleted"] = new List<int>(Completed);
		}

		public override void LoadData(Terraria.ModLoader.IO.TagCompound tag) {
			ActiveQuestId = tag.GetInt("questActive");
			Progress = tag.GetInt("questProgress");
			Completed = new HashSet<int>(tag.GetList<int>("questCompleted"));
		}
	}
}