using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace EcosDoAbismo.Common.Effects
{
	/// <summary>
	/// A arte da CRESCENTE — a máscara original da Lâmina da Terra pintada de
	/// negro. É o único lugar do mod onde a forma e a cor do corte da katana
	/// são definidas: o <c>RasgoNegro</c> (a crescente que voa) e o
	/// <c>ArcoDoRasgo</c> (o arco do giro) desenham os dois por aqui.
	///
	/// A FORMA não é desenhada aqui — é a do jogo. O sprite é a máscara branca
	/// do projétil 985 (<c>Terraria/Images/Projectile_985</c>), a MESMA que
	/// todas as lâminas da família usam (972/973/982/983/984/985 são idênticas
	/// byte a byte), recortada em 4 quadros por
	/// <c>tools/rasgo_negro_arte.py</c>. O PNG é branco puro com alfa, então a
	/// cor não está nele: está AQUI, e a receita é a mesma que o vanilla usa
	/// com essa máscara em <c>Main.DrawProj_TerraBlade2Shot</c> — a mesma forma
	/// desenhada várias vezes, em escalas diferentes.
	///
	/// A COR é que muda, e ela é PRETA de propósito. O verde da Lâmina da Terra
	/// não dá para reaproveitar: ele não está em nenhum dado, está escrito no
	/// código do jogo (o <c>Lighting.AddLight(..., (64, 220, 96))</c> e as
	/// cores fixas do desenho). Usar o projétil 985 do vanilla deixaria o
	/// chão verde para sempre. Aqui a paleta é do mod.
	///
	/// Só que preto puro é INVISÍVEL contra a noite — a fenda sumiria —, então
	/// a paleta é preto com um FIO violeta: o corpo é quase preto (é ele que
	/// dá a leitura de "rasgo negro"), o fio da aresta é violeta escuro e o
	/// núcleo é um brilho pálido que marca a linha do corte. É a mesma leitura
	/// de uma lâmina preta de verdade: massa escura, gume aceso.
	/// </summary>
	public static class CrescenteNegra
	{
		/// <summary>Lado da célula da folha (quadrada: a crescente gira).</summary>
		public const int Lado = 180;

		/// <summary>
		/// Quantos quadros tem a folha — a animação original da máscara. O
		/// quadro 0 é a crescente cheia e o 3 é só o arco fino: o corte se
		/// ESVAZIA enquanto voa.
		/// </summary>
		public const int Quadros = 4;

		/// <summary>
		/// Geometria da crescente DENTRO da célula, medida pelo gerador
		/// (<c>tools/rasgo_negro_arte.py</c>): a caixa do desenho é x 60..119,
		/// y 18..161. O eixo local X é o do voo (a convexidade aponta para onde
		/// ele voa) e o Y é a corda entre as duas pontas.
		/// </summary>
		public const float BordaConcava = 60f;
		public const float Comprimento = 144f;
		public const float Profundidade = 59f;

		/// <summary>
		/// As duas larguras que separam as três faixas do corte, medidas a
		/// partir da aresta convexa: até <see cref="LarguraBanda"/> é o FIO; daí
		/// até <see cref="LarguraNucleo"/> corre o núcleo; do resto para dentro
		/// é o CORPO, que fica com 78% da fita. Com o fio e o núcleo largos, o
		/// corte lia como um aro com contorno em vez de lâmina — foi o que o
		/// jogador reprovou na primeira tentativa, com o palido indo até 22.
		/// </summary>
		public const float LarguraBanda = 9f;
		public const float LarguraNucleo = 17f;

		/// <summary>
		/// A paleta. As três primeiras são o que faz a crescente ser VISTA; a
		/// última é o que faz ela ser NEGRA.
		///
		/// O HALO é a franja de fora — no vanilla é o azul (45, 124, 205), aqui
		/// é o violeta do abismo. Sem ele a crescente é uma silhueta chapada
		/// contra o céu noturno.
		/// </summary>
		public static readonly Color Halo = new Color(44, 26, 76);

		/// <summary>O FIO: a aresta que corta. Violeta escuro — o gume aceso.</summary>
		public static readonly Color Fio = new Color(98, 74, 152);

		/// <summary>O NÚCLEO: o risco pálido logo atrás do fio.</summary>
		public static readonly Color Nucleo = new Color(168, 160, 200);

		/// <summary>
		/// O CORPO — 78% da fita, e é ele que carrega a leitura de "negro".
		/// Não vai a zero para não virar buraco chapado: um fio de violeta
		/// dentro do preto é o que faz a massa ler como matéria, e não como
		/// recorte.
		/// </summary>
		public static readonly Color Corpo = new Color(13, 10, 19);

		/// <summary>
		/// A luz que a crescente acende no mundo. Não é a do vanilla (o verde
		/// fixo) e é de propósito bem fraca: um rasgo negro que ilumina o chão
		/// como um lampião não lê como negro. O pouco que acende é violeta.
		/// </summary>
		public static readonly Color Luz = new Color(86, 54, 150);

		/// <summary>
		/// Pinta a máscara em camadas — é aqui que nasce toda a cor do corte.
		///
		/// As camadas encolhem em torno da BORDA CÔNCAVA
		/// (<see cref="BordaConcava"/>) — o ápice do lado de dentro da crescente
		/// — e é isso que faz a faixa acesa nascer só perto da aresta que corta:
		/// como cada cópia é menor que a anterior e todas compartilham esse
		/// ponto, a de baixo só aparece na beirada. E como a crescente é mais
		/// fina nas pontas, a faixa afina sozinha até sumir nas duas
		/// extremidades, sem nenhum tratamento especial.
		///
		/// Ancorar o encolhimento na borda CÔNCAVA e não no centro é o detalhe
		/// que custa: encolhendo em torno do centro, a borda côncava do desenho
		/// também recuaria e sobraria cor viva dos DOIS lados — que é o "aro com
		/// contorno" que o jogador reprovou.
		/// </summary>
		public static void Desenhar(Texture2D textura, Rectangle quadro, Vector2 onde,
				float rotacao, float escala, Color tinta) {
			Vector2 frente = rotacao.ToRotationVector2();

			// Com a origem no ponto de encolhimento, a posição de desenho tem
			// de ser deslocada para trás na mesma medida — senão o sprite
			// inteiro anda para trás e o corte sai de cima do projétil.
			Vector2 ancora = new Vector2(BordaConcava, Lado * 0.5f);
			Vector2 pos = onde - frente * (Lado * 0.5f - BordaConcava);

			// 1. HALO: a mesma forma um pouco maior, por baixo de tudo.
			Main.EntitySpriteDraw(textura, pos - Main.screenPosition, quadro,
				new Color(Halo.ToVector4() * tinta.ToVector4() * 0.55f),
				rotacao, ancora, new Vector2(escala * 1.10f), SpriteEffects.None, 0f);

			// As três camadas seguintes são a MESMA forma encolhida em passos
			// diferentes. Como cada cópia cobre a anterior deixando de fora só a
			// faixa rente à convexidade, a ordem de empilhamento é o que define
			// a ordem das faixas: a ÚLTIMA desenhada é a mais interna. Ou seja,
			// de fora para dentro: fio, núcleo, corpo.

			// 2. O FIO — a aresta que corta.
			Main.EntitySpriteDraw(textura, pos - Main.screenPosition, quadro,
				new Color(Fio.ToVector4() * tinta.ToVector4()),
				rotacao, ancora, new Vector2(escala), SpriteEffects.None, 0f);

			// 3. O NÚCLEO — o risco pálido logo atrás do fio.
			Main.EntitySpriteDraw(textura, pos - Main.screenPosition, quadro,
				new Color(Nucleo.ToVector4() * tinta.ToVector4() * 0.9f),
				rotacao, ancora,
				new Vector2(escala * (1f - LarguraBanda / Profundidade)), SpriteEffects.None, 0f);

			// 4. O CORPO — o negro, que fica com a maior parte da fita.
			Main.EntitySpriteDraw(textura, pos - Main.screenPosition, quadro,
				new Color(Corpo.ToVector4() * tinta.ToVector4()),
				rotacao, ancora,
				new Vector2(escala * (1f - LarguraNucleo / Profundidade)), SpriteEffects.None, 0f);
		}
	}
}
