using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace EcosDoAbismo.Common.Utilities
{
	/// <summary>
	/// Paleta oficial de "Ecos do Abismo" (MOD_ROADMAP §4.1).
	/// NENHUMA cor nova deve nascer inline em classes de conteúdo — declare aqui.
	///
	/// Regra de contraste: o corpo das entidades do Vazio é ROXO QUENTE; os
	/// destaques (cristais, energia aplicada) são AZUL-FRIO. Isso evita o
	/// "jogo inteiro roxo" e cria hierarquia visual.
	/// </summary>
	public static class Palette
	{
		// ---------- Estruturais ----------
		/// <summary>Contorno universal — substitui preto puro em todo sprite do mod (olhos/aberturas mantêm preto).</summary>
		public static readonly Color Outline = new Color(20, 9, 31);

		// ---------- Vazio (corpo de entidades e energia principal) ----------
		public static readonly Color VoidDark = new Color(42, 18, 68);
		public static readonly Color VoidMid = new Color(72, 30, 120);

		/// <summary>Núcleo de energia do Vazio: cor-base "assinatura" do mod.</summary>
		public static readonly Color VoidCore = new Color(155, 79, 234);

		/// <summary>Hi-light frio, usado como stroke da energia.</summary>
		public static readonly Color VoidGlow = new Color(232, 194, 255);

		/// <summary>Apelido legado (compat com mensagens antigas).</summary>
		public static readonly Color AccentPrimary = VoidCore;

		// ---------- Pedra abissal ----------
		public static readonly Color StoneDark = new Color(36, 26, 50);
		public static readonly Color StoneMid = new Color(60, 43, 82);
		public static readonly Color StoneLight = new Color(84, 58, 112);

		// ---------- Cristal ressonante (contraponto FRIO do Vazio) ----------
		public static readonly Color Crystal = new Color(126, 208, 232);
		/// <summary>Cristal em hi-light: brilho de leitura (usado em texto, tap UI).</summary>
		public static readonly Color CrystalBright = new Color(217, 246, 255);

		// ---------- UI ----------
		public static readonly Color UiAmber = new Color(242, 214, 139);

		// ---------- Semântica de eventos/entidades ----------
		/// <summary>Texto da Estátua Quebrada (a voz).</summary>
		public static readonly Color Voice = new Color(160, 90, 220);
		/// <summary>Anúncio de morte de chefe.</summary>
		public static readonly Color BossDowned = new Color(180, 120, 230);
		/// <summary>Anúncio de início do Noite do Vazio.</summary>
		public static readonly Color EventStart = new Color(150, 60, 220);
		/// <summary>Anúncio de fim de evento.</summary>
		public static readonly Color EventEnd = new Color(120, 90, 160);

		/// <summary>Névoa ambiente do bioma Abismo.</summary>
		public static readonly Color AbyssFog = new Color(74, 60, 120);
		/// <summary>Flor do Jardim Adormecido (E4): rosa-trim para a flora de vidro.</summary>
		public static readonly Color GlassBloom = new Color(150, 220, 210);

		// ---------- Identidades de facção (chefe/bioma) ----------
		/// <summary>Seda da Rainha: marfim-pálido (o corpo dela nunca tocou o chão).</summary>
		public static readonly Color RainhaIvory = new Color(238, 226, 214);
		/// <summary>Sombra da seda: contraponto do marfim (asas e estrias da Rainha).</summary>
		public static readonly Color RainhaShade = new Color(120, 96, 140);
		/// <summary>Fogo lento das forjas do Colosso (pedra quente).</summary>
		public static readonly Color ForjaEmber = new Color(255, 152, 74);
		/// <summary>Pó da Chegada em brasa: âmbar vivo (o pó que escuta).</summary>
		public static readonly Color ChegadaEmber = new Color(232, 178, 84);
		/// <summary>Verde-vidro: a luz que atravessa o Jardim Adormecido.</summary>
		public static readonly Color JardimVerde = new Color(150, 220, 210);
		/// <summary>Prata do Interlúnio: luz lunar fria.</summary>
		public static readonly Color InterlunioPrata = new Color(196, 214, 240);
		/// <summary>Iluminação do Buda Celestial: ouro-solar quente.</summary>
		public static readonly Color Iluminacao = new Color(255, 215, 110);

		/// <summary>
		/// Cor do "glow" que o <see cref="Common.Globals.EcosGlobalItem"/> aplica a
		/// itens por raridade — a linguagem visual de raridade (MOD_ROADMAP §4.3).
		/// Retorna <see cref="Color.Transparent"/> quando o item não deve brilhar.
		/// </summary>
		public static Color RarityGlowColor(int rare) {
			// >= Red (héróica): aura roxa carregada; Laranja/LightRed: inlay fraco; resto: nada.
			if (rare >= ItemRarityID.Red)
				return VoidCore * 0.45f;
			if (rare >= ItemRarityID.LightRed)
				return VoidCore * 0.2f;
			return Color.Transparent;
		}
	}
}