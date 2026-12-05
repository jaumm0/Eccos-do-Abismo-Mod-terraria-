using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Hub do sistema de quests: recebe notificações (abates, visitas) e hospeda
	/// o Diário (UI) aberto pela tecla configurada (padrão: J).
	/// </summary>
	public class QuestSystem : ModSystem
	{
		/// <summary>Chamado por <see cref="EcosGlobalNPC.OnKill"/> para creditar abates.</summary>
		public static void NotifyKill(NPC npc) {
			for (int i = 0; i < Main.maxPlayers; i++) {
				Player p = Main.player[i];
				if (!p.active)
					continue;

				var qp = QuestPlayer.Get(p);
				var def = Quests.Get(qp.ActiveQuestId);

				if (def != null && def.GoalType == QuestGoalType.Kill && def.TargetId == npc.type)
					qp.AddProgress(1);
			}
		}

		/// <summary>Chamado por <see cref="EcosGlobalItem.OnItemPickup"/> para creditar coletas.</summary>
		public static void NotifyPickup(Player player, Item item) {
			var qp = QuestPlayer.Get(player);
			var def = Quests.Get(qp.ActiveQuestId);

			if (def != null && def.GoalType == QuestGoalType.Gather && def.TargetId == item.type)
				qp.AddProgress(item.stack);
		}

		public override void PostUpdateEverything() {
			// Visita ao Interlúnio: creditada a quem estiver dentro do bolsão.
			for (int i = 0; i < Main.maxPlayers; i++) {
				Player p = Main.player[i];
				if (!p.active)
					continue;

				var qp = QuestPlayer.Get(p);
				var def = Quests.Get(qp.ActiveQuestId);

				if (def != null && def.GoalType == QuestGoalType.VisitInterlunio
					&& p.GetModPlayer<InterlunioPlayer>().ZoneInterlunio) {
					qp.AddProgress(1);
				}
			}
		}

		// ---------- Diário ----------
		public static ModKeybind JournalKey { get; private set; }

		private static UI.JournalUIState _state;
		private static UserInterface _interface;
		private static bool _visible;
		private static GameTime _lastGameTime;

		public override void Load() {
			JournalKey = KeybindLoader.RegisterKeybind(Mod, "Journal", "J");

			// O Diário é construído na primeira abertura (ToggleJournal): durante
			// o Load() a localização ainda não está carregada e os textos fixos
			// guardariam as chaves cruas.
		}

		public static void ToggleJournal() {
			if (Main.dedServ)
				return;

			if (_interface == null) {
				_state = new UI.JournalUIState();
				_state.Activate();

				_interface = new UserInterface();
			}

			if (_visible) {
				_visible = false;
				_interface.SetState(null);
				return;
			}

			_state.Refresh();
			_interface.SetState(_state);
			_visible = true;
		}

		public override void UpdateUI(GameTime gameTime) {
			if (!_visible || Main.dedServ)
				return;

			if (Main.playerInventory || Main.editChest) {
				_visible = false;
				_interface.SetState(null);
				return;
			}

			_lastGameTime = gameTime;
			_interface.Update(gameTime);
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			if (!_visible || Main.dedServ)
				return;

			int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
			if (index == -1)
				return;

			layers.Insert(index + 1, new LegacyGameInterfaceLayer(
				"EcosDoAbismo: Diário",
				() => {
					_interface.Draw(Main.spriteBatch, _lastGameTime);
					return true;
				},
				InterfaceScaleType.UI));
		}
	}
}