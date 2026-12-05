using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Mão flutuante do Guardião Esquecido — parte ligada (estilo Skeletron).
	///
	/// NÃO é um alvo (não toma dano), mas DEIXOU de ser puramente decorativa:
	/// durante os estados de ataque do corpo (Ataque das Mãos / Prisão), ela
	/// executa a coreografia e CAUSA DANO DE CONTATO nos golpes teleguiados —
	/// sempre precedidos de telegraph (regra 6 da spec): cacada →
	/// apontador com aviso → dash; prisão → colunas de luz → fecho lento.
	/// Fora dos estados de ataque, dano de contato = 0 (balanceamento intacto).
	///
	/// ai[0] = lado (-1 esquerda, +1 direita) · ai[1] = whoAmI do corpo-pai.
	/// Se o pai desaparece/morre, a mão se desfaz em poeira.
	/// </summary>
	public class GuardiaoEsquecidoMao : ModNPC
	{
		private ref float Side => ref NPC.ai[0];
		private ref float ParentIndex => ref NPC.ai[1];

		// Fases locais do ataque das mãos (NPC.localAI[0] = timer da coreografia;
		// o clock é da própria mão para as duas ficarem defasadas por lado).
		private const int HandHuntTicks = 55;   // cacando o jogador
		private const int HandAimTicks = 30;    // apontador (telegraph do dash)
		private const int HandDashTicks = 33;   // dash com dano
		private const float HandDashSpeed = 15f;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6; // GuardiaoEsquecidoMao.png: 48x48 x6 = 48x288

			// Parte do boss: não aparece no bestiário como criatura própria.
			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPCID.Sets.ImmuneToAllBuffs[Type] = true;
		}

		public override void SetDefaults() {
			NPC.width = 52;
			NPC.height = 52;
			NPC.scale = 1.3f; // acompanha o corpo-pai
			NPC.aiStyle = -1;

			NPC.damage = 0;          // contato só fere DENTRO dos golpes teleguiados
			NPC.defense = 0;
			NPC.lifeMax = 1000;
			NPC.knockBackResist = 0f;

			NPC.dontTakeDamage = true;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.npcSlots = 0f;
			NPC.value = 0;

			NPC.HitSound = SoundID.NPCHit41; // pedra oca
		}

		public override void AI() {
			// Pai válido? Senão a mão se desfaz (morte real ou despawn do boss).
			int p = (int)ParentIndex;
			if (p < 0 || p >= Main.maxNPCs || !Main.npc[p].active
				|| Main.npc[p].type != ModContent.NPCType<GuardiaoEsquecido>()) {
				Vanish();
				return;
			}
			NPC parent = Main.npc[p];
			float side = Side < 0f ? -1f : 1f;
			Player player = Main.player[parent.target];

			// ---- Modo padrão: âncora no ombro do corpo ----------------------
			if (parent.ai[0] != GuardiaoEsquecido.StateHands && parent.ai[0] != GuardiaoEsquecido.StatePrison) {
				ReflexionaAnchor(parent, side, fase2: parent.life < parent.lifeMax * 0.4f);
				NPC.damage = 0;
				return;
			}

			// ---- Modos de ataque -------------------------------------------
			if (parent.ai[0] == GuardiaoEsquecido.StateHands) {
				HandStrikeMode(parent, player, side);
				return;
			}
			PrisonMode(parent, player, side);
		}

		/// <summary>Segue a âncora do ombro com inércia (comportamento original).</summary>
		private void ReflexionaAnchor(NPC parent, float side, bool fase2) {
			float t = Main.GameUpdateCount * 0.055f + side * 1.7f;
			// -42f: o torso agora fica CENTRADO no hitbox do pai (antes ficava
			// +28f·scale abaixo do Center) — os ombros acompanham o desenho novo.
			Vector2 anchor = parent.Center + new Vector2(
				side * (82f + 6f * (float)System.Math.Sin(t * 0.7f)),
				-42f + (float)System.Math.Sin(t) * 9f) * parent.scale;

			NPC.Center += (anchor - NPC.Center) * 0.22f;
			NPC.velocity = Vector2.Zero;
			NPC.rotation = (float)System.Math.Sin(t * 0.5f) * 0.12f * side;
			NPC.spriteDirection = parent.spriteDirection;

			// Fase 2 do pai: as mãos escorrêm energia do Vazio.
			if (fase2 && Main.netMode != NetmodeID.Server && Main.rand.NextBool(12)) {
				Dust d = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(16f, 16f),
					DustID.Shadowflame, new Vector2(0f, -0.8f), 130, default, 1.1f);
				d.noGravity = true;
			}
			float glow = fase2 ? 0.5f : 0.22f;
			Lighting.AddLight(NPC.Center, 0.35f * glow, 0.10f * glow, 0.6f * glow);
		}

		/// <summary>
		/// ATAQUE DAS MÃOS: cacada (persegue ponto flutuante perto do jogador) →
		/// apontador (trava, treme, desenha o eixo do golpe) → DASH com dano.
		/// As mãos atuam defasadas por lado (a esquerda entra primeiro).
		/// </summary>
		private void HandStrikeMode(NPC parent, Player player, float side) {
			// Reset do clock local ao entrar no modo (detecta mudança de estado).
			if (NPC.localAI[2] != GuardiaoEsquecido.StateHands) {
				NPC.localAI[2] = GuardiaoEsquecido.StateHands;
				NPC.localAI[0] = 0f;
			}
			NPC.localAI[0]++;
			float t = NPC.localAI[0];
			float delay = side > 0f ? 18f : 0f; // a mão direita atrasa — padrão alternado

			// 0) MISERICÓRDIA (estilo Skeletron no Infernum — "hands hold fire
			// if the player gets close to the head"): quem SALTAR até a altura
			// do corpo do Guardião faz as mãos recolherem sem ferir. Espaço
			// seguro arriscado, mas legível: subir pra cara do colosso funciona.
			// (O hover normal deixa o jogador ~64px ABAIXO do corpo — fora disso.)
			bool naCaraDoColosso = System.Math.Abs(player.Center.Y - parent.Center.Y) < 60f
				&& System.Math.Abs(player.Center.X - parent.Center.X) < 140f;
			if (naCaraDoColosso) {
				Vector2 flank = player.Center + new Vector2(side * 190f, -110f);
				NPC.Center += (flank - NPC.Center) * 0.12f;
				NPC.damage = 0;
				NPC.velocity = Vector2.Zero;
				NPC.rotation = (float)System.Math.Sin(t * 0.5f) * 0.1f * side;
				Lighting.AddLight(NPC.Center, 0.5f, 0.18f, 0.85f);
				return;
			}

			// 1) CACADA: persegue um ponto ao lado do jogador.
			if (t < HandHuntTicks + delay) {
				Vector2 hunt = player.Center + new Vector2(side * 110f, -70f);
				NPC.Center += (hunt - NPC.Center) * 0.1f;
				NPC.rotation = (float)System.Math.Sin(t * 0.5f) * 0.2f * side;
				NPC.damage = 0; // ainda sem aviso, sem dano (justiça do padrão)
			}
			// 2) APONTADOR: trava e telegrafa o eixo do dash.
			else if (t < HandHuntTicks + HandAimTicks + delay) {
				NPC.velocity = Vector2.Zero;
				NPC.Center += Main.rand.NextVector2Circular(1.2f, 1.2f); // tremer = carregada
				NPC.damage = 0;

				// Telegraph: eixo mão→jogador em dux de energia — denso e pulsante.
				if (Main.netMode != NetmodeID.Server && t % 4f < 1f) {
					Vector2 aim = Vector2.Normalize(player.Center - NPC.Center);
					for (int i = 1; i <= 8; i++) {
						float wave = 1f + 0.3f * (float)System.Math.Sin(t * 0.5f + i * 0.7f);
						Dust d = Dust.NewDustPerfect(NPC.Center + aim * i * 24f, DustID.PurpleCrystalShard,
							Vector2.Zero, 140, default, wave);
						d.noGravity = true;
					}
				}
			}
			// 3) DASH: dispara no eixo capturado — AGORA o contato fere.
			else if (t < HandHuntTicks + HandAimTicks + HandDashTicks + delay) {
				if (t <= HandHuntTicks + HandAimTicks + delay + 1f) {
					Vector2 dir = Vector2.Normalize(player.Center - NPC.Center);
					NPC.localAI[1] = dir.X;
					NPC.localAI[3] = dir.Y;
					SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
				}
				Vector2 vel = new Vector2(NPC.localAI[1], NPC.localAI[3]) * HandDashSpeed;
				NPC.Center += vel;
				NPC.rotation = (float)System.Math.Sin(t * 0.5f) * 0.2f * side;
				NPC.damage = GuardiaoEsquecido.HandDamage; // golpe teleguiado após aviso

				// Rastro da investida (a mão corta o ar como uma lâmina viva).
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
					Dust d = Dust.NewDustPerfect(NPC.Center - vel * 0.4f, DustID.Shadowflame,
						-vel * 0.15f, 80, default, 1.3f);
					d.noGravity = true;
				}
			}
			// 4) Recolhimento: volta a flanquear (sem dano).
			else {
				// "Clash" no fim do golpe: a mão freia em burst + tremor curto.
				if (t < HandHuntTicks + HandAimTicks + HandDashTicks + delay + 2f) {
					Fx.Burst(NPC.Center, 40f, 10, DustID.Shadowflame, 3f);
					Fx.Shake(2.5f);
				}
				Vector2 flank = player.Center + new Vector2(side * 170f, -90f);
				NPC.Center += (flank - NPC.Center) * 0.1f;
				NPC.damage = 0;
			}

			NPC.velocity = Vector2.Zero;
			Lighting.AddLight(NPC.Center, 0.5f, 0.18f, 0.85f);
		}

		/// <summary>
		/// PRISÃO DAS MÃOS (fase pelo SubTimer do corpo): 0 reposiciona nos
		/// extremos · 1 colunas de luz (telegraph) · 2 fecho lento com dano —
		/// vel limitada: abrir mão do centro dá tempo de escapar.
		/// </summary>
		private void PrisonMode(NPC parent, Player player, float side) {
			float faseCorpo = parent.ai[3]; // SubTimer do corpo dirige a coreografia
			NPC.velocity = Vector2.Zero;

			if (faseCorpo < 1f) {
				// Reposicionar: extremos, flutuando na altura do jogador.
				Vector2 edge = player.Center + new Vector2(side * 330f, -80f);
				NPC.Center += (edge - NPC.Center) * 0.12f;
				NPC.damage = 0;
				NPC.rotation = 0f;
			}
			else if (faseCorpo < 2f) {
				// Telegraph: colunas de aviso sob cada extremo fechante.
				NPC.Center += Main.rand.NextVector2Circular(1f, 1f);
				NPC.damage = 0;
				if (Main.netMode != NetmodeID.Server && Main.GameUpdateCount % 5f < 1f)
					Fx.Telegraph(NPC.Bottom, 34f, 6, DustID.Shadowflame);
			}
			else {
				// Fecho: converge devagar em direção ao centro (a janela é
				// tempo — fugir do eixo antes das mãos se tocarem).
				Vector2 centro = player.Center + new Vector2(side * 30f, -10f);
				Vector2 delta = centro - NPC.Center;
				float dist = delta.Length();
				if (dist > 1f)
					NPC.Center += Vector2.Normalize(delta) * System.Math.Min(3.2f, dist);
				NPC.damage = GuardiaoEsquecido.HandDamage; // fechando: contato fere
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
					Dust d = Dust.NewDustPerfect(NPC.Center, DustID.Shadowflame,
						Main.rand.NextVector2Circular(1.5f, 1.5f), 100, default, 1.2f);
					d.noGravity = true;
				}
			}

			Lighting.AddLight(NPC.Center, 0.55f, 0.2f, 0.9f);
		}

		public override void FindFrame(int frameHeight) {
			// Pulso de energia: ~7 ticks por frame.
			NPC.frameCounter++;
			if (NPC.frameCounter >= 7) {
				NPC.frameCounter = 0;
				NPC.frame.Y += frameHeight;
				if (NPC.frame.Y >= Main.npcFrameCount[Type] * frameHeight)
					NPC.frame.Y = 0;
			}
		}

		private void Vanish() {
			// Poeira de pedra + energia; sem gore, sem loot, sem som de morte.
			for (int i = 0; i < 10; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height,
					i % 2 == 0 ? DustID.Stone : DustID.PurpleCrystalShard,
					Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f), 120, default, 1.2f);
			}
			NPC.active = false;
			NPC.netUpdate = true;
		}
	}
}