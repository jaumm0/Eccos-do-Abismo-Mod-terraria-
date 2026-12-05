using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.BossItems;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.NPCs.Enemies;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Projectiles.Hostile;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// O Guardião Esquecido — primeiro chefe de "Ecos do Abismo".
	///
	/// Uma antiga entidade de pedra e armadura que protege um segredo nas
	/// profundezas. O núcleo do peito está SELADO por prongas de ouro — enquanto
	/// o selo segura, a luta é pesada e previsível (Fase 1).
	///
	/// FASE 2 — o selo se quebra. Quando a vida cai abaixo de 50%, o chefe
	/// ENTRA EM TRANSFORMAÇÃO (StateTransform): trava os ataques, o núcleo pulsa
	/// acelerando, runas acendem, energia vaza da armadura, o chão reage em ondas
	/// e a armadura se despede numa explosão — aí ele volta com a aparência e os
	/// padrões da fase liberada (mesma silhueta, mais poder).
	///
	/// ESTRUTURA MULTI-PARTE: este NPC é o CORPO (cabeça + torso desenhados aqui).
	/// As mãos (GuardiaoEsquecidoMao x2) e os pilares rúnicos (GuardiaoEsquecidoPilar
	/// x2) são NPCs ligados, respawnados pelo watchdog EnsureParts() — visuais, não
	/// tomam nem causam dano, e somem junto com o corpo.
	///
	/// Maquina de estados (NPC.ai[0]):
	///   F1: Perseguicao → Salva → Esmagamento → Convocacao
	///   F2: + Investida (atravessa terreno), Chuva de Meteoros (teleguiados no
	///       chão), Nova Sombria (radial), Rasgo Dimensional (lâmina em sequência)
	///   <25% (fase 3 do corpo): pedras orbitam e a arena corrompe mais rápido.
	/// </summary>
	[AutoloadBossHead]
	public class GuardiaoEsquecido : ModNPC
	{
		private const float Phase2LifeRatio = 0.4f;   // TRANSITION → Fase 2 (cerimônia do selo quebrado)
		private const float Phase3LifeRatio = 0.2f;   // ENRAGE — acelera padrões, não dano
		private const float SealsLifeRatio = 0.75f;   // SEAL_PHASE — barreira de selos

		// Transformação: duração e o tick em que a aparência troca (cinemática).
		private const float TransformDuration = 400f;
		private const float TransformVisualSwap = 300f;

		// Mecânica dos SELOS (75%): quantos selos e quanta vida cada um tem.
		// PONTO DE BALANCEAMENTO da mecânica: HP dos selos + dano de contato deles.
		public const int SealCount = 4;               // 3–5 pela spec: 4 dá leitura limpa
		public const int ShieldSealLife = 900;        // HP do selo-escudo
		public const int RainSealLife = 550;          // HP do selo da chuva (Fase 2)
		public const int RainSealDamage = 40;         // contato durante a QUEDA (depois vira 0)
		public const int HandDamage = 45;             // dano de contato da mão NO dash

		// Valor de ai[0] do corpo durante a transformação — lido pelos pilares
		// (GuardiaoEsquecidoPilar) para fincar no chão e canalizar o ritual.
		public const float TransformStateValue = 5f;

		// Estados da maquina de ataques (armazenados em NPC.ai[0]).
		// IDLE=Chase · ATTACK=Volley/Slam/Summon/Hands/Beam · SEAL_PHASE=Seals ·
		// TRANSITION=Transform · PHASE_2=Rain/Nova/Laser/SealRain/Prison ·
		// ENRAGE= vida<Phase3LifeRatio (multiplicador, não um estado dedicado) ·
		// DEATH=OnKill (hook padrão tML).
		private const float StateChase = 0f;      // IDLE: perseguição + escolha de ataque
		private const float StateVolley = 1f;     // ATTACK: rajada roxa
		private const float StateSlam = 2f;       // ATTACK: esmagamento (impacto no chão)
		private const float StateSummon = 3f;     // ATTACK: invocação de soldados
		private const float StateDash = 4f;       // PHASE_2: teleport + investida
		private const float StateTransform = TransformStateValue; // TRANSITION (40%)
		private const float StateRain = 6f;       // PHASE_2: chuva de meteoros
		private const float StateNova = 7f;       // PHASE_2: explosão sombria
		private const float StateLaser = 8f;      // PHASE_2: rasgo dimensional
		private const float StateBeam = 10f;      // ATTACK: feixe do cristal (carga→disparo)

		// Estados lidos pelas partes ligadas (mão e selo leem NPC.ai do corpo).
		public const float StateHands = 9f;       // ATTACK: ataque das mãos (cacar→alvo→dash)
		public const float StatePrison = 12f;     // PHASE_2: prisão das mãos
		public const float StateSeals = 11f;      // SEAL_PHASE (75%): barreira dos selos
		private const float StateSealRain = 13f;  // PHASE_2: chuva de selos

		/// <summary>
		/// Multiplicador global de velocidade/ritmo: Fase 2 acelera ~10% e o
		/// ENRAGE (20%) empilha +25% — dificuldade vem dos PADRÕES e do ritmo,
		/// nunca de dano (regra da spec).
		/// </summary>
		private float SpeedMult {
			get {
				float mult = NPC.life < NPC.lifeMax * Phase2LifeRatio ? 1.1f : 1f;
				if (NPC.life < NPC.lifeMax * Phase3LifeRatio)
					mult *= 1.25f;
				return mult;
			}
		}

		private ref float State => ref NPC.ai[0];
		private ref float Timer => ref NPC.ai[1];
		private ref float AttackCounter => ref NPC.ai[2];
		private ref float SubTimer => ref NPC.ai[3];

		// Alpha do corpo (0 invisível → 1 visível) — usado pelo fade do teleport.
		private ref float FadeAlpha => ref NPC.localAI[3];

		// Texturas das partes desenhadas pelo corpo principal — cabeça e torso são
		// desenhados separados (a cabeça flutua e tem animação própria). Mãos e
		// pilares são NPCs ligados (GuardiaoEsquecidoMao / GuardiaoEsquecidoPilar).
		// (request imediato: o boss pode nascer a qualquer momento)
		private static Asset<Texture2D> _texCorpoF1;
		private static Asset<Texture2D> _texCorpoF2;
		private static Asset<Texture2D> _texCabecaF1;
		private static Asset<Texture2D> _texCabecaF2;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1; // desenho próprio: frames cortados na mão no PreDraw
			const string basePath = "EcosDoAbismo/Content/NPCs/Bosses/";
			_texCorpoF1 = ModContent.Request<Texture2D>(basePath + "GuardiaoEsquecido_Corpo", AssetRequestMode.ImmediateLoad);
			_texCorpoF2 = ModContent.Request<Texture2D>(basePath + "GuardiaoEsquecido_Corpo_F2", AssetRequestMode.ImmediateLoad);
			_texCabecaF1 = ModContent.Request<Texture2D>(basePath + "GuardiaoEsquecido_Cabeca", AssetRequestMode.ImmediateLoad);
			_texCabecaF2 = ModContent.Request<Texture2D>(basePath + "GuardiaoEsquecido_Cabeca_F2", AssetRequestMode.ImmediateLoad);

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				PortraitScale = 0.6f,
				PortraitPositionXOverride = 0,
				PortraitPositionYOverride = 0
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			// Escala 2.2x: o Guardião é um COLOSSO — tem que dominar a tela sobre
			// o jogador (as partes ligadas e as âncoras acompanham via NPC.scale).
			// Histórico: 110x140 / 1.0 → 140x180 / 1.3 → 172x222 / 1.6 → 230x300 / 2.2
			//   → 170x180 / 2.2 (hitbox SÓ no torso).
			// O hitbox cobre apenas o TORSO (F1 64x80 → 141x176; F2 96x96 → 211x211):
			// a cabeça flutua FORA do hitbox (decorativa) e o vazio ao redor do sprite
			// não machuca mais — no playtest a área abaixo do desenho dava dano.
			NPC.width = 170;
			NPC.height = 180;
			NPC.scale = 2.2f;
			NPC.aiStyle = -1; // IA propria

			NPC.damage = 78;
			NPC.defense = 30;
			NPC.lifeMax = 14000;
			NPC.knockBackResist = 0f;

			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.noGravity = true;  // voo: persegue o jogador pelo ar, pairando
			NPC.noTileCollide = false;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = Item.buyPrice(gold: 12);

			Music = MusicID.Boss2;
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: true);
			Player player = Main.player[NPC.target];

			// Fase 2 NÃO é "vida < 40%": é vida < 40% E transformação concluída.
			bool transforming = State == StateTransform;
			bool phase2 = NPC.life < NPC.lifeMax * Phase2LifeRatio && !transforming;
			bool phase3 = NPC.life < NPC.lifeMax * Phase3LifeRatio; // ENRAGE

			// Invulnerabilidade SEMPRE decidida por um único lugar — nenhum
			// ataque altera isso de forma concorrente (regra 10 da spec).
			NPC.dontTakeDamage = false;

			// FadeAlpha (localAI[3]) é gerenciado EXCLUSIVAMENTE pelo dash:
			// fora dele o corpo/cabeça devem ficar 100% visíveis (o valor
			// nasce 0 no localAI — sem este reset, o boss nunca apareceria).
			if (State != StateDash)
				FadeAlpha = 1f;

			// BRILHO DO NÚCLEO + COR POR ATAQUE (assinatura Infernum/Golem: os
			// olhos do Golem piscam uma cor por ataque). O cristal do peito
			// pulsa na COR do golpe que está carregando — o jogador aprende a
			// ler: laranja = esmagamento, azul = feixe, fogo = meteoros...
			// A luz é o primeiro telegraph do ataque.
			if (Main.netMode != NetmodeID.Server) {
				float pulse = (float)System.Math.Sin(Main.GameUpdateCount * 0.12f) * 0.12f;
				float coreGlow = 0.45f + pulse;
				Vector3 coreColor = new Vector3(0.45f, 0.15f, 1.05f); // repouso: roxo do Vazio

				switch (State) {
					case StateSlam:
						coreGlow = 0.95f + pulse;
						coreColor = new Vector3(1.25f, 1.1f, 0.85f); // BRANCO — o peso
						break;
					case StateHands:
					case StatePrison:
						coreGlow = 0.95f + pulse;
						coreColor = new Vector3(1.3f, 0.55f, 0.15f); // LARANJA — os punhos
						break;
					case StateBeam:
					case StateLaser:
						coreGlow = 1.05f + pulse;
						coreColor = new Vector3(0.3f, 0.9f, 1.35f); // CIANO — o feixe
						break;
					case StateVolley:
						coreGlow = 0.9f + pulse;
						coreColor = new Vector3(0.35f, 0.5f, 1.3f); // AZUL — as salvas
						break;
					case StateRain:
						coreGlow = 1.0f + pulse;
						coreColor = new Vector3(1.35f, 0.4f, 0.2f); // FOGO — os meteoros
						break;
					case StateNova:
						coreGlow = 1.0f + pulse;
						coreColor = new Vector3(1.2f, 0.3f, 1.1f); // MAGENTA — a nova
						break;
					case StateDash:
						coreGlow = 0.95f + pulse;
						coreColor = new Vector3(0.8f, 0.2f, 1.15f); // SOMBRA — o teleporte
						break;
					case StateSummon:
						coreGlow = 0.85f + pulse;
						coreColor = new Vector3(0.5f, 1.25f, 0.5f); // VERDE — os soldados
						break;
					case StateSeals:
					case StateSealRain:
						coreGlow = 0.9f + pulse;
						coreColor = new Vector3(1.2f, 0.9f, 0.35f); // OURO — os selos
						break;
					case StateTransform:
						coreGlow = 0.7f + 0.5f * System.Math.Min(Timer / TransformDuration, 1f);
						coreColor = new Vector3(1.1f, 1.0f, 1.2f); // BRANCO crescente — a cerimônia
						break;
				}

				Vector2 coreLight = NPC.Center + new Vector2(0f, -8f * NPC.scale);
				Lighting.AddLight(coreLight, coreColor.X * coreGlow, coreColor.Y * coreGlow, coreColor.Z * coreGlow);
			}

			// Gatilho da SEAL_PHASE (75%): interrompe qualquer ataque. TRAVA em
			// localAI[2] — a mecânica acontece UMA vez (regra 11 da spec). O
			// State != StateSeals evita re-entrar todo tick (Timer zera sem isso).
			if (State != StateSeals && !transforming && NPC.localAI[2] == 0f && NPC.life < NPC.lifeMax * SealsLifeRatio) {
				SetState(StateSeals);
			}

			// Gatilho da transformação (40%): mesmo mecanismo do selo dos pilares.
			// TRAVA: localAI[1] marca "cerimônia já concluída" — sem isso, ao terminar
			// a transformação o gatilho dispara de novo no tick seguinte (vida segue
			// < 40%) e o boss fica em loop: invulnerável + visual voltando pra Fase 1.
			if (!transforming && State != StateSeals && NPC.localAI[1] == 0f && NPC.life < NPC.lifeMax * Phase2LifeRatio) {
				SetState(StateTransform);
				transforming = true;
			}

			// Se o alvo morreu ou sumiu, o Guardiao se aquieta e desaparece.
			if (player.dead || !player.active) {
				NPC.dontTakeDamage = false;
				NPC.velocity.X *= 0.95f;
				NPC.velocity.Y += 0.3f;
				NPC.timeLeft = 10;
				return;
			}

			// Fase 3: o corpo se desfaz — pedras orbitam o chefe (spawna uma vez).
			if (phase3 && NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 4; i++) {
						int rock = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center,
							Vector2.Zero, ModContent.ProjectileType<PedraOrbital>(), 45, 1.5f, Main.myPlayer);
						Main.projectile[rock].ai[0] = i / 4f * MathHelper.TwoPi; // ângulo inicial
						Main.projectile[rock].ai[1] = NPC.whoAmI;
					}
				}

				Fx.Ring(NPC.Center, 110f, 24, DustID.BlueCrystalShard, 1.5f);
				Fx.Shake(6f);
			}

			// Partes ligadas: 2 mãos + 2 pilares. Watchdog periódico — se alguma
			// parte sumir (cap de NPCs, chunks, etc.), ela é respawnada.
			if (Main.netMode != NetmodeID.MultiplayerClient && Timer % 20f == 0f)
				EnsureParts();

			// Aura da Fase 2: partículas orbitando + vazamento de energia.
			// (client-side: dust é cosmético e roda em cada tela)
			if (phase2) {
				// ENRAGE: mais partículas (ritmo do aura dobra).
				int rate = phase3 ? 1 : 2;
				if (Main.netMode != NetmodeID.Server && Main.GameUpdateCount % rate == 0) {
					float ang = NPC.ai[3] * 0.11f + Main.GameUpdateCount * 0.03f;
					Vector2 orbit = NPC.Center + new Vector2(
						(float)System.Math.Cos(ang) * 70f, (float)System.Math.Sin(ang) * 52f - 10f);
					Dust d = Dust.NewDustPerfect(orbit, phase3 ? DustID.Shadowflame : DustID.PurpleCrystalShard,
						new Vector2(0f, Main.rand.NextFloat(-0.8f, -0.2f)), 120, default, Main.rand.NextFloat(1.0f, 1.6f));
					d.noGravity = true;

					if (Main.rand.NextBool(4)) {
						// Vazamento: energia escapa pelas rachaduras da armadura.
						Vector2 crack = NPC.position + new Vector2(Main.rand.NextFloat(8f, NPC.width - 8f), Main.rand.NextFloat(20f, NPC.height - 30f));
						Dust d2 = Dust.NewDustPerfect(crack, DustID.Shadowflame,
							new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(-2f, -1f)), 140, default, 1.2f);
						d2.noGravity = true;
					}
				}
			}

			// Luz própria do chefe: contida na F1, saturada e pulsante na F2.
			float glow = 0.55f + 0.15f * (float)System.Math.Sin(Main.GameUpdateCount * 0.08f);
			if (phase2)
				Lighting.AddLight(NPC.Center, 0.35f * glow, 0.12f * glow, 0.7f * glow * 1.6f);
			if (phase2 && phase3) // ENRAGE: o cristal incandesce
				Lighting.AddLight(NPC.Center, 0.3f * glow, 0.15f * glow, 0.9f * glow);
			else if (!phase2)
				Lighting.AddLight(NPC.Center, 0.16f * glow, 0.08f * glow, 0.3f * glow);

			// Reação da ARENA fase 2: runas e pilares de energia brotam perto do chefe.
			if (phase2 && Main.netMode != NetmodeID.Server && Timer % 150f == 0f) {
				for (int i = 0; i < 3; i++) {
					Vector2 spot = NPC.Bottom + new Vector2(Main.rand.NextFloat(-260f, 260f), Main.rand.NextFloat(-10f, 10f));
					Fx.Ring(spot, 26f, 8, DustID.PurpleCrystalShard, 0.6f);
					Fx.Telegraph(spot + new Vector2(0f, 8f), 10f, 6, DustID.Shadowflame);
				}
			}

			// Checar "no chao" ANTES de aplicar gravidade neste tick.
			bool grounded = NPC.velocity.Y == 0f;

			Timer++;
			NPC.spriteDirection = NPC.direction;

			switch (State) {
				case StateChase:
					ChaseState(player, grounded, phase2);
					break;

				case StateVolley:
					VolleyState(player, phase2);
					break;

				case StateSlam:
					SlamState(player, grounded);
					break;

				case StateSummon:
					SummonState();
					break;

				case StateDash:
					DashState(player);
					break;

				case StateTransform:
					TransformState();
					break;

				case StateRain:
					RainState(player, phase3);
					break;

				case StateNova:
					NovaState(player);
					break;

				case StateLaser:
					LaserState(player);
					break;

				case StateHands:
					HandsState(player);
					break;

				case StateBeam:
					BeamState(player);
					break;

				case StateSeals:
					SealsState(player);
					break;

				case StatePrison:
					PrisonState(player);
					break;

				case StateSealRain:
					SealRainState(player);
					break;
			}

			// Velocidade terminal de queda.
			if (NPC.velocity.Y > 12f)
				NPC.velocity.Y = 12f;
		}

		/// <summary>
		/// Voo: persegue o jogador horizontalmente e paira acima dele no ar.
		/// Escolhe o proximo ataque quando o timer enche.
		/// </summary>
		private void ChaseState(Player player, bool grounded, bool phase2) {
			float dir = player.Center.X > NPC.Center.X ? 1f : -1f;
			float speed = phase2 ? 7f : 4.5f;

			// Horizontal igual ao andar; vertical persegue um ponto de pairar
			// (~64px acima do jogador), desacelerando perto do alvo.
			NPC.velocity.X += (dir * speed - NPC.velocity.X) * 0.08f;
			// Paira bem rente ao jogador (a base do torso fica ~5px acima da cabeça
			// dele). Baixado duas vezes no playtest: pairava alto demais e saía da tela.
			float hoverY = player.Center.Y - 10f - NPC.height * 0.3f;
			NPC.velocity.Y += ((hoverY - NPC.Center.Y) * 0.02f - NPC.velocity.Y) * 0.08f;

			// Contorna obstaculo: se empurrou contra parede, sobe por cima.
			if (NPC.collideX && System.Math.Abs(NPC.velocity.Y) < 2f)
				NPC.velocity.Y = -4f;

			// Cooldown entre ataques: Fase 1 é lenta e legível; Fase 2 encurta;
			// ENRAGE fecha ainda mais (dificuldade vem do ritmo, não do dano).
			float chaseDuration = NPC.life < NPC.lifeMax * Phase3LifeRatio ? 130f
				: phase2 ? 160f * SpeedMult
				: 300f;
			if (Timer < chaseDuration)
				return;

			// Sorteio ANTI-REPETIÇÃO (Infernum/Golem: nunca repete os 2 últimos
			// ataques). O histórico viaja EMPACOTADO em AttackCounter (ai[2]):
			// parte alta = ataque atual, parte baixa = anterior — nada de campo
			// novo pra sincronizar. Valores < 1000 = histórico limpo (início da
			// luta ou pós-cerimônia).
			int cur = AttackCounter >= 1000f ? (int)(AttackCounter / 1000f) : -1;
			int prev = AttackCounter >= 1000f ? (int)AttackCounter % 1000 : -1;

			int chosen;
			do {
				chosen = Main.rand.Next(phase2 ? 8 : 4);
			} while (chosen == cur || chosen == prev);
			AttackCounter = chosen * 1000f + cur;

			if (!phase2) {
				switch (chosen) {
					case 0: SetState(StateVolley); break;  // rajada roxa
					case 1: SetState(StateHands); break;   // ataque das mãos
					case 2: SetState(StateBeam); break;    // feixe do cristal
					default: SetState(StateSlam); break;   // esmagamento
				}
				return;
			}

			switch (chosen) {
				case 0: SetState(StateVolley); break;
				case 1: SetState(CountSoldiers() < 2 ? StateSummon : StateSlam); break;
				case 2: SetState(StateDash); break;          // teleport + investida
				case 3: SetState(StateSealRain); break;      // chuva de selos
				case 4: SetState(StatePrison); break;        // prisão das mãos
				case 5: SetState(StateRain); break;          // chuva de meteoros
				case 6: SetState(StateNova); break;
				default: SetState(StateLaser); break;
			}
		}

		/// <summary>
		/// Para e dispara salvas de esferas de Vazio. Fase 2: mais tiros por salva
		/// e a última solta Orbes Perseguidores (padrão diferente de voo).
		/// </summary>
		private void VolleyState(Player player, bool phase2) {
			NPC.velocity.X *= 0.9f;
			NPC.velocity.Y *= 0.92f; // paira enquanto atira
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.15f;

			// Carga visível entre salvas: energia converge para o cristal
			// (leitura de "a próxima salva está vindo").
			if (Timer > 8f && Main.netMode != NetmodeID.Server) {
				Vector2 core = NPC.Center + new Vector2(0f, -8f * NPC.scale);
				Vector2 rim = core + Main.rand.NextVector2Circular(70f, 70f);
				Dust d = Dust.NewDustPerfect(rim, DustID.BlueCrystalShard, (core - rim) * 0.06f, 90, default, 1.1f);
				d.noGravity = true;
			}

			if (Timer >= 40f) {
				Timer = 0f;
				SubTimer++;

				// Telegraph do disparo: anel de carga + flash de boca (muzzle flash).
				Vector2 muzzle = NPC.Center + new Vector2(0f, -8f * NPC.scale);
				Fx.Ring(muzzle, 46f, 12, DustID.BlueCrystalShard, 1.6f);
				Fx.Burst(muzzle, 26f, 6, DustID.PurpleCrystalShard, 3f);
				Fx.Shake(2.5f);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					int fan = phase2 ? 5 : 3;
					for (int i = 0; i < fan; i++) {
						float spread = (i - (fan - 1) / 2f) * 0.18f;
						Vector2 vel = aim.RotatedBy(spread) * 9f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<BolaDeVazio>(), 55, 1f, Main.myPlayer);
					}

					// Fase 2: orbes teleguiados saem da última salva.
					if (phase2 && SubTimer == 3f) {
						for (int i = 0; i < 2; i++) {
							Vector2 vel = Vector2.Normalize(player.Center - NPC.Center).RotatedBy(i == 0 ? 0.9f : -0.9f) * 7f;
							Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(i == 0 ? 30f : -30f, -30f), vel,
								ModContent.ProjectileType<OrbePerseguidor>(), 42, 1f, Main.myPlayer);
						}
					}
				}

				SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
			}

			if (SubTimer >= (phase2 ? 4f : 3f))
				SetState(StateChase);
		}

		/// <summary>
		/// Paira carregando energia e MERGE em cima do jogador — 3 mergulhos por
		/// ataque (referência: Slam do Golem no Infernum, que repete e muda a
		/// arena a cada impacto). Gravidade ligada só na queda; entre mergulhos
		/// o voo volta e o chão telegrafa os espinhos que vão brotar.
		/// SubTimer PAR = preparação, ÍMPAR = queda.
		/// </summary>
		private void SlamState(Player player, bool grounded) {
			if (SubTimer % 2f == 0f) {
				// Preparacao: paira parado e acumula energia (telegrafo do golpe).
				NPC.velocity.X *= 0.85f;
				NPC.velocity.Y *= 0.92f;
				NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.15f;

				// Som de carga (estilo Calamity: o golpe é ouvido antes de acontecer).
				if (Timer == 1f && Main.netMode != NetmodeID.Server)
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.5f, Pitch = -0.6f }, NPC.Center);

				if (Main.rand.NextBool(5)) {
					Dust.NewDust(NPC.Bottom - new Vector2(80f, 20f), 160, 20, DustID.Stone, 0f, -2f);
				}
				// Pedra converge para a base — o corpo "absorve" o peso do mergulho.
				if (Timer > 15f && Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
					Vector2 rim = NPC.Bottom + Main.rand.NextVector2Circular(90f, 30f);
					Dust d = Dust.NewDustPerfect(rim, DustID.Stone, (NPC.Center - rim) * 0.05f, 100, default, 1.3f);
					d.noGravity = true;
				}

				if (Timer >= 45f) {
					// Salto de mergulho: sobe e deixa a gravidade fazer o esmagamento.
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					NPC.velocity.X = aim.X * 11f;
					NPC.velocity.Y = -16f;
					NPC.noGravity = false; // cai de verdade ate o impacto
					SubTimer++;
					NPC.netUpdate = true;
				}
			}
			else if (SubTimer % 2f == 1f) {
				// No ar: cai em direcao ao jogador (gravidade ligada no gatilho).
				NPC.velocity.Y += 0.6f;

				// Telegraph de aterrissagem: o chão abaixo do boss reacende — a
				// leitura de para onde a queda vai (justiça do padrão).
				if (Main.netMode != NetmodeID.Server && Timer % 12f == 0f) {
					float landY = GroundYUnder(NPC.Bottom);
					Fx.Ring(new Vector2(NPC.Center.X, landY), 40f, 8, DustID.Stone, 0.5f);
					// Linhas de erupção (Infernum/Golem): o chão que vai RASGAR
					// acende antes — os espinhos brotam exatamente aí.
					for (int s = -1; s <= 1; s += 2) {
						for (float d = 70f; d <= 190f; d += 30f) {
							Dust linha = Dust.NewDustPerfect(
								new Vector2(NPC.Center.X + s * d, landY - 4f),
								DustID.PurpleCrystalShard, Vector2.Zero, 130, default, 1.1f);
							linha.noGravity = true;
						}
					}
				}

				if (grounded) {
					// Impacto: poeira de pedra + brasas, anel de choque, cratera
					// leve (o Colosso racha o chão — mesmo vocabulário do meteoro).
					SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
					Fx.Burst(NPC.Bottom, 90f, 26, DustID.Stone, 4.5f);
					Fx.Burst(NPC.Bottom, 60f, 14, DustID.Torch, 3.5f);
					Fx.Ring(NPC.Bottom, 120f, 18, DustID.Stone, 2.5f);
					Fx.Shake(10f);
					Fx.CraterDamage(NPC.Bottom + new Vector2(0f, 4f), 2);

					if (Main.netMode != NetmodeID.MultiplayerClient) {
						Projectile.NewProjectile(NPC.GetSource_FromAI(),
							new Vector2(NPC.Center.X - 40f, NPC.Center.Y), new Vector2(-7.5f, 0f),
							ModContent.ProjectileType<OndaDeChoque>(), 50, 2f, Main.myPlayer);

						Projectile.NewProjectile(NPC.GetSource_FromAI(),
							new Vector2(NPC.Center.X + 40f, NPC.Center.Y), new Vector2(7.5f, 0f),
							ModContent.ProjectileType<OndaDeChoque>(), 50, 2f, Main.myPlayer);
					}

					// Espinhos do Vazio (Infernum/Golem): 3 estacas telegrafadas
					// erupcionam nos pontos que ACESARAM durante a queda.
					if (Main.netMode != NetmodeID.MultiplayerClient) {
						for (int i = 0; i < 3; i++) {
							float dx = (i - 1) * 120f + Main.rand.NextFloat(-24f, 24f);
							float groundY = GroundYUnder(new Vector2(NPC.Center.X + dx, NPC.Center.Y));
							Projectile.NewProjectile(NPC.GetSource_FromAI(),
								new Vector2(NPC.Center.X + dx, groundY - 24f), Vector2.Zero,
								ModContent.ProjectileType<EspinhoDoVazio>(), 45, 1.5f, Main.myPlayer);
						}
					}

					// Repete o mergulho (3x); entre eles o voo reassume.
					if (SubTimer < 5f) {
						SubTimer++;
						Timer = 0f;
						NPC.noGravity = true;
						NPC.netUpdate = true;
					}
					else {
						SetState(StateChase);
					}
				}
			}

			// Fail-safe: nunca travar neste estado.
			if (Timer > 420f)
				SetState(StateChase);
		}

		/// <summary>Convoca Soldados Esquecidos para a batalha.</summary>
		private void SummonState() {
			NPC.velocity.X *= 0.9f;
			NPC.velocity.Y *= 0.92f; // paira enquanto convoca
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.15f;

			if (Timer >= 30f) {
				// Telegraph: anéis de pedra+cristal + colunas de aviso nos pontos.
				for (int i = 0; i < 2; i++) {
					float x = NPC.Center.X + (i == 0 ? -120 : 120);
					Vector2 spot = new Vector2(x, NPC.Center.Y - 40f);
					Fx.Ring(spot, 40f, 10, DustID.BlueCrystalShard, 1.2f);
					Fx.Ring(spot, 24f, 8, DustID.Stone, 0.8f);
					Fx.Telegraph(spot + new Vector2(0f, 24f), 26f, 8, DustID.PurpleCrystalShard);
				}
				Fx.Shake(4f);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 2; i++) {
						int x = (int)NPC.Center.X + (i == 0 ? -120 : 120);
						NPC.NewNPC(NPC.GetSource_FromAI(), x, (int)NPC.Center.Y - 40,
							ModContent.NPCType<SoldadoEsquecido>());
					}
				}

				SoundEngine.PlaySound(SoundID.NPCHit57, NPC.Center); // rugido de pedra
				SetState(StateChase);
			}
		}

		/// <summary>
		/// TELEPORTE + INVESTIDA: telegrafa (40t), esmaece até sumir, reaparece
		/// num ponto marcado COM COLUNA DE AVISO e só então investe atravessando
		/// o terreno. Nenhum dano sem telegraph — o jogador vê o fade e o pilar
		/// do destino e tem ~1s para sair do eixo (regra 4/7 da spec).
		/// alpha = NPC.localAI[3] (0 invisível → 1 visível), lida no PreDraw.
		/// </summary>
		private void DashState(Player player) {
			// Sub 0 — TELEGRAPH: estaca-se, anel comprimindo (energia de Vazio).
			if (SubTimer == 0f) {
				NPC.velocity.X *= 0.8f;
				NPC.velocity.Y *= 0.92f;
				NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.15f;
				FadeAlpha = System.Math.Min(FadeAlpha + 1f, 1f);

				if (Main.rand.NextBool(3)) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurpleCrystalShard,
						Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-2f, -0.5f));
				}
				if (Timer % 10 == 0)
					Fx.Ring(NPC.Center, 90f - (Timer * 1.4f) % 60f, 10, DustID.PurpleCrystalShard, 0f);

				if (Timer >= 45f) {
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			// Sub 1 — FADE: o corpo se desintegra em sombra e desaparece.
			else if (SubTimer == 1f) {
				NPC.velocity *= 0.9f;
				FadeAlpha = System.Math.Max(FadeAlpha - 1f / 14f, 0f);

				if (FadeAlpha <= 0f && Timer >= 14f) {
					Fx.Burst(NPC.Center, 70f, 14, DustID.Shadowflame, 3.5f);
					SubTimer = 2f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			// Sub 2 — REAPARECIMENTO TELEGRADO: posiciona-se num ponto ao lado do
			// jogador e marca o destino com coluna de luz (nada surge sem aviso).
			else if (SubTimer == 2f) {
				NPC.velocity = Vector2.Zero;

				if (Timer == 1f) {
					// Aparece de LADO do jogador (nunca em cima), do lado oposto ao olhar.
					float dir = player.Center.X > NPC.Center.X ? 1f : -1f;
					NPC.Center = player.Center + new Vector2(-dir * 260f * SpeedMult, -40f);
					NPC.netUpdate = true;
				}

				// Marcador: coluna de luz no ponto em que o Vazio vai se reformar.
				if (Main.netMode != NetmodeID.Server) {
					if (Timer % 4f == 0f)
						Fx.Telegraph(NPC.Bottom, 60f, 8, DustID.Shadowflame);
					if (Timer % 10f == 0f)
						Fx.Ring(NPC.Center, 70f, 10, DustID.PurpleCrystalShard, 0f);
				}

				if (Timer >= 20f) {
					Fx.Ring(NPC.Center, 90f, 14, DustID.PurpleCrystalShard, 2f);
					Fx.Burst(NPC.Center, 60f, 12, DustID.Shadowflame, 4f);
					Fx.Shake(4f);
					SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
					SubTimer = 3f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			// Sub 3 — INVESTIDA: atravessa o terreno com rastro de sombra.
			else if (SubTimer == 3f) {
				FadeAlpha = System.Math.Min(FadeAlpha + 1f / 8f, 1f);
				if (Timer == 1f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					NPC.velocity = aim * 18f * SpeedMult;
					NPC.noTileCollide = true;
					NPC.netUpdate = true;
				}
				if (Main.rand.NextBool(2)) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, 0f, 0f, 100, default, 1.2f);
				}
				// Rastro iluminado: a investida "acende" o túnel por onde passa.
				if (Main.netMode != NetmodeID.Server)
					Lighting.AddLight(NPC.Center, 0.5f, 0.2f, 0.8f);
				if (Timer >= 50f) {
					NPC.noTileCollide = false;
					NPC.velocity *= 0.3f;
					SetState(StateChase);
				}
			}

			// Fail-safe: nunca travar aqui invisível.
			if (Timer > 220f) {
				FadeAlpha = 1f;
				NPC.noTileCollide = false;
				SetState(StateChase);
			}
		}

		// ================================================================
		// TRANSFORMAÇÃO — o selo do núcleo se quebra.
		// Cerimônia ~6,5s NO CHÃO, ENTRE os dois pilares: o corpo desce e fica
		// de pé, os pilares fincam nas laterais e canalizam arcos de energia
		// através dele; escala progressivamente: pulso do núcleo → runas →
		// vazamento → chão reage (ondas) → explosão → troca visual → Fase 2.
		// ================================================================
		private void TransformState() {
			// Intensidade 0→1 ao longo da cerimônia.
			float intensity = System.Math.Min(Timer / TransformDuration, 1f);

			// Movimento se apaga: o corpo DESCE até o solo e fica de pé entre os
			// pilares (que fincam ao lado — ver GuardiaoEsquecidoPilar).
			NPC.dontTakeDamage = true;
			NPC.velocity.X *= 0.82f;
			if (intensity < 0.8f) {
				float groundY = GroundYUnder(NPC.Bottom) - NPC.height * 0.5f;
				NPC.velocity.Y = System.Math.Clamp((groundY - NPC.Center.Y) * 0.08f, -8f, 8f);
			}
			else {
				// Cravado no chão absorvendo a carga — o corpo quase não se move.
				NPC.velocity *= 0.8f;
			}

			// 1) PULSO DO NÚCLEO: intervalo encurta (60 → 8 ticks), raio cresce.
			float pulseInterval = 60f - 52f * intensity;
			if (Timer % pulseInterval < 1f) {
				Vector2 core = NPC.Center + new Vector2(0f, -6f);
				float radius = 26f + 50f * intensity;
				Fx.Ring(core, radius, 10 + (int)(8 * intensity),
					Timer > TransformVisualSwap ? DustID.Shadowflame : DustID.PurpleCrystalShard, 1.2f * intensity);
			}

			// 2) RUNAS: acendem nas âncoras da armadura (ombros/cinto/pedestal).
			if (Timer % 24f == 0f && intensity > 0.15f) {
				Vector2[] anchors = {
					new Vector2(-34f, -28f), new Vector2(34f, -28f),
					new Vector2(0f, 20f), new Vector2(-20f, 42f), new Vector2(20f, 42f)
				};
				foreach (Vector2 a in anchors) {
					Dust d = Dust.NewDustPerfect(NPC.Center + a, DustID.BlueCrystalShard,
						new Vector2(0f, -1f), 100, default, 1.1f);
					d.noGravity = true;
				}
			}

			// 3) VAZAMENTO: energia do Vazio escapa do corpo ao aumentar a carga.
			if (Timer % 12f == 0f && intensity > 0.3f && Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < 2; i++) {
					Vector2 leak = NPC.position + new Vector2(Main.rand.NextFloat(10f, NPC.width - 10f), Main.rand.NextFloat(14f, NPC.height - 14f));
					Dust d = Dust.NewDustPerfect(leak, DustID.Shadowflame,
						new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-2.6f, -1.4f)), 130, default, Main.rand.NextFloat(1.0f, 1.6f));
					d.noGravity = true;
				}
			}

			// 4) O CHÃO REAGE: ondas de pedra se afastando + colunas de escuridão.
			if (Timer % 34f == 0f && intensity > 0.35f) {
				Fx.Ring(NPC.Bottom, 60f + 160f * intensity, 14, DustID.Stone, 1.8f);
				if (intensity > 0.6f)
					Fx.Telegraph(NPC.Bottom, 70f * intensity, 8, DustID.Shadowflame);
			}

			// 4.5) RITUAL DOS PILARES: as duas colunas fincadas no chão — uma à
			//      esquerda, outra à direita do corpo — canalizam ARCOS de
			//      energia do Vazio que atravessam o Guardião (o curto-circuito
			//      que quebra o selo). Client-side: dust é cosmético.
			if (Main.netMode != NetmodeID.Server && Timer % 3f == 0f && intensity > 0.3f) {
				Vector2 core = NPC.Center + new Vector2(0f, -10f);
				foreach (NPC pilar in FindLinkedParts(ModContent.NPCType<GuardiaoEsquecidoPilar>())) {
					Vector2 top = pilar.Center + new Vector2(0f, -pilar.height * pilar.scale * 0.35f);
					Vector2 delta = core - top;
					float len = delta.Length();
					if (len < 24f) continue;
					Vector2 perp = new Vector2(-delta.Y, delta.X) / len;

					int steps = 12 + (int)(10 * intensity);
					for (int i = 1; i < steps; i++) {
						float t = i / (float)steps;
						// Abertura no meio do arco + tremor: raio vivo, não reto.
						float bow = (float)System.Math.Sin(t * System.Math.PI) * (6f + 12f * intensity);
						Vector2 pos = top + delta * t
							+ perp * bow * (Main.rand.NextBool() ? 1f : -1f)
							+ Main.rand.NextVector2Circular(3f, 3f);
						Dust d = Dust.NewDustPerfect(pos,
							i % 3 == 0 ? DustID.PurpleCrystalShard : DustID.Shadowflame,
							delta * 0.01f, 90, default, Main.rand.NextFloat(1.0f, 1.5f + intensity));
						d.noGravity = true;
					}
					// O topo do pilar incandesce enquanto canaliza.
					Lighting.AddLight(top, 0.7f * intensity, 0.25f * intensity, 1.1f * intensity);
				}

				// Coluna vertical: a carga acumulada sobe pelo corpo ao núcleo.
				Fx.Telegraph(NPC.Bottom + new Vector2(0f, 6f), 90f * intensity, 10, DustID.PurpleCrystalShard);
			}

			// 5) PRECURSORAS: duas ondas de choque lentas antes da ruptura.
			if (Timer == 160f || Timer == 280f) {
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Projectile.NewProjectile(NPC.GetSource_FromAI(),
						new Vector2(NPC.Center.X - 60f, NPC.Center.Y), new Vector2(-4f, 0f),
						ModContent.ProjectileType<OndaDeChoque>(), 30, 2f, Main.myPlayer);
					Projectile.NewProjectile(NPC.GetSource_FromAI(),
						new Vector2(NPC.Center.X + 60f, NPC.Center.Y), new Vector2(4f, 0f),
						ModContent.ProjectileType<OndaDeChoque>(), 30, 2f, Main.myPlayer);
				}
				Fx.Shake(4f + 3f * intensity);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
			}

			// 6) EXPLOSÃO: a armadura se despede — aí sim, Fase 2.
			if (Timer >= TransformDuration) {
				Fx.Burst(NPC.Center, 150f, 40, DustID.PurpleCrystalShard, 6f);
				Fx.Ring(NPC.Center, 140f, 26, DustID.PurpleCrystalShard, 3f);
				Fx.Ring(NPC.Center, 70f, 16, DustID.Shadowflame, -2f);
				Fx.Telegraph(NPC.Bottom + new Vector2(0f, 10f), 90f, 24, DustID.Stone); // fragmentos da armadura subindo
				Fx.Shake(12f);
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					// A ruptura empurra o jogador: leitura de escala do evento.
					Vector2 knock = Main.player[NPC.target].Center - NPC.Center;
					float distanceX = knock.X != 0f ? knock.X / System.Math.Abs(knock.X) : 0f;
					Main.player[NPC.target].velocity += new Vector2(distanceX * 4f, -5f);
				}

				// Reinicia a rotação de ataques na Fase 2 (histórico limpo —
				// o sorteio anti-repetição começa sem memória).
				AttackCounter = 0f;
				NPC.localAI[1] = 1f; // trava: a cerimônia não repete
				NPC.dontTakeDamage = false;
				SetState(StateChase);
				return;
			}

			// Fail-safe: se algo travar a contagem, solta a fase de qualquer jeito.
			if (Timer > TransformDuration + 200f) {
				NPC.localAI[1] = 1f;
				NPC.dontTakeDamage = false;
				SetState(StateChase);
			}
		}

		// Chão sólido abaixo de um ponto (varre para baixo). Usado pela descida
		// da cerimônia e compartilhado com os pilares fincados.
		public static float GroundYUnder(Vector2 pos) {
			int x = (int)(pos.X / 16f);
			int y = (int)(pos.Y / 16f);
			for (int k = 0; k < 80; k++) {
				if (y + k >= Main.maxTilesY - 5) break;
				Tile tile = Main.tile[x, y + k];
				if (tile != null && tile.HasTile && Main.tileSolid[tile.TileType])
					return (y + k) * 16f;
			}
			return pos.Y + 640f;
		}

		// Partes ligadas deste corpo (ai[1] = whoAmI do pai), filtradas por tipo.
		private System.Collections.Generic.List<NPC> FindLinkedParts(int partType) {
			var parts = new System.Collections.Generic.List<NPC>();
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC n = Main.npc[i];
				if (n.active && n.type == partType && n.ai[1] == NPC.whoAmI)
					parts.Add(n);
			}
			return parts;
		}

		/// <summary>
		/// CHUVA DE METEOROS: 4 rajadas de meteoros do Vazio caindo em pontos
		/// teleguiados — anel no chão 1s antes, depois a rocha cai ali mesmo.
		/// </summary>
		private void RainState(Player player, bool phase3) {
			NPC.velocity.X *= 0.9f;
			NPC.velocity.Y *= 0.92f; // paira chamando os meteoros
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.15f;

			if (Timer % 26f == 0f && Timer > 0f) {
				SubTimer++;
				int waves = phase3 ? 5 : 3;

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 3; i++) {
						// Pontos: no jogador e em leque ao redor (leitura de padrão).
						float x = (i == 0 ? 0f : Main.rand.NextFloat(-240f, 240f));
						Vector2 landAt = player.Center + new Vector2(x, 0f);
						Vector2 spawnAt = landAt + new Vector2(0f, -420f);

						Fx.Ring(landAt, 30f, 10, DustID.PurpleCrystalShard, 1f);
						Fx.Ring(landAt, 18f, 6, DustID.Shadowflame, -0.8f);

						// Pilar de luz marcando o ponto de queda — o "efeito na arena"
						// da Fase 2 (telegraph alto e legível do que vem).
						Vector2 basePilar = new Vector2(landAt.X, GroundYUnder(landAt));
						Projectile.NewProjectile(NPC.GetSource_FromAI(), basePilar - new Vector2(0f, 36f), Vector2.Zero,
							ModContent.ProjectileType<PilarDeVazio>(), 0, 0f, Main.myPlayer);

						Projectile.NewProjectile(NPC.GetSource_FromAI(), spawnAt, new Vector2(0f, 4.5f),
							ModContent.ProjectileType<MeteoroDoVazio>(), 58, 1f, Main.myPlayer);
					}
					SoundEngine.PlaySound(SoundID.Item111, NPC.Center);
				}
				else {
					// Telegraph no client também (spawn visual do anel).
					Vector2 landAt = player.Center;
					Fx.Ring(landAt, 30f, 10, DustID.PurpleCrystalShard, 1f);
				}

				if (SubTimer >= waves)
					SetState(StateChase);
			}
		}

		/// <summary>
		/// NOVA SOMBRIA: comprime energia ao redor de si (anéis fechando) e explode
		/// em esfera radial de escuridão — leitura de "fuja do anel antes de estourar".
		/// </summary>
		private void NovaState(Player player) {
			NPC.velocity.X *= 0.8f;
			NPC.velocity.Y *= 0.90f; // paira comprimindo a nova
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.15f;

			if (SubTimer == 0f) {
				Fx.Ring(NPC.Center, 120f - (Timer * 1.1f) % 100f, 12, DustID.Shadowflame, 0f);
				Fx.Ring(NPC.Center, 60f, 8, DustID.PurpleCrystalShard, 0f);
				// A compressão Treme cada vez mais — o próprio mundo avisa o estouro.
				Fx.Shake(0.5f + 3.5f * (Timer / 70f));

				// Energia sendo PUXADA para dentro (velocidade negativa em direção ao núcleo).
				if (Main.rand.NextBool(6)) {
					Vector2 rim = NPC.Center + Main.rand.NextVector2Circular(110f, 110f);
					Vector2 suck = Vector2.Normalize(NPC.Center - rim) * 3.5f;
					Dust d = Dust.NewDustPerfect(rim, DustID.PurpleCrystalShard, suck, 120, default, 1.4f);
					d.noGravity = true;
				}

				if (Timer >= 70f) {
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			else {
				// Explosão: anel duplo de esferas + burst + tremor pesado.
				Fx.Burst(NPC.Center, 110f, 32, DustID.Shadowflame, 5f);
				Fx.Ring(NPC.Center, 90f, 22, DustID.PurpleCrystalShard, 2f);
				Fx.Ring(NPC.Center, 140f, 16, DustID.Shadowflame, 3f);
				Fx.Shake(11f);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					// Nova sombria VISUAL: a explosão radial estoura como sprite.
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
						ModContent.ProjectileType<ImpactoDoVazio>(), 0, 0f, Main.myPlayer);

					int count = 14;
					for (int i = 0; i < count; i++) {
						Vector2 vel = (i / (float)count * MathHelper.TwoPi).ToRotationVector2() * 6.5f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
							ModContent.ProjectileType<BolaDeVazio>(), 52, 1f, Main.myPlayer);
					}
				}

				SetState(StateChase);
			}
		}

		/// <summary>
		/// RASGO DIMENSIONAL: telegrafa a linha (poeira no eixo) 0,75s antes e
		/// dispara 3 lâminas em sequência no mesmo eixo — mover PERPENDICULAR,
		/// nunca pular no lugar.
		/// </summary>
		private void LaserState(Player player) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f; // paira no telegrafo do rasgo
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.15f;

			if (SubTimer == 0f) {
				// Telegraph: linha de energia do chefe até o alvo — densa e
				// PULSANTE (estilo Calamity: a zona de perigo vibra até o tiro).
				if (Timer % 4f == 0f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					for (float d = 40f; d < 620f; d += 32f) {
						Vector2 p = NPC.Center + aim * d;
						float wave = 1f + 0.35f * (float)System.Math.Sin(Main.GameUpdateCount * 0.4f + d * 0.06f);
						Dust dust = Dust.NewDustPerfect(p, DustID.BlueCrystalShard, Vector2.Zero, 150, default, wave);
						dust.noGravity = true;
					}
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.5f, Pitch = -0.3f }, NPC.Center);
				}

				if (Timer >= 45f) {
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			else {
				// Dispara em sequência: 3 lâminas, 8 ticks entre cada uma.
				if (Timer % 8f == 0f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					Fx.Ring(NPC.Center, 46f, 10, DustID.BlueCrystalShard, 1.4f);
					Fx.Burst(NPC.Center, 30f, 6, DustID.PurpleCrystalShard, 3f);
					Fx.Shake(3f);

					if (Main.netMode != NetmodeID.MultiplayerClient) {
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + aim * 30f, aim * 18f,
							ModContent.ProjectileType<RasgoDimensional>(), 60, 1f, Main.myPlayer);
					}
					SoundEngine.PlaySound(SoundID.Item12, NPC.Center);
				}

				if (Timer >= 24f)
					SetState(StateChase);
			}
		}

		// ================================================================
		// FASE 1 — ATAQUE DAS MÃOS
		// O corpo recua e paira; as mãos executam a coreografia (cacar →
		// apontar → dash teleguiado). Toda a leitura está na mão — ver
		// GuardiaoEsquecidoMao.HandStrikeMode, que lê NPC.ai deste corpo.
		// ================================================================
		private void HandsState(Player player) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.12f;

			if (Timer >= 210f)
				SetState(StateChase);
		}

		/// <summary>
		/// FASE 1 — FEIXE DO CRISTAL: o cristal do peito CARREGA (energia
		/// convergindo + pulso) e, com o eixo já telegrafado por uma linha de
		/// luz, dispara 3 lancetas em sequência. O jogador percebe a direção
		/// ANTES do dano (meio segundo de carga expõe o eixo).
		/// </summary>
		private void BeamState(Player player) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.12f;

			if (SubTimer == 0f) {
				// Carga: partículas PUXADAS para o cristal (efeito de carregamento).
				if (Timer % 6f == 0f && Main.netMode != NetmodeID.Server) {
					Vector2 core = NPC.Center + new Vector2(0f, -8f * NPC.scale);
					Vector2 rim = core + Main.rand.NextVector2Circular(120f, 120f);
					Dust d = Dust.NewDustPerfect(rim, DustID.BlueCrystalShard,
						(core - rim) * 0.05f, 90, default, 1.3f);
					d.noGravity = true;
				}
				if (Timer % 15f == 0f)
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.4f, Pitch = -0.5f }, NPC.Center);

				// Meio da carga: o EIXO aparece — a direção fica legível antes do
				// dano. Linha densa e pulsante (mesma linguagem do Rasgo).
				if (Timer >= 20f && Timer % 4f == 0f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					for (float dst = 60f; dst < 680f; dst += 36f) {
						float wave = 1f + 0.35f * (float)System.Math.Sin(Main.GameUpdateCount * 0.4f + dst * 0.06f);
						Dust dust = Dust.NewDustPerfect(NPC.Center + aim * dst, DustID.BlueCrystalShard,
							Vector2.Zero, 140, default, wave);
						dust.noGravity = true;
					}
				}

				if (Timer >= 55f) {
					SubTimer = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			else {
				// Disparo: 3 lancetas pelo eixo, 8 ticks entre cada.
				if (Timer % 8f == 0f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					Vector2 muzzle = NPC.Center + new Vector2(0f, -8f * NPC.scale);
					Fx.Ring(muzzle, 46f, 10, DustID.BlueCrystalShard, 1.4f);
					Fx.Burst(muzzle, 30f, 6, DustID.PurpleCrystalShard, 3f);
					Fx.Shake(3f);
					if (Main.netMode != NetmodeID.MultiplayerClient) {
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + aim * 40f, aim * 20f * SpeedMult,
							ModContent.ProjectileType<RasgoDimensional>(), 48, 1f, Main.myPlayer);
					}
					SoundEngine.PlaySound(SoundID.Item12, NPC.Center);
				}
				if (Timer >= 24f)
					SetState(StateChase);
			}

			if (Timer > 200f)
				SetState(StateChase);
		}

		// ================================================================
		// SEAL_PHASE (75% de vida) — BARREIRA DOS SELOS
		// O chefe crava selos no chão e fica INVULNERÁVEL enquanto qualquer
		// selo existir. O jogador lê a mecânica pelos ARCOS de energia que os
		// selos canalizam até o cristal (SeloVazio desenha os arcos dele).
		// UMA vez por luta (trava localAI[2]).
		// ================================================================
		private void SealsState(Player player) {
			NPC.velocity.X *= 0.85f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.1f;

			// Invulnerável ENQUANTO houver selo de escudo — e só por isso.
			NPC.dontTakeDamage = CountShieldSeals() > 0;

			if (SubTimer == 0f) {
				// Anúncio + cravamento: duplo anel, tremor, colunas de aviso.
				Fx.Ring(NPC.Center, 140f, 20, DustID.Shadowflame, 2.2f);
				Fx.Ring(NPC.Center, 80f, 14, DustID.PurpleCrystalShard, -1.6f);
				Fx.Telegraph(NPC.Bottom + new Vector2(0f, 10f), 90f, 14, DustID.PurpleCrystalShard);
				Fx.Shake(5f);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					// Selos espaçados AO REDOR do jogador — nunca sobre ele (regra 8).
					for (int i = 0; i < SealCount; i++) {
						float offset = (i - (SealCount - 1) / 2f) * 150f;
						if (System.Math.Abs(offset) < 90f)
							offset += offset >= 0f ? 110f : -110f;
						int who = NPC.NewNPC(NPC.GetSource_FromAI(),
							(int)(player.Center.X + offset), (int)player.Center.Y - 700,
							ModContent.NPCType<SeloVazio>(), 0, SeloVazio.SealModeShield, NPC.whoAmI);
						NPC selo = Main.npc[who];
						selo.life = selo.lifeMax = ShieldSealLife;
						selo.netUpdate = true;
					}
					var color = Palette.VoidCore;
					ChatHelper.BroadcastChatMessage(
						Terraria.Localization.NetworkText.FromKey("Mods.EcosDoAbismo.Misc.GuardiaoSealsStart"), color);
				}

				SubTimer = 1f;
				Timer = 0f;
				return;
			}

			// Aura de escudo pulsando no cristal — leitura de "está protegido".
			if (Main.netMode != NetmodeID.Server && Timer % 30f == 0f)
				Fx.Ring(NPC.Center + new Vector2(0f, -8f * NPC.scale), 60f, 12, DustID.Shadowflame, 0.4f);

			if (CountShieldSeals() == 0) {
				// Último selo destruído → quebra do escudo.
				Fx.Burst(NPC.Center, 130f, 34, DustID.Shadowflame, 5.5f);
				Fx.Ring(NPC.Center, 110f, 24, DustID.PurpleCrystalShard, 2.5f);
				Fx.Shake(8f);
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					ChatHelper.BroadcastChatMessage(
						Terraria.Localization.NetworkText.FromKey("Mods.EcosDoAbismo.Misc.GuardiaoShieldBreak"), Palette.VoidCore);
				}
				NPC.localAI[2] = 1f;      // trava da mecânica (uma vez por luta)
				NPC.dontTakeDamage = false;
				SetState(StateChase);
				return;
			}

			// Fail-safe: mecânica não resolvida em ~1min → libera de qualquer forma.
			if (Timer > 3600f) {
				NPC.localAI[2] = 1f;
				NPC.dontTakeDamage = false;
				SetState(StateChase);
			}
		}

		/// <summary>
		/// FASE 2 — PRISÃO DAS MÃOS: as mãos vão aos extremos, telegrafam em
		/// colunas de luz e convergem ao centro devagar o bastante para o
		/// jogador escapar entre/por fora delas. Coreografia na mão (lê este
		/// estado), o corpo só recua e conta as fases.
		/// </summary>
		private void PrisonState(Player player) {
			NPC.velocity.X *= 0.82f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.12f;

			// 0: reposicionar (70t) → 1: telegraph (40t) → 2: fecho (60t) → fim.
			if (SubTimer == 0f && Timer >= 70f) {
				SubTimer = 1f;
				Timer = 0f;
				NPC.netUpdate = true;
				Fx.Shake(3f);
			}
			else if (SubTimer == 1f && Timer >= 40f) {
				SubTimer = 2f;
				Timer = 0f;
				NPC.netUpdate = true;
				SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
			}
			else if (SubTimer == 2f && Timer >= 60f) {
				SetState(StateChase);
			}

			if (Timer > 220f)
				SetState(StateChase);
		}

		/// <summary>
		/// FASE 2 — CHUVA DE SELOS: 10 selos caem espalhados (nenhum sobre o
		/// jogador, sempre há vão). O chefe fica protegido enquanto eles caem;
		/// depois fica vulnerável e os selos seguem como obstáculo destrutível.
		/// </summary>
		private void SealRainState(Player player) {
			NPC.velocity.X *= 0.88f;
			NPC.velocity.Y *= 0.92f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 0.12f;

			// Proteção só durante a queda (300t) — depois lute contra ele.
			NPC.dontTakeDamage = Timer < 300f;

			if (Timer == 1f && Main.netMode != NetmodeID.MultiplayerClient) {
				const int count = 10;
				for (int i = 0; i < count; i++) {
					float offset = Main.rand.NextFloat(-440f, 440f);
					if (System.Math.Abs(offset) < 110f)
						offset += offset < 0f ? -130f : 130f;
					int who = NPC.NewNPC(NPC.GetSource_FromAI(),
						(int)(player.Center.X + offset), (int)player.Center.Y - 700,
						ModContent.NPCType<SeloVazio>(), 0, SeloVazio.SealModeRain, NPC.whoAmI);
					NPC selo = Main.npc[who];
					selo.life = selo.lifeMax = RainSealLife;
					selo.velocity.Y = 9f;
					selo.netUpdate = true;
				}
				SoundEngine.PlaySound(SoundID.Item111, NPC.Center);
			}

			if (Timer >= 320f)
				SetState(StateChase);
		}

		/// <summary>Selos de ESCUDO vivos sustentando a invulnerabilidade.</summary>
		private int CountShieldSeals() {
			int tipo = ModContent.NPCType<SeloVazio>();
			int count = 0;
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC n = Main.npc[i];
				if (n.active && n.type == tipo && n.ai[0] == SeloVazio.SealModeShield && n.ai[1] == NPC.whoAmI)
					count++;
			}
			return count;
		}

		private void SetState(float newState) {
			State = newState;
			Timer = 0f;
			SubTimer = 0f;
			NPC.noGravity = true; // voo e o default; o Esmagamento liga gravidade so no mergulho
			NPC.netUpdate = true;
		}

		private static int CountSoldiers() {
			int count = 0;
			for (int i = 0; i < Main.maxNPCs; i++) {
				if (Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<SoldadoEsquecido>())
					count++;
			}
			return count;
		}

		/// <summary>
		/// Garante as 4 partes ligadas (mão esquerda/direita, pilar esquerdo/direito).
		/// As partes carregam o whoAmI do corpo em ai[1] e o lado em ai[0].
		/// </summary>
		private void EnsureParts() {
			bool maoE = false, maoD = false, pilarE = false, pilarD = false;
			int tipoMao = ModContent.NPCType<GuardiaoEsquecidoMao>();
			int tipoPilar = ModContent.NPCType<GuardiaoEsquecidoPilar>();

			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC n = Main.npc[i];
				if (!n.active || (int)n.ai[1] != NPC.whoAmI)
					continue;

				bool ladoEsq = n.ai[0] < 0f;
				if (n.type == tipoMao) {
					if (ladoEsq) maoE = true; else maoD = true;
				}
				else if (n.type == tipoPilar) {
					if (ladoEsq) pilarE = true; else pilarD = true;
				}
			}

			if (!maoE) SpawnPart(tipoMao, -1f);
			if (!maoD) SpawnPart(tipoMao, 1f);
			if (!pilarE) SpawnPart(tipoPilar, -1f);
			if (!pilarD) SpawnPart(tipoPilar, 1f);
		}

		private void SpawnPart(int type, float side) {
			int who = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y,
				type, 0, side, NPC.whoAmI);
			Main.npc[who].netUpdate = true;
		}

		// ================================================================
		// DESENHO: troca de textura por fase (mesma silhueta, energia diferente).
		// Durante a transformação, o visual vira a partir de TransformVisualSwap.
		// ================================================================
		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			// FADE do teleport: alpha (localAI[3]) multiplica o desenho inteiro.
			float alpha = System.Math.Clamp(FadeAlpha, 0f, 1f);
			if (alpha <= 0.05f)
				return false; // invisível (fase do teleport) mas ativo

			// Na cerimônia, o visual vira no tick TransformVisualSwap; fora dela,
			// é fase 2 enquanto a vida seguir abaixo do gatilho.
			bool transforming = State == StateTransform;
			bool useFase2 = transforming
				? Timer > TransformVisualSwap
				: NPC.life < NPC.lifeMax * Phase2LifeRatio;

			Texture2D texCorpo = (useFase2 ? _texCorpoF2 : _texCorpoF1).Value;
			Texture2D texCabeca = (useFase2 ? _texCabecaF2 : _texCabecaF1).Value;
			int framesCorpo = useFase2 ? 6 : 4;   // Corpo_F2: 96x96 x6 · Corpo: 64x80 x4
			int framesCabeca = useFase2 ? 6 : 4;  // Cabeca_F2: 80x80 x6 · Cabeca: 80x80 x4

			// Animação: pulso da gema. A cerimônia acelera tudo (o núcleo carrega).
			int speedCorpo = transforming ? 4 : 9;
			int speedCabeca = transforming ? 3 : 11;
			Rectangle srcCorpo = SliceFrame(texCorpo, framesCorpo, (int)(Main.GameUpdateCount / speedCorpo) % framesCorpo);
			Rectangle srcCabeca = SliceFrame(texCabeca, framesCabeca, (int)(Main.GameUpdateCount / speedCabeca) % framesCabeca);

			SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Vector2 basePos = NPC.Center + new Vector2(0f, NPC.gfxOffY) - screenPos;

			// Composição: cabeça flutuando acima do torso, com balanço próprio.
			// O hitbox (170x180) é SÓ o torso — a cabeça fica fora dele (decorativa).
			float bob = (float)System.Math.Sin(Main.GameUpdateCount * 0.055f) * 4f;
			if (transforming)
				bob += (float)System.Math.Sin(Main.GameUpdateCount * 0.35f) * 2.5f; // tremor na carga
			// Torso CENTRADO no NPC.Center (= no hitbox); a cabeça mantém a mesma
			// distância visual do torso de antes (62f·scale acima do centro dele).
			// (offsets escalados pelo NPC.scale para acompanhar o tamanho novo)
			Vector2 corpoPos = basePos;
			Vector2 cabecaPos = basePos + new Vector2(0f, (-62f + bob) * NPC.scale);

			// Torso primeiro (atrás), cabeça por cima.
			spriteBatch.Draw(texCorpo, corpoPos, srcCorpo, drawColor * alpha, NPC.rotation,
				new Vector2(srcCorpo.Width, srcCorpo.Height) * 0.5f, NPC.scale, effects, 0f);
			spriteBatch.Draw(texCabeca, cabecaPos, srcCabeca, drawColor * alpha, NPC.rotation,
				new Vector2(srcCabeca.Width, srcCabeca.Height) * 0.5f, NPC.scale, effects, 0f);
			return false; // desenha por conta própria
		}

		/// <summary>Recorta o frame f de um spritesheet vertical de n frames.</summary>
		private static Rectangle SliceFrame(Texture2D tex, int frames, int f) {
			int h = tex.Height / frames;
			return new Rectangle(0, f * h, tex.Width, h);
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			// Fragmentos do Vazio: material base do mod (15 a 25 por kill).
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 1, 15, 25));

			// Treasure bag: só cai em Modo Especialista (ItemDropRule.BossBag).
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDoGuardiao>()));

			// Selo extra para reinvocar o chefe (25%).
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SeloDoGuardiao>(), 4));
		}

		public override void OnKill() {
			DownedBossSystem.downedGuardiao = true;

			string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.GuardiaoDowned");
			var color = Palette.BossDowned;

			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
			else
				Main.NewText(text, color);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			// Golpe: pedra + energia do Vazio vazando. Morte: armadura despede-se.
			int stoneCount = NPC.life > 0 ? 4 : 26;
			int voidCount = NPC.life > 0 ? 3 : 18;

			for (int i = 0; i < stoneCount; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone,
					hit.HitDirection * 2f, Main.rand.NextFloat(-2f, 2f), 0, default, 1.4f);
			}
			for (int i = 0; i < voidCount; i++) {
				Dust d = Dust.NewDustPerfect(
					NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)),
					DustID.PurpleCrystalShard, new Vector2(hit.HitDirection, Main.rand.NextFloat(-1.5f, 0.5f)), 120, default, 1.2f);
				d.noGravity = true;
			}
		}
	}
}