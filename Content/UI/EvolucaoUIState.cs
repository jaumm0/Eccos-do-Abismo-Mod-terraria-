using System;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace EcosDoAbismo.Content.UI
{
	/// <summary>
	/// Mini tela de evolução: uma linha por atributo com o comparativo
	/// "atual » depois" e um botão para gastar um ponto. Aberta pelo botão
	/// na barra de experiência (aparece quando há ponto disponível).
	/// Mesma linguagem visual do Diário e do Rito.
	/// </summary>
	public class EvolucaoUIState : UIState
	{
		private UIPanel _panel;
		private UIPanel _campoStatus;
		private UIText _textoXp;
		private UIText _textoPontos;
		private readonly UIText[] _rotulos = new UIText[3];
		private readonly UIText[] _comparativos = new UIText[3];
		private readonly UITextPanel<string>[] _botoes = new UITextPanel<string>[3];
		private static readonly int[] _icones = { ItemID.Heart, ItemID.ManaCrystal, ItemID.CobaltShield };

		public override void OnInitialize() {
			_panel = new UIPanel {
				Width = new StyleDimension(400f, 0f),
				Height = new StyleDimension(316f, 0f),
				HAlign = 0.5f,
				VAlign = 0.4f,
				BackgroundColor = Palette.VoidDark * 0.92f,
				BorderColor = Palette.UiAmber
			};
			Append(_panel);

			var titulo = new UIText(Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI.Titulo"), 1.15f, false) {
				HAlign = 0.5f,
				Top = new StyleDimension(10f, 0f),
				TextColor = Palette.UiAmber
			};
			_panel.Append(titulo);

			// Status vivo dentro de um campo próprio: XP à esquerda, pontos à
			// direita (atualizado no Refresh). Assim a linha nunca "sobra" para
			// fora do painel quando os números crescem.
			_campoStatus = new UIPanel {
				Width = new StyleDimension(368f, 0f),
				Height = new StyleDimension(28f, 0f),
				HAlign = 0.5f,
				Top = new StyleDimension(34f, 0f),
				BackgroundColor = Palette.StoneDark * 0.65f,
				BorderColor = Palette.StoneLight
			};
			_panel.Append(_campoStatus);

			_textoXp = new UIText("", 0.85f, false) {
				Left = new StyleDimension(10f, 0f),
				VAlign = 0.5f,
				TextColor = new Color(228, 220, 200)
			};
			_campoStatus.Append(_textoXp);

			_textoPontos = new UIText("", 0.85f, false) {
				HAlign = 1f,
				Left = new StyleDimension(-10f, 0f),
				VAlign = 0.5f,
				TextColor = Color.White
			};
			_campoStatus.Append(_textoPontos);

			// Uma linha por atributo. Grade fixa: soquete de ícone de 32 px,
			// textos em x=52 e botão ancorado na direita — as três linhas ficam
			// com as mesmas colunas, independentemente do tamanho da textura.
			for (int i = 0; i < 3; i++) {
				var linha = new UIPanel {
					Width = new StyleDimension(368f, 0f),
					Height = new StyleDimension(52f, 0f),
					HAlign = 0.5f,
					Top = new StyleDimension(72f + i * 60f, 0f),
					BackgroundColor = Palette.StoneDark * 0.65f,
					BorderColor = Palette.StoneLight
				};
				_panel.Append(linha);

				// Coração, estrela e escudo têm texturas de tamanhos diferentes;
				// o soquete escuro de 32 px garante contraste para todos e a
				// escala normaliza cada um para ~22 px a partir da medida real
				// (a versão com ImageScale fixo apagava estrela e escudo).
				var soquete = new UIPanel {
					Left = new StyleDimension(8f, 0f),
					Width = new StyleDimension(32f, 0f),
					Height = new StyleDimension(36f, 0f),
					VAlign = 0.5f,
					BackgroundColor = new Color(12, 10, 20, 220),
					BorderColor = Palette.StoneMid
				};
				var textura = TextureAssets.Item[_icones[i]].Value;
				var icone = new UIImage(textura) {
					HAlign = 0.5f,
					VAlign = 0.5f,
					ImageScale = EscalaIcone(textura)
				};
				soquete.Append(icone);
				linha.Append(soquete);

				_rotulos[i] = new UIText("", 0.9f, false) {
					Left = new StyleDimension(52f, 0f),
					Top = new StyleDimension(6f, 0f),
					TextColor = Color.White
				};
				linha.Append(_rotulos[i]);

				_comparativos[i] = new UIText("", 0.95f, false) {
					Left = new StyleDimension(52f, 0f),
					Top = new StyleDimension(26f, 0f),
					TextColor = Palette.CrystalBright
				};
				linha.Append(_comparativos[i]);

				int indice = i;
				_botoes[i] = new UITextPanel<string>(Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI.BotaoEvoluir"), 0.8f) {
					Height = new StyleDimension(34f, 0f),
					HAlign = 1f,
					VAlign = 0.5f,
					Left = new StyleDimension(-6f, 0f)
				};
				_botoes[i].OnLeftClick += (_, _) => Evoluir(indice);
				linha.Append(_botoes[i]);
			}

			var fechar = new UITextPanel<string>(Language.GetTextValue("Mods.EcosDoAbismo.Ritual.Close"), 0.9f) {
				HAlign = 0.5f,
				Top = new StyleDimension(256f, 0f),
				Height = new StyleDimension(32f, 0f)
			};
			fechar.OnLeftClick += (_, _) => BarraDeEvolucao.AlternarTela();
			_panel.Append(fechar);
		}

		/// <summary>
		/// Reconstrói os números da tela. Chamada ao abrir, a cada clique e a cada
		/// quadro enquanto aberta (o XP pode mudar em tempo real).
		/// </summary>
		public void Refresh() {
			EvolucaoPlayer evo = Main.LocalPlayer.GetModPlayer<EvolucaoPlayer>();
			bool comPonto = evo.PontosPendentes > 0;

			_textoXp.SetText(Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI.ExperienciaLinha",
					evo.Experiencia, evo.ExperienciaNecessaria()), 0.85f, false);
			_textoPontos.SetText(Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI.PontosLinha",
					evo.PontosPendentes), 0.85f, false);
			_textoPontos.TextColor = comPonto ? Palette.UiAmber : new Color(200, 192, 178);

			Comparativo(0, "LabelVida", "VidaCompara", Main.LocalPlayer.statLifeMax,
				EvolucaoPlayer.VidaPorPonto, comPonto);
			Comparativo(1, "LabelMana", "ManaCompara", Main.LocalPlayer.statManaMax,
				EvolucaoPlayer.ManaPorPonto, comPonto);
			Comparativo(2, "LabelDefesa", "DefesaCompara", Main.LocalPlayer.statDefense,
				EvolucaoPlayer.DefesaPorPonto, comPonto);
		}

		private void Comparativo(int indice, string chaveRotulo, string chaveCompara,
			int atual, int ganho, bool comPonto) {
			_rotulos[indice].SetText(Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI." + chaveRotulo), 0.9f, false);
			_comparativos[indice].SetText(Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI." + chaveCompara,
				atual, atual + ganho, ganho), 0.95f, false);

			// Sem ponto: botão apagado (o clique é ignorado pelo EvolucaoPlayer).
			_botoes[indice].BackgroundColor = comPonto
				? new Color(63, 82, 151) * 0.7f
				: new Color(38, 38, 52) * 0.7f;
			_botoes[indice].BorderColor = comPonto ? Palette.UiAmber * 0.6f : Palette.StoneMid;
		}

		private void Evoluir(int indice) {
			EvolucaoPlayer evo = Main.LocalPlayer.GetModPlayer<EvolucaoPlayer>();
			if (evo.PontosPendentes <= 0)
				return;

			switch (indice) {
				case 0: evo.EvoluirVida(); break;
				case 1: evo.EvoluirMana(); break;
				default: evo.EvoluirDefesa(); break;
			}
			SoundEngine.PlaySound(SoundID.Item4);
			Refresh();
		}

		/// <summary>
		/// Escala que normaliza a textura para ~22 px, com piso e teto para
		/// não depender de medida estranha do build.
		/// </summary>
		private static float EscalaIcone(Texture2D textura) {
			int maior = Math.Max(textura.Width, textura.Height);
			if (maior <= 0)
				return 1.4f;
			return Utils.Clamp(22f / maior, 0.9f, 1.5f);
		}
	}
}