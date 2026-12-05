using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Items.Gigante;
using EcosDoAbismo.Content.Items.Materials.Barras;
using EcosDoAbismo.Content.Projectiles.Gigante;
using EcosDoAbismo.Content.Projectiles.Lich;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Gigante Nórdico, o Guardião do Gelo Eterno. O corpo vem da folha de poses do João (24 quadros convertidos
	/// em pixel art); todos os golpes foram desenhados no pixelfx (src/fx/gelo3), no mesmo pixel 2x2 do corpo.
	///
	/// Movimento no estilo dos bosses do Calamity: inclina com a velocidade, encolhe e estica ao pular e pousar,
	/// deixa rastro nos movimentos rápidos, tem um brilho de contorno na cor da fase e, antes de cada golpe, treme e
	/// o brilho fica vermelho (o aviso). Fase 1: Golpe Horizontal, Golpe Vertical, Rajada de Gelo, Salto Devastador.
	/// Aos 70% ruge e a fase 2 traz a Investida Glacial, Espinhos sob os Pés e a Nevasca. Aos 40% ruge de novo:
	/// fase 3, tudo mais rápido e o Cataclismo Glacial (três ondas de grito e espinhos), que volta aos 20%.
	/// </summary>
	[AutoloadBossHead]
	public class GiganteNordico : ModNPC
	{
		// ai: estado, relógio, posição no ciclo de ataques, fase (1..3); localAI[2] = passada (anima o andar)
		private int State => (int)NPC.ai[0];
		private int Time => (int)NPC.ai[1];
		private int Fase => Math.Max(1, (int)NPC.ai[3]);
		private bool Authority => Main.netMode != NetmodeID.MultiplayerClient;

		private const int Grito = 0, Andar = 1, Horizontal = 2, Vertical = 3, Rajada = 4, Investida = 5, Invocacao = 6, Salto = 7,
			Nevasca = 8, Cataclismo = 9, Fuga = 10;
		private static readonly int[] Ciclo1 = { Horizontal, Vertical, Rajada, Salto };
		private static readonly int[] Ciclo2 = { Horizontal, Investida, Invocacao, Vertical, Nevasca, Rajada, Salto };
		private static readonly int[] Ciclo3 = { Investida, Horizontal, Invocacao, Salto, Rajada, Investida, Vertical, Nevasca, Cataclismo };

		// folha do corpo: 24 poses em 6 colunas (uma folha por fase), cada célula 348x258, pés em (140, 254)
		private const int CW = 348, CH = 258, COLS = 6, PX = 140, PY = 254;
		private const int F_Parado = 0, F_Andar = 4, F_HPrep = 8, F_HMeio = 9, F_HFrente = 10, F_HVolta = 11,
			F_VAlto = 12, F_VDesce = 13, F_VChao = 14, F_VVolta = 15, F_Aponta = 16, F_Ergue = 17, F_Agacha = 18, F_Ar = 19,
			F_Inclina = 20, F_Grito1 = 21, F_Grito2 = 22, F_Pronto = 23;
		// pontas do machado em algumas poses (a partir dos pés, olhando para a direita)
		private static readonly Vector2 M_HPrep = new(-105, -200), M_VAlto = new(-95, -220), M_Ergue = new(115, -230), M_Aponta = new(138, -114);

		// rastro: as últimas poses (só visual)
		private readonly Rectangle[] poses = new Rectangle[10];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 4;
			NPCID.Sets.TrailCacheLength[Type] = 10;
			NPCID.Sets.TrailingMode[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn2] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frozen] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Chilled] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers() { Scale = 0.55f, PortraitScale = 0.7f, PortraitPositionYOverride = 30f });
		}

		public override void SetDefaults() {
			NPC.width = 110;
			NPC.height = 196;
			NPC.lifeMax = 28000;
			NPC.damage = 70;
			NPC.defense = 26;
			NPC.knockBackResist = 0f;
			NPC.boss = true;
			NPC.npcSlots = 12f;
			NPC.aiStyle = -1;
			NPC.noGravity = false;
			NPC.noTileCollide = false;
			NPC.value = Item.buyPrice(gold: 10);
			NPC.HitSound = SoundID.NPCHit4 with { Pitch = -0.6f };
			NPC.DeathSound = SoundID.NPCDeath10 with { Pitch = -0.5f };
			NPC.coldDamage = true;
			Music = MusicID.Boss3;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			NPC.lifeMax = (int)(NPC.lifeMax * 0.72f * balance * bossAdjustment);
			NPC.damage = (int)(NPC.damage * 0.80f);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
			entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow);
			entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.Bestiary.GiganteNordico"));
		}

		private void Muda(int state) {
			if (!Authority) return;
			NPC.ai[0] = state;
			NPC.ai[1] = 0;
			NPC.netUpdate = true;
		}

		/// <summary>Chão sólido (ou plataforma) abaixo de (worldX, feetY): o ponto onde algo fica de pé.</summary>
		public static Vector2 Chao(float worldX, float feetY) {
			int x = Utils.Clamp((int)(worldX / 16), 10, Main.maxTilesX - 11);
			int y = Utils.Clamp((int)(feetY / 16) - 4, 10, Main.maxTilesY - 90);
			for (int step = 0; step < 60; step++) {
				Tile tile = Main.tile[x, y + step];
				if (tile.HasTile && !tile.IsActuated && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]))
					return new Vector2(worldX, (y + step) * 16);
			}
			return new Vector2(worldX, feetY);
		}

		private int Dir => NPC.direction == 0 ? 1 : NPC.direction;
		/// <summary>Um ponto do corpo (medido nas poses, a partir dos pés, olhando para a direita) no mundo.</summary>
		private Vector2 Ponto(float x, float y) => NPC.Bottom + new Vector2(x * Dir, y);
		private void Encara(Player t) { NPC.direction = NPC.spriteDirection = t.Center.X >= NPC.Center.X ? 1 : -1; }
		private int Proj<T>(Vector2 pos, Vector2 vel, int dano, float ai0 = 0, float ai1 = 0, float ai2 = 0) where T : ModProjectile =>
			Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<T>(), dano, 2f, Main.myPlayer, ai0, ai1, ai2);

		// ---------------------------------------------------------------- IA

		public override void AI() {
			NPC.localAI[0]++;
			if (NPC.ai[3] == 0) NPC.ai[3] = 1;
			NPC.TargetClosest(false);
			Player t = Main.player[NPC.target];
			if (State != Fuga && (!t.active || t.dead || Vector2.Distance(t.Center, NPC.Center) > 5000f)) {
				NPC.TargetClosest(false); t = Main.player[NPC.target];
				if (!t.active || t.dead) Muda(Fuga);
			}
			Lighting.AddLight(NPC.Center, new Vector3(0.2f, 0.45f, 0.8f) * (0.6f + 0.2f * Fase));
			NPC.dontTakeDamage = State == Grito && Time < 90;
			if (Fase >= 3 && !Main.dedServ && Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.IceTorch, 0, -2.5f, 0, default, 1.1f);
				d.noGravity = true; d.velocity.X *= 0.2f;
			}
			if (State != Salto) { NPC.noGravity = false; if (State != Fuga) NPC.noTileCollide = false; }

			switch (State) {
				case Grito: DoGrito(t); break;
				case Andar: DoAndar(t); break;
				case Horizontal: DoHorizontal(t); break;
				case Vertical: DoVertical(t); break;
				case Rajada: DoRajada(t); break;
				case Investida: DoInvestida(t); break;
				case Invocacao: DoInvocacao(t); break;
				case Salto: DoSalto(t); break;
				case Nevasca: DoNevasca(t); break;
				case Cataclismo: DoCataclismo(t); break;
				case Fuga: DoFuga(); break;
			}
			Passada();
			NPC.ai[1]++;
			if (State != Andar && State != Salto && State != Investida && NPC.velocity.Y == 0) NPC.velocity.X *= 0.85f;
		}

		private void Proximo(Player t) {
			if (!Authority) return;
			// fases
			if (Fase == 1 && NPC.life < NPC.lifeMax * 0.70f) { NPC.ai[3] = 2; NPC.ai[2] = 0; Muda(Grito); return; }
			if (Fase == 2 && NPC.life < NPC.lifeMax * 0.40f) { NPC.ai[3] = 3; NPC.ai[2] = -1; Muda(Grito); return; } // -1: começa pelo Cataclismo
			if (Fase == 3 && NPC.localAI[3] == 0 && NPC.life < NPC.lifeMax * 0.20f) { NPC.localAI[3] = 1; Muda(Cataclismo); return; }
			// longe demais (ou muito acima/abaixo): pula até o jogador
			Vector2 d = t.Center - NPC.Center;
			if (Math.Abs(d.X) > 900 || Math.Abs(d.Y) > 260) { Muda(Salto); return; }
			if (NPC.ai[2] < 0) { NPC.ai[2] = 0; Muda(Cataclismo); return; }
			int[] ciclo = Fase == 1 ? Ciclo1 : Fase == 2 ? Ciclo2 : Ciclo3;
			int i = (int)NPC.ai[2] % ciclo.Length;
			NPC.ai[2] = i + 1;
			Muda(ciclo[i]);
		}

		private void DoGrito(Player t) {
			// espera tocar o chão (na chegada ele cai do céu)
			if (Time < 30 && NPC.velocity.Y != 0) { NPC.ai[1] = 0; return; }
			Encara(t);
			if (Time == 30) {
				if (!Main.dedServ) {
					SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.8f, Volume = 1.4f }, NPC.Center);
					SoundEngine.PlaySound(SoundID.Item120 with { Pitch = -0.6f }, NPC.Center);
					Fx.Shake(16f);
				}
				if (Authority) Proj<Projectiles.Gigante.Grito>(NPC.Center, Vector2.Zero, 0, 0, NPC.whoAmI);
				// empurra e gela quem está perto
				foreach (Player p in Main.ActivePlayers) {
					if (p.dead || p.Distance(NPC.Center) > 520) continue;
					p.velocity += p.DirectionFrom(NPC.Center) * 10f + new Vector2(0, -3);
					p.AddBuff(BuffID.Chilled, 180);
				}
			}
			if (Time == 1 && Fase > 1 && Main.netMode != NetmodeID.Server)
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.GiganteFase" + Fase), new Color(140, 210, 255));
			if (Time >= 110) Muda(Andar);
		}

		private void DoAndar(Player t) {
			Encara(t);
			float vel = Fase == 1 ? 2.2f : Fase == 2 ? 2.7f : 3.2f;
			float dx = t.Center.X - NPC.Center.X;
			float alvo = Math.Abs(dx) < 90 ? 0 : Math.Sign(dx) * vel;
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, alvo, 0.08f);
			if (NPC.collideX && NPC.velocity.Y == 0) NPC.velocity.Y = -8.5f;
			Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
			int espera = Fase == 1 ? 60 : Fase == 2 ? 42 : 30;
			if (Time >= espera) Proximo(t);
		}

		/// <summary>Avança a passada (a animação do andar segue a distância andada) e faz o passo pesado quando o pé desce.</summary>
		private void Passada() {
			if (State != Andar && State != Nevasca) return;
			if (NPC.velocity.Y != 0 || Math.Abs(NPC.velocity.X) < 0.4f) return;
			int antes = (int)NPC.localAI[2];
			NPC.localAI[2] += Math.Abs(NPC.velocity.X) * 0.045f;
			int agora = (int)NPC.localAI[2];
			if (agora != antes && agora % 2 == 0 && !Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -1f, Volume = 0.35f }, NPC.Bottom);
				if (Main.LocalPlayer.Distance(NPC.Center) < 900) Fx.Shake(1.8f);
				for (int i = 0; i < 7; i++) Dust.NewDust(NPC.BottomLeft + new Vector2(0, -6), NPC.width, 6, DustID.Snow, Main.rand.NextFloat(-2, 2), -1.5f);
			}
		}

		private void Machado(Vector2 ponto) { if (Authority) Proj<GeloNoMachado>(Ponto(ponto.X, ponto.Y), Vector2.Zero, 0); }

		private void DoHorizontal(Player t) {
			int golpes = Fase, fim = 30 + golpes * 44 + 20;
			int k = Time >= 30 ? (Time - 30) / 44 : -1, local = Time >= 30 ? (Time - 30) % 44 : -1;
			if (Time < 30 || local < 26) Encara(t);
			if (Time == 6 || (k > 0 && k < golpes && local == 0)) Machado(M_HPrep);
			if (k >= 0 && k < golpes && local == 26 && !Main.dedServ) Fx.Shake(3f);
			if (k >= 0 && k < golpes && local == 28) {
				NPC.velocity.X = Dir * 6f;
				if (Authority) {
					Vector2 d = t.Center - Ponto(150, -120);
					float a = MathHelper.Clamp((float)Math.Atan2(d.Y, Math.Abs(d.X) + 1f), -0.35f, 0.35f);
					float vel = Fase == 3 ? 10f : 8.5f;
					Proj<Corte>(Ponto(150, -110), new Vector2(Dir * (float)Math.Cos(a), (float)Math.Sin(a)) * vel, 36);
					if (Fase == 3 && k == golpes - 1)
						for (int s = -1; s <= 1; s += 2) {
							float b = a + s * 0.3f;
							int id = Proj<Corte>(Ponto(150, -110), new Vector2(Dir * (float)Math.Cos(b), (float)Math.Sin(b)) * vel * 0.9f, 30);
							Main.projectile[id].scale = 0.75f;
						}
				}
			}
			if (Time >= fim) Muda(Andar);
		}

		private void DoVertical(Player t) {
			if (Time < 36) Encara(t);
			if (Time == 4) Machado(M_VAlto);
			if (Time == 46) {
				if (!Main.dedServ) { Fx.Shake(10f); SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.8f, Volume = 1.1f }, Ponto(80, -10)); }
				if (Authority) {
					Proj<Impacto>(Chao(Ponto(150, 0).X, NPC.Bottom.Y - 40), Vector2.Zero, 0);
					int n = Fase == 1 ? 10 : 13;
					for (int i = 0; i < n; i++) {
						Vector2 c = Chao(NPC.Center.X + Dir * (190 + i * 58), NPC.Bottom.Y - 40);
						Proj<Espinho>(c, Vector2.Zero, 30, i * 3);
					}
					if (Fase == 3) for (int i = 0; i < 6; i++) {
						Vector2 c = Chao(NPC.Center.X - Dir * (110 + i * 58), NPC.Bottom.Y - 40);
						Proj<Espinho>(c, Vector2.Zero, 30, 8 + i * 3);
					}
				}
			}
			if (Time >= 110) Muda(Andar);
		}

		private void DoRajada(Player t) {
			Encara(t);
			int rajadas = Fase == 1 ? 1 : 2;
			if (Time == 6) Machado(M_Aponta);
			for (int r = 0; r < rajadas; r++) if (Time == 30 + r * 28) {
				if (!Main.dedServ) { SoundEngine.PlaySound(SoundID.Item28 with { Pitch = -0.2f, Volume = 1.1f }, NPC.Center); Fx.Shake(3f); }
				if (Authority) {
					int n = Fase == 1 ? 5 : Fase == 2 ? 7 : 9;
					Vector2 boca = Ponto(M_Aponta.X, M_Aponta.Y), dir = (t.Center - boca).SafeNormalize(new Vector2(Dir, 0));
					for (int i = 0; i < n; i++) {
						float a = (i - (n - 1) / 2f) * 0.13f + (r == 1 ? 0.065f : 0);
						Proj<Estilhaco>(boca, dir.RotatedBy(a) * 9f, 24);
					}
				}
			}
			if (Time >= 50 + rajadas * 28) Muda(Andar);
		}

		/// <summary>Investida Glacial: agacha com o machado para trás (aviso), dispara pelo chão com o machado na frente,
		/// deixando espinhos no rastro, e para derrapando (ou bate na parede com um impacto).</summary>
		private const int InvPrep = 40, InvFim = 86;
		private void DoInvestida(Player t) {
			if (Time < InvPrep) {
				Encara(t); NPC.velocity.X *= 0.8f;
				if (Time == 8) Machado(M_HPrep);
				if (Time == 2 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.4f, Volume = 0.7f }, NPC.Center);
				return;
			}
			float vel = Fase == 3 ? 17f : 14f;
			if (Time == InvPrep) {
				if (!Main.dedServ) { Fx.Shake(5f); SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.6f, Volume = 1.1f }, NPC.Center); }
			}
			if (Time < InvFim) {
				NPC.velocity.X = Dir * vel;
				if (Authority && Time % 7 == 0)
					Proj<Espinho>(Chao(NPC.Center.X - Dir * 70, NPC.Bottom.Y - 40), Vector2.Zero, 28, 0);
				if (!Main.dedServ) for (int i = 0; i < 2; i++) Dust.NewDust(NPC.BottomLeft + new Vector2(0, -8), NPC.width, 8, DustID.Snow, -Dir * 4f, -2f, 0, default, 1.3f);
				if (NPC.collideX && Time > InvPrep + 4) {
					if (!Main.dedServ) Fx.Shake(10f);
					if (Authority) Proj<Impacto>(Chao(NPC.Center.X + Dir * 70, NPC.Bottom.Y - 40), Vector2.Zero, 34);
					NPC.velocity.X = -Dir * 3f;
					if (Authority) { NPC.ai[1] = InvFim; NPC.netUpdate = true; }
				}
				return;
			}
			NPC.velocity.X *= 0.86f;
			if (Time >= InvFim + 34) Muda(Andar);
		}

		private void DoInvocacao(Player t) {
			Encara(t);
			if (Time == 1) Machado(M_Ergue);
			if (Time == 14) {
				if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item30 with { Pitch = -0.7f, Volume = 1.2f }, NPC.Center);
				if (Authority) {
					int n = Fase == 2 ? 3 : 5;
					for (int i = 0; i < n; i++) {
						float off = i == 0 ? 0 : (i % 2 == 1 ? 1 : -1) * (170 * ((i + 1) / 2)) + Main.rand.NextFloat(-30, 30);
						Vector2 c = Chao(t.Center.X + t.velocity.X * 20 + off, t.Bottom.Y - 60);
						Proj<EspinhoGrande>(c, Vector2.Zero, 34, i * 7);
					}
				}
			}
			if (Time >= 100) Muda(Andar);
		}

		private int TempoVoo => Fase == 3 ? 46 : 56;
		private const float G = 0.42f;

		private void DoSalto(Player t) {
			if (Time < 24) { Encara(t); NPC.velocity.X *= 0.8f; return; }
			if (Time == 24) {
				NPC.noGravity = NPC.noTileCollide = true;
				if (Authority) {
					int T = TempoVoo;
					float dx = MathHelper.Clamp(t.Center.X - NPC.Center.X, -900, 900), dy = t.Bottom.Y - NPC.Bottom.Y;
					float vy = (dy - 0.5f * G * T * T) / T;
					NPC.velocity = new Vector2(dx / T, Math.Min(vy, -9f));
					NPC.netUpdate = true;
				}
				if (!Main.dedServ) { SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.9f, Volume = 0.8f }, NPC.Bottom); Fx.Shake(4f); }
				return;
			}
			if (Time < 300) {
				NPC.noGravity = true;
				NPC.velocity.Y = Math.Min(NPC.velocity.Y + G, 18f);
				NPC.noTileCollide = !(NPC.velocity.Y > 0 && Time > 24 + TempoVoo * 0.55f && NPC.Bottom.Y > t.Top.Y - 40);
				bool pousou = !NPC.noTileCollide && (NPC.collideY || NPC.velocity.Y == 0) && Time > 30;
				if (pousou || Time > 24 + TempoVoo + 150) { NPC.ai[1] = 300; Pouso(); }
				return;
			}
			NPC.noGravity = false; NPC.noTileCollide = false;
			NPC.velocity.X = 0;
			if (Time >= 345) Muda(Andar);
		}

		private void Pouso() {
			NPC.noGravity = false; NPC.noTileCollide = false; NPC.velocity = Vector2.Zero;
			if (!Authority) return;
			Proj<Impacto>(NPC.Bottom, Vector2.Zero, 40);
			if (Fase >= 2) for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 4; j++)
				Proj<Espinho>(Chao(NPC.Center.X + s * (120 + j * 64), NPC.Bottom.Y - 40), Vector2.Zero, 30, j * 4);
		}

		/// <summary>Nevasca: ruge, quatro a oito estilhaços giram em volta dele e flocos de gelo caem em diagonal sobre o jogador.</summary>
		private void DoNevasca(Player t) {
			Encara(t);
			if (Time == 1) {
				if (!Main.dedServ) { SoundEngine.PlaySound(SoundID.Item120 with { Pitch = -0.4f, Volume = 1.2f }, NPC.Center); Fx.Shake(6f); }
				if (Authority) {
					Proj<Projectiles.Gigante.Grito>(NPC.Center, Vector2.Zero, 0, 0, NPC.whoAmI);
					int n = Fase == 3 ? 8 : 6;
					for (int i = 0; i < n; i++) Proj<EstilhacoOrbital>(NPC.Center, Vector2.Zero, 24, 0, NPC.whoAmI, i * MathHelper.TwoPi / n);
				}
			}
			if (Authority && Time > 24 && Time < 220 && Time % (Fase == 3 ? 9 : 13) == 0) {
				float vento = Dir * 2.2f;
				Vector2 pos = t.Center + new Vector2(Main.rand.NextFloat(-520, 420) - vento * 60, -560);
				Proj<FlocoDoGigante>(pos, new Vector2(vento + Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(5f, 6.5f)), 22);
			}
			float dx = t.Center.X - NPC.Center.X;
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, Math.Abs(dx) < 90 ? 0 : Math.Sign(dx) * 1.2f, 0.06f);
			if (Time >= 230) Muda(Andar);
		}

		/// <summary>Cataclismo Glacial: três ondas. Em cada uma ergue o machado (o gelo se junta), bate no chão com um
		/// grito e duas fileiras de espinhos grandes rompem para os lados.</summary>
		private void DoCataclismo(Player t) {
			Encara(t);
			if (Time == 1 && !Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.9f, Volume = 1.3f }, NPC.Center);
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.GiganteCataclismo"), new Color(160, 220, 255));
			}
			for (int w = 0; w < 3; w++) {
				if (Time == 62 + w * 52 - 36) Machado(M_VAlto);
				if (Time == 62 + w * 52) {
					if (!Main.dedServ) { Fx.Shake(12f); SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.9f, Volume = 1.2f }, NPC.Bottom); }
					if (Authority) {
						Proj<Projectiles.Gigante.Grito>(NPC.Center, Vector2.Zero, 0, 0, NPC.whoAmI);
						Proj<Impacto>(Chao(Ponto(150, 0).X, NPC.Bottom.Y - 40), Vector2.Zero, 36);
						for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 7; j++) {
							float x = NPC.Center.X + s * (130 + j * 96 + (w % 2 == 1 ? 48 : 0));
							Proj<EspinhoGrande>(Chao(x, NPC.Bottom.Y - 40), Vector2.Zero, 36, j * 4);
						}
					}
				}
			}
			if (Time >= 250) Muda(Andar);
		}

		private void DoFuga() {
			NPC.noTileCollide = true; NPC.noGravity = true;
			NPC.velocity.Y -= 0.5f;
			NPC.EncourageDespawn(10);
			if (Time > 120) NPC.active = false;
		}

		// ---------------------------------------------------------------- animação (só visual)

		private int Ciclo(int t, int quadros, int ticks) => (t / ticks) % quadros;

		/// <summary>Qual das 24 poses mostrar agora.</summary>
		private int Quadro() {
			int T = Time;
			switch (State) {
				case Andar:
					return Math.Abs(NPC.velocity.X) > 0.4f && NPC.velocity.Y == 0 ? F_Andar + (int)NPC.localAI[2] % 4 : NPC.velocity.Y != 0 ? F_Ar : Respira();
				case Horizontal: {
					if (T < 8) return F_Pronto;
					if (T < 30) return F_HPrep;
					int k = (T - 30) / 44, l = (T - 30) % 44;
					if (k >= Fase) return T - 30 - Fase * 44 < 10 ? F_HVolta : F_Pronto;
					return l < 20 ? F_HPrep : l < 26 ? F_HMeio : l < 40 ? F_HFrente : F_HVolta;
				}
				case Vertical: return T < 38 ? F_VAlto : T < 46 ? F_VDesce : T < 84 ? F_VChao : T < 98 ? F_VVolta : F_Pronto;
				case Rajada: return T < 22 ? F_Pronto : T < 46 + (Fase == 1 ? 0 : 28) ? F_Aponta : F_Pronto;
				case Investida: return T < 6 ? F_Pronto : T < InvPrep ? F_HPrep : T < InvFim ? F_HFrente : T < InvFim + 18 ? F_HVolta : F_Pronto;
				case Invocacao: case Nevasca:
					if (State == Nevasca && Math.Abs(NPC.velocity.X) > 0.6f && T > 40) return F_Andar + (int)NPC.localAI[2] % 4;
					return T < 8 ? F_Pronto : F_Ergue;
				case Cataclismo: {
					if (T < 16) return (T / 6) % 2 == 0 ? F_Grito1 : F_Grito2;
					int l = (T - 16) % 52;
					return T > 172 ? (T < 186 ? F_VVolta : F_Pronto) : l < 40 ? F_VAlto : l < 46 ? F_VDesce : F_VChao;
				}
				case Salto: return T < 24 ? F_Agacha : T < 300 ? F_Ar : T < 324 ? F_VChao : T < 336 ? F_VVolta : F_Pronto;
				case Grito:
					if (T < 30) return NPC.velocity.Y != 0 ? F_Ar : F_Inclina;
					if (T < 92) return (T / 6) % 2 == 0 ? F_Grito1 : F_Grito2;
					return T < 100 ? F_Inclina : F_Pronto;
				case Fuga: return F_Ar;
				default: return Respira();
			}
		}
		private int Respira() { int c = Ciclo((int)NPC.localAI[0], 6, 10); return F_Parado + (c < 4 ? c : 6 - c); }

		/// <summary>0..1: quanto o golpe que vem está avisando (o brilho vai para o vermelho e o corpo treme).</summary>
		private float Aviso() {
			int T = Time;
			float r(int a, int b) => T >= a && T < b ? (T - a) / (float)(b - a) : 0f;
			switch (State) {
				case Horizontal: {
					if (T < 30) return r(6, 30);
					int k = (T - 30) / 44, l = (T - 30) % 44;
					return k < Fase && l < 26 ? Math.Max(0.35f, l / 26f) : 0f;
				}
				case Vertical: return r(4, 46);
				case Rajada: return Math.Max(r(6, 30), Fase > 1 ? r(34, 58) : 0f);
				case Investida: return T < InvPrep ? r(0, InvPrep) : T < InvFim ? 0.8f : 0f;
				case Invocacao: return r(0, 14);
				case Salto: return T < 24 ? r(0, 24) : T < 300 ? 0.5f : 0f;
				case Cataclismo: {
					float m = 0f;
					for (int w = 0; w < 3; w++) m = Math.Max(m, r(62 + w * 52 - 36, 62 + w * 52));
					return m;
				}
				default: return 0f;
			}
		}

		/// <summary>Encolhe e estica (a partir dos pés): agachar, decolar, pousar, bater o machado, rugir, andar.</summary>
		private Vector2 Escala() {
			int T = Time;
			float u;
			switch (State) {
				case Salto:
					if (T < 24) { u = T / 24f; return new Vector2(1f + 0.07f * u, 1f - 0.07f * u); }
					if (T < 38) { u = 1f - (T - 24) / 14f; return new Vector2(1f - 0.06f * u, 1f + 0.08f * u); }
					if (T >= 300 && T < 318) { u = 1f - (T - 300) / 18f; return new Vector2(1f + 0.12f * u, 1f - 0.10f * u); }
					break;
				case Vertical:
				case Cataclismo: {
					int l = State == Vertical ? T - 46 : (T - 62) % 52;
					if (l >= 0 && l < 12 && T >= (State == Vertical ? 46 : 62)) { u = 1f - l / 12f; return new Vector2(1f + 0.06f * u, 1f - 0.05f * u); }
					break;
				}
				case Investida:
					if (T < InvPrep) { u = T / (float)InvPrep; return new Vector2(1f + 0.04f * u, 1f - 0.04f * u); }
					if (T < InvFim) return new Vector2(1.04f, 0.97f);
					break;
				case Grito:
					if (T >= 30 && T < 92) return new Vector2(1f + 0.015f * (float)Math.Sin(T * 0.9f), 1f + 0.02f * (float)Math.Sin(T * 0.9f + 1f));
					break;
			}
			if (State == Andar && Math.Abs(NPC.velocity.X) > 0.4f && NPC.velocity.Y == 0) {
				float f = NPC.localAI[2] % 2f; // um passo a cada 2 poses
				return new Vector2(1f, 1f - 0.015f * (float)Math.Sin(f * Math.PI));
			}
			return Vector2.One;
		}

		/// <summary>Inclinação em volta dos pés: para a frente andando ou investindo, com o salto no ar.</summary>
		private float Inclinacao() {
			if (State == Investida && Time >= InvPrep && Time < InvFim) return Dir * 0.08f;
			if (State == Investida && Time < InvPrep) return -Dir * 0.04f * Time / InvPrep;
			if (State == Salto && Time >= 24 && Time < 300) return Dir * MathHelper.Clamp(-NPC.velocity.Y * 0.012f, -0.12f, 0.12f);
			if (NPC.velocity.Y == 0) return MathHelper.Clamp(NPC.velocity.X * 0.012f, -0.05f, 0.05f);
			return 0f;
		}

		private bool Rastro() {
			if (State == Salto) return Time >= 24 && Time < 300;
			if (State == Investida) return Time >= InvPrep && Time < InvFim + 10;
			if (State == Horizontal && Time >= 30) { int l = (Time - 30) % 44; return (Time - 30) / 44 < Fase && l >= 20 && l < 34; }
			return State == Vertical && Time >= 38 && Time < 52;
		}

		private static Color CorFase(int fase) => fase switch { 1 => new Color(80, 160, 255), 2 => new Color(120, 200, 255), _ => new Color(190, 235, 255) };

		public override void FindFrame(int frameHeight) {
			int q = NPC.IsABestiaryIconDummy ? Respira() : Quadro();
			NPC.frame = new Rectangle(q % COLS * CW, q / COLS * CH, CW, CH);
			if (NPC.IsABestiaryIconDummy) return;
			for (int i = poses.Length - 1; i > 0; i--) poses[i] = poses[i - 1];
			poses[0] = NPC.frame;
		}

		private static Texture2D Folha(int fase, bool luz) =>
			ModContent.Request<Texture2D>("EcosDoAbismo/Content/NPCs/Bosses/GiganteNordico" + (fase > 1 ? "_F" + fase : "") + (luz ? "_Luz" : "")).Value;

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			bool dummy = NPC.IsABestiaryIconDummy;
			int fase = dummy ? 1 : Fase, dir = dummy ? 1 : Dir;
			var fx = dir < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			float av = dummy ? 0f : Aviso();
			// tremor do aviso: um pixel de arte (2 px) para os lados
			Vector2 tremor = !dummy && av > 0.55f ? new Vector2(Main.rand.Next(-1, 2), Main.rand.Next(-1, 2)) * 2f : Vector2.Zero;
			Vector2 pe = NPC.Bottom + new Vector2(0, NPC.gfxOffY + 2) - screenPos;
			Vector2 origem = new Vector2(dir < 0 ? CW - PX : PX, PY);
			Vector2 esc = dummy ? Vector2.One : Escala();
			float rot = dummy ? 0f : Inclinacao();
			Texture2D corpo = Folha(fase, false), luz = Folha(fase, true);
			Color tom = Color.Lerp(CorFase(fase), new Color(255, 70, 70), av);

			// rastro: as poses de alguns ticks atrás, tingidas e sumindo
			if (!dummy && Rastro())
				for (int i = 2; i < poses.Length; i += 2) {
					if (poses[i].Width == 0) continue;
					Vector2 p = NPC.oldPos[i] + new Vector2(NPC.width / 2f, NPC.height + NPC.gfxOffY + 2) - screenPos;
					spriteBatch.Draw(corpo, p, poses[i], tom * (0.42f * (1f - i / (float)poses.Length)), rot, origem, esc, fx, 0f);
				}

			// brilho de contorno (no lugar da borda preta): o corpo desenhado 4 vezes em volta, somando luz na cor da fase
			if (!dummy) {
				float pulso = 0.5f + 0.5f * (float)Math.Sin(NPC.localAI[0] * 0.06f);
				float forca = 0.22f + 0.06f * fase + 0.12f * pulso * (fase - 1) + 0.25f * av;
				Color c = new Color(tom.R, tom.G, tom.B, 0) * forca;
				for (int k = 0; k < 4; k++) {
					Vector2 off = new Vector2(k == 0 ? 2 : k == 1 ? -2 : 0, k == 2 ? 2 : k == 3 ? -2 : 0);
					spriteBatch.Draw(corpo, pe + tremor + off, NPC.frame, c, rot, origem, esc, fx, 0f);
				}
			}

			Color cor = dummy ? Color.White : NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.3f));
			spriteBatch.Draw(corpo, pe + tremor, NPC.frame, cor, rot, origem, esc, fx, 0f);
			float b = dummy ? 0.8f : 0.75f + 0.12f * fase + (State == Invocacao || State == Nevasca || State == Cataclismo ? 0.2f : 0f) + 0.3f * av;
			Color cl = Color.Lerp(Color.White, new Color(255, 80, 80), av);
			float b1 = Math.Min(b, 1f);
			spriteBatch.Draw(luz, pe + tremor, NPC.frame, new Color(cl.R / 255f * b1, cl.G / 255f * b1, cl.B / 255f * b1, 0f), rot, origem, esc, fx, 0f);
			if (b > 1f) spriteBatch.Draw(luz, pe + tremor, NPC.frame, new Color(cl.R / 255f * (b - 1f), cl.G / 255f * (b - 1f), cl.B / 255f * (b - 1f), 0f), rot, origem, esc, fx, 0f);
			return false;
		}

		// ---------------------------------------------------------------- loot e morte

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<MachadoDoGeloEterno>(), ModContent.ItemType<CoracaoGlacial>()));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BarraDePrataGlacial>(), 1, 15, 25));
			npcLoot.Add(ItemDropRule.Common(ItemID.FrostCore, 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ItemID.IceBlock, 1, 40, 80));
		}

		public override void BossLoot(ref int potionType) => potionType = ItemID.GreaterHealingPotion;

		public override void OnKill() {
			if (!Authority) return;
			// morre num estouro de gelo: impacto e um anel de espinhos (só visual)
			Projectile.NewProjectile(NPC.GetSource_Death(), NPC.Bottom, Vector2.Zero, ModContent.ProjectileType<Impacto>(), 0, 0, Main.myPlayer);
			for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 3; j++)
				Projectile.NewProjectile(NPC.GetSource_Death(), Chao(NPC.Center.X + s * (40 + j * 70), NPC.Bottom.Y - 40), Vector2.Zero, ModContent.ProjectileType<EspinhoGrande>(), 0, 0, Main.myPlayer, j * 5);
			DownedBossSystem.downedGiganteNordico = true;
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.dedServ) return;
			for (int i = 0; i < (NPC.life <= 0 ? 80 : 5); i++)
				Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 2 == 0 ? DustID.IceTorch : DustID.Snow, hit.HitDirection * 2, -2, 0, default, 1.3f);
			if (NPC.life <= 0) Fx.Shake(14f);
		}
	}
}
