using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// O estado da INVESTIDA CORTANTE — a habilidade do botão direito da Katana.
	///
	/// Quatro decisões que valem explicação, porque nenhuma delas é a mais óbvia:
	///
	/// 1. A velocidade é IMPOSTA a cada tique, e não dada como um empurrão único.
	///    Um impulso sozinho é comido pelo atrito em três tiques e a investida
	///    vira um tropeço. Reescrever a velocidade todo tique dá um traço reto e
	///    previsível — e de quebra dispensa desligar a gravidade, porque a
	///    componente vertical é reescrita junto.
	///
	/// 2. O jogador fica IMUNE durante o arranque. A investida atravessa o corpo
	///    do inimigo de propósito; sem imunidade ela seria um jeito de tomar
	///    dano mais rápido, não de escapar dele.
	///
	/// 3. Quem foi cortado é guardado numa lista PRÓPRIA. A imunidade por NPC do
	///    vanilla (<c>npc.immune[quem]</c>) existe para projéteis e para o golpe
	///    de um item; aqui a caixa de dano é o CORPO do jogador, coisa que o
	///    vanilla não conhece. Então a contabilidade é nossa: cada inimigo leva
	///    uma vez por investida.
	///
	/// 4. Isto é um <see cref="ModPlayer"/> e não um campo no
	///    <see cref="EcosDoAbismo.Common.Globals.KatanaRasgo"/>. Instâncias de
	///    <c>GlobalItem</c> são SINGLETONS por tipo de item, compartilhadas por
	///    todos os jogadores da máquina — guardar "a recarga de quem" ali daria
	///    a recarga de um jogador para o outro.
	/// </summary>
	public class KatanaPlayer : ModPlayer
	{
		/// <summary>Duração do arranque, em tiques. Ver <see cref="Impulso"/>.</summary>
		public const int Duracao = 10;

		/// <summary>
		/// Velocidade imposta durante o arranque, em px por tique. Junto com a
		/// duração, é o ALCANCE: 20 × 10 = 200 px, um pouco mais que a tela
		/// dividida por dois. Curto o bastante para continuar sendo um golpe, e
		/// não uma fuga.
		/// </summary>
		public const float Impulso = 20f;

		/// <summary>
		/// Recarga do botão direito, em tiques (~1,2 s). É o que impede a
		/// investida de virar invulnerabilidade permanente: quem atravessa o
		/// inimigo sem poder ser tocado não pode poder fazer isso sempre.
		/// </summary>
		public const int Recarga = 72;

		/// <summary>Alcance extra da caixa de dano além do corpo, em px.</summary>
		private const int FolgaDoCorte = 10;

		private int tempoRestante;
		private int recargaRestante;
		private int dano;
		private Vector2 direcao;

		private readonly HashSet<int> jaCortados = new HashSet<int>();

		/// <summary>A investida está em andamento neste tique?</summary>
		public bool Investindo => tempoRestante > 0;

		/// <summary>O botão direito responde? Falso durante a recarga.</summary>
		public bool Pronta => recargaRestante <= 0;

		/// <summary>
		/// Começa a investida. Devolve <c>false</c> se ela ainda não está pronta
		/// — é assim que o botão direito sabe engolir o clique em vez de prometer
		/// um arranque que não vai acontecer.
		/// </summary>
		/// <param name="dir">Direção do arranque (do jogador para o cursor).</param>
		/// <param name="danoDaArma">Dano final já com os bônus do jogador.</param>
		public bool Investir(Vector2 dir, int danoDaArma) {
			if (recargaRestante > 0 || tempoRestante > 0)
				return false;

			if (dir.LengthSquared() < 1f)
				dir = new Vector2(Player.direction, 0f);
			dir.Normalize();

			direcao = dir;
			dano = danoDaArma;
			tempoRestante = Duracao;

			// A recarga conta a partir do FIM do arranque, não do começo: senão
			// os tiques da própria investida comeriam parte da espera e o
			// intervalo real seria menor do que a constante diz.
			recargaRestante = Recarga + Duracao;

			jaCortados.Clear();
			return true;
		}

		public override void PostUpdate() {
			if (recargaRestante > 0)
				recargaRestante--;

			if (tempoRestante <= 0)
				return;

			// Morrer no meio do arranque cancela o resto: empurrar uma
			// velocidade num jogador morto só produziria um cadáver deslizando.
			if (Player.dead) {
				tempoRestante = 0;
				return;
			}

			tempoRestante--;

			Player.velocity = direcao * Impulso;

			// A imunidade é RENOVADA, não concedida uma vez: o vanilla a
			// consome a cada golpe evitado, e uma janela única acabaria no
			// primeiro inimigo da fila.
			Player.immune = true;
			if (Player.immuneTime < 2)
				Player.immuneTime = 2;

			// Só o dono corta. A varredura roda no PostUpdate de cada jogador da
			// máquina, e sem este portão cada cliente feriria o mesmo inimigo.
			if (Player.whoAmI != Main.myPlayer)
				return;

			Cortar();
		}

		/// <summary>
		/// O corpo corta. Todo inimigo que a investida atravessa leva o dano da
		/// lâmina — uma vez cada, porque o arranque dura dez tiques e o inimigo
		/// fica sobreposto em vários deles.
		/// </summary>
		private void Cortar() {
			Rectangle corpo = Player.Hitbox;
			corpo.Inflate(FolgaDoCorte, FolgaDoCorte);

			float chance = Player.GetTotalCritChance(DamageClass.Melee);

			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC alvo = Main.npc[i];

				if (!alvo.active || alvo.friendly || alvo.dontTakeDamage || alvo.lifeMax <= 5)
					continue;

				if (!alvo.Hitbox.Intersects(corpo))
					continue;

				// Add devolve false quando já estava na lista — é ele que faz a
				// trava de "uma vez por investida", sem precisar de um segundo
				// Contains.
				if (!jaCortados.Add(i))
					continue;

				bool critico = Main.rand.NextFloat() < chance / 100f;
				int lado = alvo.Center.X < Player.Center.X ? 1 : -1;

				// Mesma chamada que a CorrenteFlamejante já usa para morder do
				// lado do cliente: é ela que manda o pacote de dano em
				// multiplayer, então não há nada a sincronizar por fora.
				alvo.SimpleStrikeNPC(dano, lado, crit: critico, knockBack: 5f,
					damageType: DamageClass.Melee);
			}
		}

		public static KatanaPlayer Get(Player player) => player.GetModPlayer<KatanaPlayer>();
	}
}
