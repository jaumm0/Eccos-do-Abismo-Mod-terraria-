using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Races;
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
	/// UI do Rito da Primeira Voz: painel escuro na frente da Estátua Quebrada
	/// onde o jogador escolhe sua raça — a primeira vez e a única. Visual na
	/// linguagem do mod: fundo de Vazio, borda âmbar, texto da Voz.
	/// </summary>
	public class RitualUIState : UIState
	{
		private UIPanel _panel;
		private UIText _title;
		private UIText _desc;
		private RaceButton[] _buttons;

		public override void OnInitialize() {
			_panel = new UIPanel {
				Width = new StyleDimension(470f, 0f),
				Height = new StyleDimension(440f, 0f),
				HAlign = 0.5f,
				VAlign = 0.4f,
				BackgroundColor = Palette.VoidDark * 0.92f,
				BorderColor = Palette.UiAmber
			};
			Append(_panel);

			_title = new UIText(RitualLang("Title"), 1.2f, false) {
				HAlign = 0.5f,
				Top = new StyleDimension(10f, 0f),
				TextColor = Palette.UiAmber
			};
			_panel.Append(_title);

			_desc = new UIText("", 0.85f, false) {
				HAlign = 0.5f,
				Top = new StyleDimension(330f, 0f),
				TextColor = Palette.VoidGlow,
				Width = new StyleDimension(430f, 0f)
			};
			_panel.Append(_desc);

			_buttons = new RaceButton[Races.Count];
			for (int i = 0; i < Races.Count; i++) {
				var btn = new RaceButton(i);
				btn.Left = new StyleDimension(14f, 0f);
				btn.Top = new StyleDimension(48f + i * 54f, 0f);
				btn.OnLeftClick += OnRaceClick;
				_panel.Append(btn);
				_buttons[i] = btn;
			}

			// Botão de fechar.
			var close = new UITextPanel<string>(RitualLang("Close"), 0.9f) {
				HAlign = 0.5f,
				Top = new StyleDimension(392f, 0f),
				Width = new StyleDimension(140f, 0f),
				Height = new StyleDimension(30f, 0f)
			};
			close.OnLeftClick += (_, _) => RitualSystem.Close();
			_panel.Append(close);
		}

		private static string RitualLang(string key) =>
			Language.GetTextValue($"Mods.EcosDoAbismo.Ritual.{key}");

		public override void Update(GameTime gameTime) {
			base.Update(gameTime);

			// Descrição acompanha o hover em qualquer botão.
			foreach (var btn in _buttons) {
				if (btn.Hovered) {
					_desc.SetText(Language.GetTextValue(Races.DescKey(btn.RaceId)));
					return;
				}
			}
		}

		/// <summary>Reconstrói os textos com a raça atual do jogador local.</summary>
		public void Refresh() {
			var rp = RacePlayer.Get(Main.LocalPlayer);

			_title.SetText(rp.HasRace
				? $"{RitualLang("Title")} — {Races.DisplayName(rp.RaceId)}"
				: RitualLang("Title"));

			_desc.SetText("");

			for (int i = 0; i < Races.Count; i++) {
				// A raça já vinculada fica destacada em âmbar.
				_buttons[i].SetBound(rp.RaceId == i + 1);
			}
		}

		private void OnRaceClick(UIMouseEvent evt, UIElement element) {
			if (element is not RaceButton btn)
				return;

			var rp = RacePlayer.Get(Main.LocalPlayer);

			if (rp.HasRace) {
				// O rito é único: negar com a Voz.
				Main.NewText(RitualLang("AlreadyBound"), Palette.Voice);
				return;
			}

			rp.RaceId = btn.RaceId;

			// Feedback do rito: o Eco reconhece o novo corpo.
			Fx.Ring(Main.LocalPlayer.Center, 120f, 30, DustID.Demonite, 2f);
			Fx.Burst(Main.LocalPlayer.Center, 80f, 26, DustID.Demonite, 3.5f);
			Fx.Shake(5f);

			Main.NewText($"{RitualLang("Bound")} {Races.DisplayName(btn.RaceId)}", Palette.UiAmber);
			RitualSystem.Close();
		}

		/// <summary>Botão de raça: painel clicável com hover e destaque de vínculo.</summary>
		private class RaceButton : UIPanel
		{
			public int RaceId { get; }
			public bool Hovered { get; private set; }

			private readonly UIText _text;

			public RaceButton(int raceId) {
				RaceId = raceId;

				Width = new StyleDimension(440f, 0f);
				Height = new StyleDimension(46f, 0f);
				BackgroundColor = Palette.StoneDark;
				BorderColor = Palette.StoneMid;

				_text = new UIText(Races.DisplayName(raceId), 1f, false) {
					VAlign = 0.5f,
					Left = new StyleDimension(12f, 0f)
				};
				Append(_text);

				OnMouseOver += (_, _) => {
					Hovered = true;
					BackgroundColor = Palette.StoneMid;
				};
				OnMouseOut += (_, _) => {
					Hovered = false;
					BackgroundColor = Palette.StoneDark;
				};
			}

			public void SetBound(bool bound) {
				_text.TextColor = bound ? Palette.UiAmber : Color.White;
			}
		}
	}
}