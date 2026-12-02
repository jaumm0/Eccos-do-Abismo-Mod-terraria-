using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Projectiles.Hostile;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.GlobalNPCs
{
	/// <summary>
	/// Golpes novos injetados no Olho de Cthulhu — o boss vanilla ganha uma
	/// camada de ataques sem sair da IA original, no mesmo padrão do
	/// <see cref="ReiSlimeGlobalNPC"/>: este GlobalNPC roda DEPOIS da IA vanilla
	/// (aiStyle 4), então as investidas, a transformação e a invocação de servos
	/// originais seguem intactas e os golpes novos se sobrepõem a elas.
	///
	/// Camada de ataques:
	///   - Olhar do Vazio: mira travada e leque de Raios Psiônicos;
	///   - Roda de Servos: círculo de Servos de Cthulhu em volta do olho;
	///   - Piscada Fantasma (fase 2): some, teleporta e investe em linha reta;
	///   - Espiral de Lágrimas (fase 2 tardia): gira cuspindo raios em espiral.
	///
	/// Estado mora em campos desta instância (InstancePerEntity) — nunca em
	/// npc.ai[]/localAI[], que pertencem à máquina vanilla do Olho. Os golpes
	/// que mexem no movimento só entram na janela de pairar da própria IA
	/// (ai[1] == 0) e terminam antes de ela transicionar.
	/// Multiplayer: posição e spawns só na autoridade do servidor; poeira e som
	/// são decorativos por lado.
	/// </summary>
	public class OlhoDeCthulhuGlobalNPC : GlobalNPC
	{
		// --- Tuning (tudo em ticks, pixels e radianos) ---------------------

		/// <summary>A Espiral só entra no fim da fase 2, quando o olho já está desesperado.</summary>
		private const float LimiarEspiral = 0.35f;

		/// <summary>Fase 2 no vocabulário da própria IA vanilla (depois da transformação).</summary>
		private const float Fase2 = 3f;

		// Olhar do Vazio
		private const int OlharCarga = 36;              // ticks de mira travada
		private const int OlharLequeFase1 = 3;
		private const int OlharLequeFase2 = 5;
		private const float OlharAberturaFase1 = 0.25f; // ±rad (cone total ~29°)
		private const float OlharAberturaFase2 = 0.42f; // ±rad (cone total ~48°)
		private const int OlharDanoFase1 = 15;          // = contato da fase 1 do Olho
		private const int OlharDanoFase2 = 18;

		// Roda de Servos
		private const int ServosFase1 = 4;
		private const int ServosFase2 = 7;
		private const float ServosRaio = 90f;
		private const float ServosEmpurrao = 3.5f;
		private const int ServosTeto = 10;              // vivos no raio antes de segurar a invocação
		private const float ServosAlcance = 1600f;
		private const int ServosRetentativa = 120;     // no teto, tenta de novo em 2 s

		// Pesos do sorteio que divide a janela de pairar entre os golpes de
		// movimento (ver o bloco de prioridade no AI). A Piscada é o golpe de
		// identidade da fase 2, então leva a maior fatia.
		private const float PesoPiscada = 3f;
		private const float PesoLaser = 1.6f;
		private const float PesoEspiral = 1.2f;

		// Piscada Fantasma
		private const int PiscadaSome = 26;             // ticks desaparecendo
		private const int PiscadaReaparece = 22;        // ticks de telegraph no novo ponto
		private const int PiscadaInvestida = 34;        // ticks de investida
		private const float PiscadaDistancia = 340f;    // raio do teleporte
		private const float PiscadaVelocidade = 21f;    // investida (a vanilla investe a 20)

		// Espiral de Lágrimas
		private const int EspiralCarga = 20;
		private const int EspiralDuracao = 76;
		private const int EspiralIntervalo = 6;        // ticks entre rajadas
		private const float EspiralGiro = 0.30f;        // rad/tick do acumulador próprio
		private const int EspiralDano = 14;

		// Raio Ocular (as durações moram no próprio projétil, para não divergirem)
		private const int LaserDanoFase1 = 16;
		private const int LaserDanoFase2 = 20;

		// Investida vanilla — o botão de ajuste da velocidade. A vanilla investe
		// devagar: 6f na fase 1 e 6,8f na fase 2 (a rampa que empurra o jogador);
		// só no Expert, abaixo de 35% de vida, ela troca pela investida preditiva
		// de 20f, que é rápida de nascença e por isso leva um ganho menor.
		private const float InvestidaFase1 = 1.5f;      // 6f   -> 9f
		private const float InvestidaFase2 = 1.4f;      // 6,8f -> 9,5f
		private const float InvestidaPreditiva = 1.2f;  // 20f  -> 24f

		// Cópia Ocular
		private const int CloneCarga = 34;              // ticks de "doidão" antes das cópias
		private const int CloneQuantos = 2;             // máximo de sósias de uma vez
		private const int CloneCooldownMin = 1150;
		private const int CloneCooldownVar = 400;

		/// <summary>Respiro obrigatório entre dois golpes, para não encadear ataques.</summary>
		private const int Descanso = 90;

		// --- Estado -------------------------------------------------------

		public override bool InstancePerEntity => true;

		/// <summary>Golpe em curso: 0 = nenhum, 1 = Olhar, 3 = Piscada, 4 = Espiral.</summary>
		private int ativo;
		private int etapa;
		private int timer;

		/// <summary>Alvo capturado na largada do golpe. A IA vanilla zera npc.target
		/// nas transições de estado (target = 255) e não pode derrubar o golpe.</summary>
		private int indiceAlvo = -1;

		private Vector2 direcaoInvestida;

		/// <summary>Acumulador do giro da Espiral: a vanilla reescreve npc.rotation
		/// todo tick perseguindo o ângulo do jogador, então o giro não pode morar lá.</summary>
		private float anguloEspiral;

		/// <summary>Mira travada do Raio Ocular no instante do disparo.</summary>
		private float anguloLaser;

		/// <summary>Sub-estado vanilla (ai[1]) visto no tick anterior. É o que
		/// identifica a TRANSIÇÃO para a investida — ver AcelerarInvestida.</summary>
		private float ai1Antes = -1f;

		// Agendador próprio (fora do ai[] vanilla), com jitter no rearmamento.
		private int olharCooldown = 260;
		private int servosCooldown = 600;
		private int piscadaCooldown = 420;
		private int espiralCooldown = 500;
		private int laserCooldown = 380;
		private int cloneCooldown = 1400;
		private int descanso;

		/// <summary>A Piscada apaga o olho — as Cópias Oculares usam isto para
		/// apagar junto, em vez de seguir o dono até o ponto do teleporte.</summary>
		public bool Escondido => ativo == 3;

		public override void AI(NPC npc)
		{
			if (npc.type != NPCID.EyeofCthulhu || !npc.active)
				return;

			// O sub-estado do tick anterior é lido ANTES de qualquer saída: quem
			// decide a investida é a transição dele, e uma saída que pulasse esta
			// linha deixaria o valor velho e inventaria uma transição depois.
			float ai1Anterior = ai1Antes;
			ai1Antes = npc.ai[1];

			// Fail-safe: sem golpe em curso o olho nunca pode continuar invisível.
			// A IA vanilla do Olho não usa alpha, então zerar aqui é seguro.
			if (ativo == 0 && npc.alpha > 0)
				npc.alpha = 0;

			// Transformação (giro + gore + enxame do Expert): o vanilla manda.
			if (npc.ai[0] == 1f || npc.ai[0] == 2f) {
				Abortar(npc);
				return;
			}

			// Com golpe em curso quem manda no movimento é o golpe, não a vanilla.
			if (ativo == 0)
				AcelerarInvestida(npc, ai1Anterior);

			ContarCooldowns();

			if (ativo != 0) {
				if (!AlvoValido(indiceAlvo) || Main.IsItDay()) {
					Abortar(npc);
					return;
				}

				Player fixo = Main.player[indiceAlvo];
				switch (ativo) {
					case 1: OlharDoVazio(npc, fixo, npc.ai[0] == Fase2); return;
					case 3: PiscadaFantasma(npc, fixo); return;
					case 4: EspiralDeLagrimas(npc); return;
					case 5: ClonesDoOlho(npc); return;
					case 6: LaserOcular(npc, fixo, npc.ai[0] == Fase2); return;
				}
				return;
			}

			if (descanso > 0)
				return;

			// Sem alvo ou de dia, o despawn é assunto da IA vanilla.
			if (!npc.HasValidTarget || Main.IsItDay())
				return;
			Player alvo = Main.player[npc.target];
			if (!alvo.active || alvo.dead)
				return;

			bool fase2 = npc.ai[0] == Fase2;

			// As Cópias vêm antes de tudo porque não mexem no movimento: não
			// disputam a janela de pairar com Piscada/Espiral/Raio, e como só
			// entram quando não há nenhuma viva, nunca passam de duas.
			if (fase2 && cloneCooldown <= 0 && ContarCopias() == 0) {
				IniciarClones(npc);
				return;
			}

			// Os golpes que mexem no movimento (Piscada, Raio e Espiral) só entram
			// na janela de pairar, e disputam a MESMA janela. Todos ficam prontos
			// muito antes de ela abrir — a janela volta a cada ~600 ticks e os
			// cooldowns giram em ~400 — então uma lista por prioridade daria todas
			// as janelas ao golpe de cima e apagaria os outros da luta.
			//
			// Daí o sorteio por peso. A Piscada leva a maior fatia de propósito:
			// o teleporte com investida é o que dá identidade à fase 2.
			if (JanelaDePairar(npc)) {
				bool podePiscar = fase2 && piscadaCooldown <= 0;
				bool podeLaser = laserCooldown <= 0;
				bool podeEspiral = fase2 && espiralCooldown <= 0 && npc.life < npc.lifeMax * LimiarEspiral;

				float pesoPiscar = podePiscar ? PesoPiscada : 0f;
				float pesoLaser = podeLaser ? PesoLaser : 0f;
				float pesoEspiral = podeEspiral ? PesoEspiral : 0f;
				float total = pesoPiscar + pesoLaser + pesoEspiral;

				if (total > 0f) {
					float sorte = Main.rand.NextFloat(total);
					if ((sorte -= pesoPiscar) < 0f) { IniciarPiscada(npc); return; }
					if ((sorte -= pesoLaser) < 0f) { IniciarLaser(npc, fase2); return; }
					IniciarEspiral(npc);
					return;
				}
			}

			if (servosCooldown <= 0) {
				RodaDeServos(npc, alvo, fase2);
				return;
			}
			if (olharCooldown <= 0) {
				IniciarOlhar(npc);
			}
		}

		private void ContarCooldowns()
		{
			if (olharCooldown > 0) olharCooldown--;
			if (servosCooldown > 0) servosCooldown--;
			if (piscadaCooldown > 0) piscadaCooldown--;
			if (espiralCooldown > 0) espiralCooldown--;
			if (laserCooldown > 0) laserCooldown--;
			if (cloneCooldown > 0) cloneCooldown--;
			if (descanso > 0) descanso--;
		}

		/// <summary>
		/// Janela de pairar da IA vanilla (ai[1] == 0, ai[2] ainda longe do
		/// limiar de 200 ticks): um golpe iniciado aqui termina antes de a
		/// vanilla cruzar a transição para a investida.
		/// </summary>
		private static bool JanelaDePairar(NPC npc) => npc.ai[1] == 0f && npc.ai[2] <= 90f;

		private static bool AlvoValido(int indice) => indice >= 0 && indice < Main.maxPlayers
			&& Main.player[indice].active && !Main.player[indice].dead;

		/// <summary>Interrompe o golpe em curso e devolve o olho ao estado vanilla.</summary>
		private void Abortar(NPC npc)
		{
			if (ativo == 0)
				return;

			if (ativo == 3)
				npc.alpha = 0; // a Piscada é a única que apaga o olho

			// Raio interrompido no meio: o feixe não pode continuar varrendo
			// sozinho, já que quem mira o olho é este golpe. Só o servidor apaga
			// — é ele que manda o pacote de morte do projétil para os clientes.
			if (ativo == 6 && Main.netMode != NetmodeID.MultiplayerClient)
				RaioOcular.Apagar(npc.whoAmI);

			ativo = 0;
			etapa = 0;
			timer = 0;
			indiceAlvo = -1;
			// Respiro também na interrupção: o olho não emenda um golpe novo
			// assim que sai da transformação.
			descanso = Descanso;
			npc.netUpdate = true;
		}

		/// <summary>Fecha o golpe, rearma o cooldown próprio e dá o respiro padrão.</summary>
		private void Encerrar(NPC npc)
		{
			ativo = 0;
			etapa = 0;
			timer = 0;
			indiceAlvo = -1;
			descanso = Descanso;
			npc.netUpdate = true;
		}

		// --- Investida vanilla ----------------------------------------------

		/// <summary>
		/// Dá peso à investida da IA vanilla. O ganho entra no tick em que a vanilla
		/// ACABOU de cravar a velocidade — se valesse todo tick o ganho comporia e o
		/// olho viraria um meteoro depois de meio segundo.
		///
		/// Esse tick é reconhecido pela TRANSIÇÃO do sub-estado (ai[1]), não pelo
		/// contador ai[2]. Conferido decompilando a IA (aiStyle == 4): a vanilla
		/// crava a velocidade e troca ai[1] no MESMO tick — pairar/ai[1] 1 -> 2 nas
		/// duas fases, e ai[1] 3 -> 4 na preditiva do Expert. O ai[2] parecia servir
		/// de marca (ele é zerado na largada), mas a preditiva também ENTRA com
		/// ai[2] == -1 (o pairar da fase 2 larga com ai[2] = -1f, o outro ramo com
		/// 0f) e sobe para 0 no tick seguinte: filtrar por ele multiplicaria duas
		/// vezes a mesma investida.
		///
		/// Só a autoridade multiplica: a vanilla também só decide a investida fora
		/// do cliente, e é essa velocidade que sai no SyncNPC logo depois. Se o
		/// cliente multiplicasse junto, multiplicaria o valor velho dele e
		/// divergiria da posição que o servidor manda.
		/// </summary>
		private static void AcelerarInvestida(NPC npc, float ai1Anterior)
		{
			// Sem transição não há velocidade recém-cravada: a investida em curso
			// já foi multiplicada no tick da largada.
			if (npc.ai[1] == ai1Anterior)
				return;

			bool preditiva = npc.ai[1] == 4f;
			bool rampa = npc.ai[1] == 2f;

			if (!preditiva && !rampa)
				return;

			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			if (preditiva)
				npc.velocity *= InvestidaPreditiva;
			else
				npc.velocity *= npc.ai[0] == Fase2 ? InvestidaFase2 : InvestidaFase1;
		}

		// --- Olhar do Vazio -------------------------------------------------

		/// <summary>Mira travada e leque de Raios Psiônicos — pune quem fica parado.</summary>
		private void IniciarOlhar(NPC npc)
		{
			ativo = 1;
			timer = OlharCarga;
			indiceAlvo = npc.target;
			npc.netUpdate = true;
		}

		private void OlharDoVazio(NPC npc, Player alvo, bool fase2)
		{
			timer--;

			if (timer > 0) {
				// Carga: linha de psi pulsando do olho até o alvo.
				if (Main.netMode != NetmodeID.Server) {
					Vector2 mira = Vector2.Normalize(alvo.Center - npc.Center);
					for (int i = 1; i <= 8; i++) {
						float onda = 1f + 0.3f * (float)System.Math.Sin(Main.GameUpdateCount * 0.4f + i * 0.7f);
						Dust d = Dust.NewDustPerfect(npc.Center + mira * i * 26f, DustID.PurpleCrystalShard,
							Vector2.Zero, 140, default, onda);
						d.noGravity = true;
					}
				}

				// Anel de carga abrindo em volta do olho.
				if (timer % 6 == 0)
					Fx.Ring(npc.Center, 34f + (OlharCarga - timer) * 3.4f, 12, DustID.PurpleCrystalShard, 0f);

				if (timer == OlharCarga - 1)
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.5f, Pitch = -0.3f }, npc.Center);
				return;
			}

			DispararLeque(npc, alvo, fase2);
		}

		private void DispararLeque(NPC npc, Player alvo, bool fase2)
		{
			int tiros = fase2 ? OlharLequeFase2 : OlharLequeFase1;
			float abertura = fase2 ? OlharAberturaFase2 : OlharAberturaFase1;
			Vector2 mira = Vector2.Normalize(alvo.Center - npc.Center);

			SoundEngine.PlaySound(SoundID.Item12, npc.Center);
			Fx.Ring(npc.Center, 60f, 12, DustID.PurpleCrystalShard, 2f);
			Fx.Shake(3.5f);

			if (Main.netMode != NetmodeID.MultiplayerClient) {
				int dano = Dmg(fase2 ? OlharDanoFase2 : OlharDanoFase1);
				for (int i = 0; i < tiros; i++) {
					float desvio = (tiros == 1) ? 0f : MathHelper.Lerp(-abertura, abertura, (float)i / (tiros - 1));
					Vector2 direcao = mira.RotatedBy(desvio);
					Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + direcao * 46f, direcao * 22f,
						ModContent.ProjectileType<RaioPsionico>(), dano, 1f, Main.myPlayer);
				}
			}

			olharCooldown = fase2 ? 240 + Main.rand.Next(0, 90) : 300 + Main.rand.Next(0, 120);
			Encerrar(npc);
		}

		// --- Roda de Servos -------------------------------------------------

		/// <summary>Círculo de Servos de Cthulhu em volta do olho, empurrados para fora.</summary>
		private void RodaDeServos(NPC npc, Player alvo, bool fase2)
		{
			// Teto de vivos: com o enxame cheio (o Expert já invoca servos durante
			// a transformação), tenta de novo em breve em vez de queimar o ciclo.
			if (ServosPertos(npc) >= ServosTeto) {
				servosCooldown = ServosRetentativa;
				return;
			}

			servosCooldown = fase2 ? 620 + Main.rand.Next(0, 200) : 780 + Main.rand.Next(0, 240);

			SoundEngine.PlaySound(SoundID.Roar, npc.Center);
			Fx.Ring(npc.Center, ServosRaio, 18, DustID.Shadowflame, 2.5f);
			Fx.Burst(npc.Center, npc.width * 0.6f, 18, DustID.Shadowflame, 5f);

			if (Main.netMode == NetmodeID.MultiplayerClient) {
				Encerrar(npc);
				return;
			}

			int quantos = fase2 ? ServosFase2 : ServosFase1;
			for (int i = 0; i < quantos; i++) {
				Vector2 dir = (MathHelper.TwoPi * i / quantos).ToRotationVector2();
				Vector2 nascimento = npc.Center + dir * ServosRaio;

				int indice = NPC.NewNPC(npc.GetSource_FromAI(), (int)nascimento.X, (int)nascimento.Y,
					NPCID.ServantofCthulhu, 0, 0f, 0f, 0f, 0f, npc.target);

				if (indice >= Main.maxNPCs)
					continue; // mundo sem slot livre: pula em vez de indexar lixo

				// Empurrão para fora + leve mira: o círculo abre antes de caçar.
				NPC servo = Main.npc[indice];
				Vector2 mira = Vector2.Normalize(alvo.Center - servo.Center) * 1.6f;
				servo.velocity = dir * ServosEmpurrao + mira;
			}

			Encerrar(npc);
		}

		private static int ServosPertos(NPC npc)
		{
			int contagem = 0;
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC outro = Main.npc[i];
				if (outro.active && outro.type == NPCID.ServantofCthulhu
					&& outro.DistanceSQ(npc.Center) < ServosAlcance * ServosAlcance)
					contagem++;
			}
			return contagem;
		}

		// --- Piscada Fantasma (fase 2) --------------------------------------

		/// <summary>Some, reaparece colado no alvo e investe em linha reta.</summary>
		private void IniciarPiscada(NPC npc)
		{
			ativo = 3;
			etapa = 1;
			timer = PiscadaSome;
			indiceAlvo = npc.target;
			npc.netUpdate = true;
		}

		private void PiscadaFantasma(NPC npc, Player alvo)
		{
			switch (etapa) {
				case 1:
					// Desaparecer: o olho para no ar, fica inofensivo por contato
					// (alpha não bloqueia dano no Terraria) e a poeira converge.
					npc.alpha = System.Math.Min(255, npc.alpha + 11);
					npc.damage = 0;
					npc.velocity *= 0.85f;

					if (timer % 5 == 0)
						Fx.Ring(npc.Center, 20f + timer * 3.2f, 10, DustID.Shadowflame, -1.5f);

					if (--timer <= 0) {
						// Teleporte: um canto livre da arena, sempre a uma distância
						// legível. Só a autoridade reposiciona — no cliente a posição
						// chega pela sincronização do servidor.
						if (Main.netMode != NetmodeID.MultiplayerClient) {
							Vector2 destino = Vector2.Zero;
							bool achou = false;
							for (int tentativa = 0; tentativa < 8; tentativa++) {
								float angulo = Main.rand.NextFloat(MathHelper.TwoPi);
								Vector2 ponto = alvo.Center + angulo.ToRotationVector2()
									* Main.rand.NextFloat(PiscadaDistancia * 0.88f, PiscadaDistancia * 1.12f);
								if (Collision.SolidCollision(ponto - npc.Size * 0.5f, npc.width, npc.height))
									continue; // dentro de parede: sorteia outro canto
								destino = ponto;
								achou = true;
								break;
							}

							// Sem canto livre nas 8 tentativas, não teleporta: o olho
							// reaparece onde está em vez de entrar na pedra.
							if (achou) {
								npc.Center = destino;
								npc.velocity = Vector2.Zero;
								npc.netUpdate = true;
							}
						}

						npc.alpha = 255; // ainda invisível: reaparece no fim do telegraph
						etapa = 2;
						timer = PiscadaReaparece;
					}
					return;

				case 2:
					// Telegraph: anel fechando no ponto onde o olho vai abrir.
					npc.alpha = 255;
					npc.damage = 0;
					npc.velocity *= 0.8f;

					if (timer % 4 == 0)
						Fx.Ring(npc.Center, 30f + (PiscadaReaparece - timer) * 5.4f, 14, DustID.PurpleCrystalShard, 0f);

					if (--timer <= 0) {
						npc.alpha = 0;
						direcaoInvestida = Vector2.Normalize(alvo.Center - npc.Center);

						SoundEngine.PlaySound(SoundID.Roar, npc.Center);
						Fx.Burst(npc.Center, npc.width * 0.7f, 22, DustID.Shadowflame, 6f);
						Fx.Shake(6f);

						etapa = 3;
						timer = PiscadaInvestida;
						npc.netUpdate = true;
					}
					return;

				case 3:
					// Investida: re-afirma o movimento a cada tick — a IA vanilla
					// roda antes deste hook e tentaria retomar o controle.
					npc.velocity = direcaoInvestida * PiscadaVelocidade;
					npc.rotation = direcaoInvestida.ToRotation() - MathHelper.PiOver2;

					if (Main.netMode != NetmodeID.Server && timer % 2 == 0) {
						Dust d = Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(npc.width * 0.35f, npc.height * 0.35f),
							DustID.Shadowflame, -direcaoInvestida * 1.5f, 120, default, 1.3f);
						d.noGravity = true;
					}

					if (--timer <= 0) {
						// Rearme curto: era 660-900, o que fazia o teleporte
						// aparecer só de vez em quando. Agora ele volta quase
						// toda janela de pairar (o sorteio de peso é quem
						// impede que ele tome todas).
						piscadaCooldown = Main.rand.Next(340, 480);
						Encerrar(npc);
					}
					return;
			}
		}

		// --- Espiral de Lágrimas (fase 2 tardia) ----------------------------

		/// <summary>Gira no lugar cuspindo raios radiais em espiral — obriga movimento circular.</summary>
		private void IniciarEspiral(NPC npc)
		{
			ativo = 4;
			etapa = 1;
			timer = EspiralCarga;
			anguloEspiral = npc.rotation;
			indiceAlvo = npc.target;
			npc.netUpdate = true;
		}

		private void EspiralDeLagrimas(NPC npc)
		{
			if (etapa == 1) {
				// Carga: freia e anuncia o giro.
				npc.velocity *= 0.8f;
				npc.rotation = anguloEspiral;
				Fx.Ring(npc.Center, 60f + (EspiralCarga - timer) * 4f, 12, DustID.PurpleCrystalShard, 0f);

				if (--timer <= 0) {
					etapa = 2;
					timer = EspiralDuracao;
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.6f, Pitch = -0.5f }, npc.Center);
					npc.netUpdate = true;
				}
				return;
			}

			// Giro próprio, em acumulador: escrever npc.rotation direto brigaria com
			// o lerp que a vanilla faz todo tick perseguindo o ângulo do jogador.
			anguloEspiral = MathHelper.WrapAngle(anguloEspiral + EspiralGiro);
			npc.rotation = anguloEspiral;

			// "Gira no lugar": o freio precisa ser mais forte que a aceleração
			// (0,07/tick) que a vanilla aplica no pairar, senão o olho deriva.
			npc.velocity *= 0.8f;
			if (npc.velocity.LengthSquared() < 0.09f)
				npc.velocity = Vector2.Zero;

			if (Main.netMode != NetmodeID.Server && timer % 3 == 0)
				Fx.Ring(npc.Center, 52f, 8, DustID.PurpleCrystalShard, 1.2f);

			if (timer % EspiralIntervalo == 0) {
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int dano = Dmg(EspiralDano);
					for (int braco = 0; braco < 2; braco++) {
						Vector2 direcao = (anguloEspiral + braco * MathHelper.Pi).ToRotationVector2();
						Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + direcao * 46f, direcao * 22f,
							ModContent.ProjectileType<RaioPsionico>(), dano, 1f, Main.myPlayer);
					}
				}
				SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.55f }, npc.Center);
			}

			if (--timer <= 0) {
				espiralCooldown = Main.rand.Next(540, 720);
				Encerrar(npc);
			}
		}

		// --- Cópia Ocular ---------------------------------------------------

		/// <summary>Quantas cópias vivas o Olho tem agora (o teto é duas).</summary>
		private static int ContarCopias()
		{
			int quantas = 0;
			int tipo = ModContent.ProjectileType<CopiaOcular>();
			for (int i = 0; i < Main.maxProjectiles; i++) {
				Projectile p = Main.projectile[i];
				if (p.active && p.type == tipo)
					quantas++;
			}
			return quantas;
		}

		/// <summary>O Olho enlouquece e se desdobra em dois sósias idênticos. Só o
		/// verdadeiro toma dano — e acertá-lo NÃO desfaz as cópias, que vivem os
		/// seus 15 s. Ver <see cref="CopiaOcular"/>.</summary>
		private void IniciarClones(NPC npc)
		{
			ativo = 5;
			etapa = 1;
			timer = CloneCarga;
			indiceAlvo = npc.target;
			npc.netUpdate = true;

			SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.9f, Pitch = -0.25f }, npc.Center);
			Fx.Burst(npc.Center, npc.width * 0.6f, 16, DustID.Shadowflame, 4f);
		}

		private void ClonesDoOlho(NPC npc)
		{
			// "Fica doidão": treme, gira e puxa poeira enquanto as cópias tomam forma.
			npc.rotation += Main.rand.NextFloat(-0.16f, 0.16f);
			npc.velocity += Main.rand.NextVector2Circular(0.35f, 0.35f);
			if (npc.velocity.Length() > 7f)
				npc.velocity = Vector2.Normalize(npc.velocity) * 7f;

			if (timer % 12 == 0)
				Fx.Shake(2.6f);

			if (Main.netMode != NetmodeID.Server) {
				if (Main.rand.NextBool(2)) {
					Vector2 borda = npc.Center + Main.rand.NextVector2CircularEdge(150f, 150f);
					Dust d = Dust.NewDustPerfect(borda, DustID.PurpleCrystalShard,
						(npc.Center - borda) * 0.05f, 130, default, 1.2f);
					d.noGravity = true;
				}

				if (timer % 8 == 0)
					Fx.Ring(npc.Center, 70f + (CloneCarga - timer) * 2.2f, 12, DustID.Shadowflame, -0.5f);
			}

			if (--timer > 0)
				return;

			SoltarClones(npc);
			cloneCooldown = CloneCooldownMin + Main.rand.Next(0, CloneCooldownVar);
			Encerrar(npc);
		}

		private void SoltarClones(NPC npc)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			int tipo = ModContent.ProjectileType<CopiaOcular>();
			for (int i = 0; i < CloneQuantos; i++) {
				float lado = i == 0 ? -1f : 1f;

				// Semente própria de cada cópia: ela decide o ângulo e o raio da
				// órbita (ver CopiaOcular.Ancora) e vai no ai[2], que é
				// sincronizado — todas as máquinas montam a mesma formação.
				float semente = Main.rand.NextFloat();
				Vector2 nascimento = CopiaOcular.Ancora(npc, lado, semente, 0f);

				// Nasce já no ponto de órbita: se nascesse no olho, a cópia
				// "escorregaria" até lá e entregaria qual é o verdadeiro.
				Projectile.NewProjectile(npc.GetSource_FromAI(), nascimento, Vector2.Zero,
					tipo, 0, 0f, Main.myPlayer, npc.whoAmI, lado, semente);
			}

			SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.7f, Pitch = -0.2f }, npc.Center);
			Fx.Burst(npc.Center, 120f, 22, DustID.PurpleCrystalShard, 6f);
		}

		// --- Raio Ocular ----------------------------------------------------

		/// <summary>O olho trava no alvo, carrega (o pré-aviso, com o caminho do
		/// feixe desenhado no ar) e dispara um laser vermelho que varre o campo.</summary>
		private void IniciarLaser(NPC npc, bool fase2)
		{
			ativo = 6;
			etapa = 1;
			timer = RaioOcular.Carga;
			indiceAlvo = npc.target;
			anguloLaser = RaioOcular.AnguloParaOJogador(npc);
			npc.netUpdate = true;

			// O feixe é uma entidade só, que faz a carga e o disparo: nasce aqui
			// e vive Carga + Duracao ticks, os mesmos deste golpe.
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero,
					ModContent.ProjectileType<RaioOcular>(), Dmg(fase2 ? LaserDanoFase2 : LaserDanoFase1),
					0f, Main.myPlayer, npc.whoAmI);
			}
		}

		private void LaserOcular(NPC npc, Player alvo, bool fase2)
		{
			if (etapa == 1) {
				// Carga: a pupila segue o alvo e o olho freia no ar.
				anguloLaser = (alvo.Center - npc.Center).ToRotation();
				npc.rotation = anguloLaser;
				npc.velocity *= 0.9f;

				if (timer % 12 == 0)
					Fx.Shake(2.2f);

				// Poeira vermelha fechando em anel sobre a pupila, junto com a linha
				// de aviso que o próprio feixe desenha: o pré-aviso do Raio é este.
				if (Main.netMode != NetmodeID.Server && timer % 4 == 0)
					Fx.Ring(npc.Center, 40f + (RaioOcular.Carga - timer) * 2.6f, 10, DustID.GemRuby, -0.8f);

				if (--timer <= 0) {
					etapa = 2;
					timer = RaioOcular.Duracao;
					// Quem trava a mira é o disparo, não a carga inteira: foi ela
					// que avisou o jogador para sair da frente.
					anguloLaser = (alvo.Center - npc.Center).ToRotation();
					npc.netUpdate = true;
				}
				return;
			}

			// Disparo: a pupila acompanha a varredura do feixe e o olho fica
			// quase parado — a mesma conta que o projétil faz por conta própria.
			float progresso = (RaioOcular.Duracao - timer) / (float)RaioOcular.Duracao;
			npc.rotation = RaioOcular.Angulo(anguloLaser, progresso);
			npc.velocity *= 0.86f;
			if (npc.velocity.LengthSquared() < 0.09f)
				npc.velocity = Vector2.Zero;

			if (--timer <= 0) {
				laserCooldown = fase2 ? 420 + Main.rand.Next(0, 120) : 520 + Main.rand.Next(0, 160);
				Encerrar(npc);
			}
		}

		/// <summary>Dano clássico escalado pelo regime vanilla (expert x2, master x3).</summary>
		private static int Dmg(int classic)
		{
			return (int)(classic * Main.GameModeInfo.EnemyDamageMultiplier);
		}
	}
}
