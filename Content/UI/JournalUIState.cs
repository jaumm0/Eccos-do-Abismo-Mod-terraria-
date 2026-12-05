using System.Collections.Generic;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace EcosDoAbismo.Content.UI
{
	/// <summary>
	/// Diário do Viajante: lista todas as quests da linha evolutiva com estado
	/// (concluída em âmbar, ativa com progresso, indisponível em cinza).
	/// Aberto pela tecla configurada (padrão: J). Mesma linguagem visual do Rito.
	/// </summary>
	public class JournalUIState : UIState
	{
		private UIPanel _panel;
		private readonly List<UIText> _lines = new List<UIText>();

		public override void OnInitialize() {
			_panel = new UIPanel {
				Width = new StyleDimension(430f, 0f),
				Height = new StyleDimension(420f, 0f),
				HAlign = 0.5f,
				VAlign = 0.42f,
				BackgroundColor = Palette.VoidDark * 0.92f,
				BorderColor = Palette.UiAmber
			};
			Append(_panel);

			var title = new UIText(Language.GetTextValue("Mods.EcosDoAbismo.Journal.Title"), 1.2f, false) {
				HAlign = 0.5f,
				Top = new StyleDimension(8f, 0f),
				TextColor = Palette.UiAmber
			};
			_panel.Append(title);

			// Linhas criadas dinamicamente no Refresh (uma por quest).
			for (int i = 0; i < 12; i++) {
				var line = new UIText("", 0.9f, false) {
					HAlign = 0.5f,
					Top = new StyleDimension(44f + i * 28f, 0f),
					TextColor = Color.White
				};
				_panel.Append(line);
				_lines.Add(line);
			}

			var close = new UITextPanel<string>(Language.GetTextValue("Mods.EcosDoAbismo.Ritual.Close"), 0.9f) {
				HAlign = 0.5f,
				Top = new StyleDimension(378f, 0f),
				Width = new StyleDimension(140f, 0f),
				Height = new StyleDimension(30f, 0f)
			};
			close.OnLeftClick += (_, _) => QuestSystem.ToggleJournal();
			_panel.Append(close);
		}

		/// <summary>Reconstrói o estado visível do diário.</summary>
		public void Refresh() {
			var rp = QuestPlayer.Get(Main.LocalPlayer);
			string hint = Language.GetTextValue("Mods.EcosDoAbismo.Journal.Hint");

			int line = 0;

			foreach (var def in Quests.All) {
				string name = Language.GetTextValue($"Mods.EcosDoAbismo.Quests.{def.Key}.Name");

				if (rp.Completed.Contains(def.Id)) {
					_lines[line].SetText($"✓ {name}", 0.9f, false);
					_lines[line].TextColor = Palette.UiAmber;
				}
				else if (rp.ActiveQuestId == def.Id) {
					string status = rp.Ready
						? Language.GetTextValue("Mods.EcosDoAbismo.Journal.Ready")
						: $"{rp.Progress}/{def.GoalCount}";

					string goal = Language.GetTextValue($"Mods.EcosDoAbismo.Quests.{def.Key}.Goal");
					_lines[line].SetText($"» {name} — {goal} [{status}]", 0.9f, false);
					_lines[line].TextColor = rp.Ready ? Palette.BossDowned : Color.White;
				}
				else {
					_lines[line].SetText($"? {name}", 0.9f, false);
					_lines[line].TextColor = new Color(122, 110, 140);
				}

				line++;
				if (line >= _lines.Count)
					break;
			}

			// Hint final (recorda onde aceitar quests).
			if (line < _lines.Count) {
				_lines[line].SetText(hint, 0.85f, false);
				_lines[line].TextColor = Palette.StoneLight;
				line++;
			}
		}
	}
}