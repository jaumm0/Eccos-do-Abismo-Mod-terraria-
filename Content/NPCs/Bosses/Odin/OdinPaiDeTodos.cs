using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Items.Materials.Barras;
using EcosDoAbismo.Content.Items.Odin;
using EcosDoAbismo.Content.Projectiles.Odin;
using EcosDoAbismo.Content.Subworlds;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses.Odin
{
	/// <summary>
	/// Odin, o Pai de Todos — o chefe final do Ecos do Abismo, na Arena Rúnica. O corpo vem das duas folhas de poses
	/// do João (11 poses convertidas): parado, Gungnir erguida, estocada, carga do orbe, disparo do raio, mergulho,
	/// levitando, desperto (aura de raios), ferido, morte e o aceno que manda os corvos.
	///
	/// Fase 1: Estocada de Gungnir, Corvos de Hugin e Munin, Gungnir Arremessada (espinhos onde crava), Chuva de
	/// Estilhaços, Meia-Lua de Gelo e o Mergulho (erupção de espinhos dos dois lados). Abaixo de 55%: cambaleia,
	/// desperta numa aura de raios e a fase 2 soma Gungnir Desperta (o raio de gelo com runas que varre a arena),
	/// Tempestade (relâmpagos onde o jogador está), Selos Rúnicos que explodem e Orbes Rúnicos.
	/// </summary>
	[AutoloadBossHead]
	public class OdinPaiDeTodos : ModNPC
	{
		// ------------------------------------------------------------------ poses (medidas no Python ao converter)
		private readonly struct Pose
		{
			public readonly string Nome; public readonly int Fx, Fy, Px, Py; public readonly bool Voa;
			public Pose(string nome, int fx, int fy, int px = 0, int py = 0, bool voa = true) { Nome = nome; Fx = fx; Fy = fy; Px = px; Py = py; Voa = voa; }
		}
		// Fx/Fy = fivela do cinto (fica no centro do Odin); Px/Py = ponta da lança. Tudo olhando para a direita.
		private static readonly Pose P_Parado = new("Parado", 102, 126);
		private static readonly Pose P_Ergue = new("Ergue", 123, 161, 271, 159);
		private static readonly Pose P_Estocada = new("Estocada", 170, 125, 541, 100);
		private static readonly Pose P_Carga = new("Carga", 122, 123, 289, 108);
		private static readonly Pose P_Raio = new("Raio", 143, 116, 284, 72);
		private static readonly Pose P_Mergulho = new("Mergulho", 144, 151, 301, 277);
		private static readonly Pose P_Levita = new("Levita", 78, 86);
		private static readonly Pose P_Aura = new("Aura", 59, 123);
		private static readonly Pose P_Ferido = new("Ferido", 166, 149);
		private static readonly Pose P_Morte = new("Morte", 169, 214, voa: false);
		private static readonly Pose P_Aceno = new("Aceno", 132, 143);

		// ------------------------------------------------------------------ estados
		private int State => (int)NPC.ai[0];
		private int T => (int)NPC.ai[1];
		private int Fase => Math.Max(1, (int)NPC.ai[3]);
		private bool Authority => Main.netMode != NetmodeID.MultiplayerClient;

		private const int Chegada = 0, Flutuar = 1, Estocada = 2, Arremesso = 3, Corvos = 4, Chuva = 5, Mergulho = 6, MeiaLua = 7,
			Despertar = 8, GungnirDesperta = 9, Tempestade = 10, Selo = 11, Orbes = 12, Morte = 13, Fuga = 14;
		private static readonly int[] Ciclo1 = { Estocada, Corvos, Arremesso, Chuva, MeiaLua, Mergulho };
		private static readonly int[] Ciclo2 = { GungnirDesperta, Estocada, Tempestade, Corvos, Selo, Mergulho, Orbes, Arremesso, Chuva, MeiaLua, Estocada, Tempestade };

		private int DanoContato = 120;
		private Pose pose = P_Levita;
		private float bob;
		private bool morteFinal;
		private int lado = 1; // de que lado do jogador ele fica
		private float alvoImpacto; // y do chão no mergulho

		/// <summary>Enquanto true, o orbe de carga fica preso na ponta da lança.</summary>
		public bool Carregando { get; private set; }
		/// <summary>Direção atual do raio de gelo (a Gungnir Desperta).</summary>
		public float AnguloDoRaio { get; private set; }

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.TrailCacheLength[Type] = 8;
			NPCID.Sets.TrailingMode[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			foreach (int b in new[] { BuffID.Frostburn, BuffID.Frostburn2, BuffID.Frozen, BuffID.Chilled, BuffID.Confused, BuffID.Poisoned, BuffID.OnFire })
				NPCID.Sets.SpecificDebuffImmunity[Type][b] = true;
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers() { Scale = 0.6f, PortraitScale = 0.7f, PortraitPositionYOverride = 20f });
		}

		public override void SetDefaults() {
			NPC.width = 96; NPC.height = 205;
			NPC.lifeMax = 98000; NPC.damage = 120; NPC.defense = 55;
			NPC.knockBackResist = 0f;
			NPC.boss = true; NPC.npcSlots = 15f;
			NPC.aiStyle = -1; NPC.noGravity = true; NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 30);
			NPC.HitSound = SoundID.NPCHit4 with { Pitch = -0.3f };
			NPC.DeathSound = SoundID.NPCDeath10 with { Pitch = -0.4f };
			NPC.coldDamage = true;
			NPC.alpha = 255;
			Music = MusicID.Boss5;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source) { DanoContato = Math.Max(NPC.damage, 1); }

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance * bossAdjustment);
			NPC.damage = (int)(NPC.damage * 0.8f);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
			entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
			entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.Bestiary.OdinPaiDeTodos"));
		}

		// ------------------------------------------------------------------ ajudas
		private void Muda(int state) {
			if (!Authority) return;
			NPC.ai[0] = state; NPC.ai[1] = 0; NPC.netUpdate = true;
			NPC.rotation = 0f;
			Carregando = false;
		}
		private void Proximo() {
			int[] c = Fase >= 2 ? Ciclo2 : Ciclo1;
			int i = (int)NPC.ai[2] % c.Length;
			NPC.ai[2] = i + 1;
			Muda(c[i]);
		}
		private int Dir => NPC.direction == 0 ? 1 : NPC.direction;
		private void Encara(Player p) { NPC.direction = NPC.spriteDirection = p.Center.X >= NPC.Center.X ? 1 : -1; }
		private void Voar(Vector2 alvo, float vel, float inercia) {
			Vector2 d = alvo - NPC.Center;
			Vector2 quer = d.Length() < 20f ? Vector2.Zero : Vector2.Normalize(d) * Math.Min(vel, d.Length() / 8f + 2f);
			NPC.velocity = (NPC.velocity * (inercia - 1f) + quer) / inercia;
		}
		private int Dano(int baseDano) => Main.masterMode ? baseDano / 3 : Main.expertMode ? baseDano / 2 : baseDano;
		private int Proj<T>(Vector2 pos, Vector2 vel, int dano, float ai0 = 0, float ai1 = 0, float ai2 = 0) where T : ModProjectile =>
			Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<T>(), dano > 0 ? Dano(dano) : 0, 2f, Main.myPlayer, ai0, ai1, ai2);
		private Vector2 Corpo => NPC.Center + new Vector2(0, bob);
		/// <summary>Ponta da Gungnir na pose atual, no mundo.</summary>
		public Vector2 PontaDaLanca() {
			Pose p = pose;
			if (p.Px == 0) return Corpo + new Vector2(84 * Dir, -28);
			Vector2 off = new((p.Px - p.Fx) * Dir, p.Py - p.Fy);
			return Corpo + off.RotatedBy(NPC.rotation);
		}
		private Vector2 Mao => Corpo + new Vector2(67 * Dir, -61);

		// ------------------------------------------------------------------ IA
		public override void AI() {
			if (NPC.ai[3] == 0) NPC.ai[3] = 1;
			NPC.TargetClosest(false);
			Player t = Main.player[NPC.target];
			if (State != Fuga && State != Morte && (!t.active || t.dead || Vector2.Distance(t.Center, NPC.Center) > 6000f)) {
				NPC.TargetClosest(false); t = Main.player[NPC.target];
				if (!t.active || t.dead) Muda(Fuga);
			}
			lado = NPC.Center.X >= t.Center.X ? 1 : -1;
			NPC.damage = 0;
			NPC.dontTakeDamage = false;
			bob = pose.Voa ? (float)Math.Sin(Main.GameUpdateCount * 0.05f) * 6f : 0f;
			Lighting.AddLight(NPC.Center, new Vector3(0.25f, 0.45f, 0.9f) * (Fase >= 2 ? 1.4f : 0.9f));
			if (NPC.alpha > 0 && State != Chegada) NPC.alpha = Math.Max(0, NPC.alpha - 12);

			if (Fase == 1 && State != Despertar && State != Chegada && State != Morte && State != Fuga && NPC.life < NPC.lifeMax * 0.55f) {
				Muda(Despertar);
			}
			if (Fase >= 2 && !Main.dedServ && Main.rand.NextBool(5)) {
				Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Electric, 0, -1.5f, 0, default, 0.7f);
				d.noGravity = true; d.velocity *= 0.4f;
			}

			switch (State) {
				case Chegada: DoChegada(t); break;
				case Flutuar: DoFlutuar(t); break;
				case Estocada: DoEstocada(t); break;
				case Arremesso: DoArremesso(t); break;
				case Corvos: DoCorvos(t); break;
				case Chuva: DoChuva(t); break;
				case Mergulho: DoMergulho(t); break;
				case MeiaLua: DoMeiaLua(t); break;
				case Despertar: DoDespertar(t); break;
				case GungnirDesperta: DoGungnirDesperta(t); break;
				case Tempestade: DoTempestade(t); break;
				case Selo: DoSelo(t); break;
				case Orbes: DoOrbes(t); break;
				case Morte: DoMorte(t); break;
				case Fuga: DoFuga(); break;
			}
			NPC.ai[1]++;
		}

		private void DoChegada(Player t) {
			pose = P_Levita;
			NPC.dontTakeDamage = true;
			if (T == 0) {
				if (ArenaRunicaSystemAtiva()) NPC.Center = ArenaRunicaSubworld.CentroDaLuta;
				else NPC.Center = t.Center + new Vector2(0, -300);
				NPC.velocity = Vector2.Zero;
				if (!Main.dedServ) {
					for (int i = 0; i < 40; i++) { Dust d = Dust.NewDustPerfect(NPC.Center, DustID.IceTorch, Main.rand.NextVector2Circular(10, 10), 0, default, 2f); d.noGravity = true; }
				}
				if (Authority) Proj<OdinImpactoVisual>(NPC.Center, Vector2.Zero, 0, 1.8f);
			}
			NPC.alpha = Math.Max(0, 255 - T * 4);
			NPC.velocity *= 0.9f;
			Encara(t);
			if (T == 70) {
				SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.5f }, NPC.Center);
				if (!Main.dedServ) Fx.Shake(10f);
				if (Authority) for (int i = 0; i < 6; i++) Proj<OdinCorvoHostil>(NPC.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 6f, 50);
			}
			if (T >= 120) Muda(Flutuar);
		}
		private static bool ArenaRunicaSystemAtiva() => Common.Systems.ArenaRunicaSystem.Ativa;

		private void DoFlutuar(Player t) {
			pose = P_Parado;
			Encara(t);
			Voar(t.Center + new Vector2(lado * 330f, -150f), Fase >= 2 ? 13f : 10f, 16f);
			NPC.rotation = NPC.velocity.X * 0.012f;
			if (T >= (Fase >= 2 ? 32 : 50)) Proximo();
		}

		private void DoEstocada(Player t) {
			int vezes = Fase >= 2 ? 4 : 3, ciclo = 64, k = T % ciclo, n = T / ciclo;
			if (n >= vezes) { NPC.velocity *= 0.9f; Muda(Flutuar); return; }
			if (k < 30) {
				pose = P_Carga;
				Encara(t);
				Voar(t.Center + new Vector2(lado * 430f, -10f), 18f, 8f);
				NPC.localAI[1] = (t.Center + t.velocity * 6f - NPC.Center).ToRotation();
				if (k == 0) SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.4f, Volume = 0.6f }, NPC.Center);
			}
			else if (k == 30) {
				pose = P_Estocada;
				Vector2 d = NPC.localAI[1].ToRotationVector2();
				d.Y = MathHelper.Clamp(d.Y, -0.45f, 0.45f);
				NPC.velocity = Vector2.Normalize(d) * (Fase >= 2 ? 30f : 26f);
				NPC.direction = NPC.spriteDirection = NPC.velocity.X >= 0 ? 1 : -1;
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.6f }, NPC.Center);
			}
			else {
				pose = P_Estocada;
				NPC.damage = DanoContato;
				if (k > 52) NPC.velocity *= 0.85f;
				NPC.rotation = MathHelper.Clamp(NPC.velocity.Y * 0.02f * Dir, -0.35f, 0.35f);
				if (!Main.dedServ) for (int i = 0; i < 2; i++) { Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.IceTorch, -NPC.velocity.X * 0.2f, 0, 0, default, 1.4f); d.noGravity = true; }
				if (Fase >= 2 && Authority && k % 6 == 0 && k < 52) {
					Proj<OdinEstilhacoQueda>(NPC.Center, new Vector2(0, -7f), 70, 0, Main.rand.Next(5));
					Proj<OdinEstilhacoQueda>(NPC.Center, new Vector2(0, 7f), 70, 0, Main.rand.Next(5));
				}
			}
		}

		private void DoArremesso(Player t) {
			pose = P_Ergue;
			Encara(t);
			int fim = Fase >= 2 ? 120 : 95;
			Voar(t.Center + new Vector2(lado * 380f, -220f), 12f, 12f);
			if (T == 10) SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.6f }, NPC.Center);
			if (T == 45 || (Fase >= 2 && T == 80)) {
				if (Authority) {
					Vector2 alvo = t.Center + t.velocity * 14f;
					Vector2 de = PontaDaLanca();
					Proj<OdinLancaArremessada>(de, Vector2.Normalize(alvo - de) * (Fase >= 2 ? 28f : 24f), 80);
				}
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.6f, Volume = 1.2f }, NPC.Center);
			}
			if (T >= fim) Muda(Flutuar);
		}

		private void DoCorvos(Player t) {
			pose = P_Aceno;
			Encara(t);
			Voar(t.Center + new Vector2(lado * 360f, -120f), 6f, 20f);
			int qtd = Fase >= 2 ? 9 : 6;
			if (T >= 25 && (T - 25) % 14 == 0 && (T - 25) / 14 < qtd) {
				if (Authority) {
					float ang = (t.Center - Mao).ToRotation() + Main.rand.NextFloat(-0.7f, 0.7f);
					Proj<OdinCorvoHostil>(Mao, ang.ToRotationVector2() * 7f, 65);
				}
				SoundEngine.PlaySound(SoundID.NPCHit49 with { Pitch = 0.4f, Volume = 0.5f }, Mao);
			}
			if (T >= 25 + qtd * 14 + 30) Muda(Flutuar);
		}

		private void DoChuva(Player t) {
			pose = P_Levita;
			Encara(t);
			if (T < 40) Voar(t.Center + new Vector2(0, -380f), 14f, 10f);
			else Voar(new Vector2(t.Center.X, t.Center.Y - 380f), 4f, 30f);
			int passo = Fase >= 2 ? 5 : 7;
			if (T >= 40 && T <= 160 && T % passo == 0 && Authority) {
				Vector2 de = new(t.Center.X + Main.rand.NextFloat(-650f, 650f), t.Center.Y - 560f);
				if (T % 30 == 0) de.X = t.Center.X + t.velocity.X * 20f;
				Vector2 v = new Vector2(0, 16f).RotatedBy(Main.rand.NextFloat(-0.15f, 0.15f));
				Proj<OdinEstilhacoQueda>(de, v, 70, 32, Main.rand.Next(5));
			}
			if (T == 40) SoundEngine.PlaySound(SoundID.Item120 with { Pitch = -0.3f }, NPC.Center);
			if (T >= 190) Muda(Flutuar);
		}

		private void DoMergulho(Player t) {
			if (T < 50) {
				pose = P_Levita;
				Encara(t);
				Voar(t.Center + new Vector2(0, -460f), 18f, 8f);
				return;
			}
			if (T == 50) {
				float x = t.Center.X + t.velocity.X * 15f;
				alvoImpacto = OdinArte.Chao(x, t.Center.Y - 40f).Y;
				Vector2 alvo = new(x, alvoImpacto - 131f);
				NPC.velocity = Vector2.Normalize(alvo - NPC.Center) * 30f;
				NPC.direction = NPC.spriteDirection = NPC.velocity.X >= 0 ? 1 : -1;
				NPC.localAI[2] = 0;
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.8f, Volume = 1.2f }, NPC.Center);
			}
			if (NPC.localAI[2] == 0) {
				pose = P_Mergulho;
				NPC.damage = DanoContato;
				NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.015f, -0.4f, 0.4f);
				if (!Main.dedServ) for (int i = 0; i < 2; i++) { Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.IceTorch, 0, -4, 0, default, 1.5f); d.noGravity = true; }
				if (NPC.Center.Y >= alvoImpacto - 135f || T > 115) {
					NPC.localAI[2] = T;
					NPC.velocity = Vector2.Zero;
					NPC.Center = new Vector2(NPC.Center.X, alvoImpacto - 131f);
					SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.6f, Volume = 1.3f }, NPC.Bottom);
					if (!Main.dedServ) Fx.Shake(14f);
					if (Authority) {
						Proj<OdinImpactoVisual>(new Vector2(NPC.Center.X, alvoImpacto - 20f), Vector2.Zero, 0, 1.4f);
						for (int s = -1; s <= 1; s += 2)
							for (int k = 1; k <= 7; k++)
								Proj<OdinErupcaoGelo>(OdinArte.Chao(NPC.Center.X + s * k * 85f, alvoImpacto - 60f), Vector2.Zero, 85, k * 4, k > 4 ? 1 : 0);
						if (Fase >= 2) for (int s = -1; s <= 1; s += 2) Proj<OdinMeiaLuaOnda>(new Vector2(NPC.Center.X + s * 30, alvoImpacto - 50f), new Vector2(s * 11f, 0), 75);
					}
				}
			}
			else {
				pose = P_Parado;
				NPC.rotation = 0;
				NPC.Center = new Vector2(NPC.Center.X, alvoImpacto - 123f);
				if (T > NPC.localAI[2] + 40) Muda(Flutuar);
			}
		}

		private void DoMeiaLua(Player t) {
			pose = P_Ergue;
			Encara(t);
			Voar(t.Center + new Vector2(lado * 400f, -100f), 10f, 14f);
			bool golpe = T == 30 || T == 70 || (Fase >= 2 && T == 110);
			if (golpe) {
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.2f }, NPC.Center);
				if (Authority) {
					int n = Fase >= 2 ? 5 : 3;
					float baseAng = (t.Center - PontaDaLanca()).ToRotation();
					for (int i = 0; i < n; i++) {
						float a = baseAng + (i - (n - 1) / 2f) * 0.3f;
						Proj<OdinMeiaLuaOnda>(PontaDaLanca(), a.ToRotationVector2() * 9f, 75);
					}
				}
			}
			if (T >= (Fase >= 2 ? 140 : 100)) Muda(Flutuar);
		}

		private void DoDespertar(Player t) {
			NPC.dontTakeDamage = true;
			NPC.velocity *= 0.9f;
			if (T < 70) {
				pose = P_Ferido;
				Encara(t);
				if (T == 0) {
					SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.8f }, NPC.Center);
					NPC.velocity = new Vector2(-Dir * 5f, -3f);
					if (!Main.dedServ) Fx.Shake(8f);
				}
				return;
			}
			pose = P_Aura;
			if (T == 70) {
				SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.7f, Volume = 1.4f }, NPC.Center);
				SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
				if (!Main.dedServ) {
					Fx.Shake(18f);
					for (int i = 0; i < 70; i++) { Dust d = Dust.NewDustPerfect(NPC.Center, DustID.Electric, Main.rand.NextVector2Circular(14, 14), 0, default, 1.6f); d.noGravity = true; }
				}
				if (Authority) Proj<OdinImpactoVisual>(NPC.Center, Vector2.Zero, 0, 2.2f);
			}
			if (T > 70 && T % 18 == 0 && T < 180 && Authority)
				Proj<OdinRelampagoQueda>(OdinArte.Chao(t.Center.X + Main.rand.NextFloat(-500, 500), t.Center.Y - 60), Vector2.Zero, 80, 45);
			if (T >= 190) {
				NPC.ai[3] = 2;
				NPC.ai[2] = 0;
				Muda(Flutuar);
			}
		}

		private void DoGungnirDesperta(Player t) {
			if (T < 85) {
				pose = P_Carga;
				Carregando = true;
				Encara(t);
				if (T < 45) Voar(t.Center + new Vector2(lado * 560f, -30f), 16f, 8f);
				else NPC.velocity *= 0.8f;
				float ang = (t.Center - Corpo).ToRotation();
				NPC.rotation = Dir == 1 ? MathHelper.Clamp(MathHelper.WrapAngle(ang), -0.55f, 0.55f) : MathHelper.Clamp(MathHelper.WrapAngle(ang - MathHelper.Pi), -0.55f, 0.55f);
				if (T == 1 && Authority) Proj<OdinOrbeRunico>(PontaDaLanca(), Vector2.Zero, 0, NPC.whoAmI, 1);
				if (T == 45) SoundEngine.PlaySound(SoundID.Item117 with { Pitch = -0.5f }, NPC.Center);
				AnguloDoRaio = (t.Center - PontaDaLanca()).ToRotation();
				return;
			}
			Carregando = false;
			pose = P_Raio;
			NPC.velocity *= 0.85f;
			if (T == 85) {
				SoundEngine.PlaySound(SoundID.Zombie104 with { Pitch = -0.2f, Volume = 1.1f }, NPC.Center);
				if (!Main.dedServ) Fx.Shake(10f);
				if (Authority) {
					int id = Proj<OdinFeixeGungnir>(PontaDaLanca(), Vector2.Zero, 110, NPC.whoAmI);
					if (id >= 0 && id < Main.maxProjectiles) Main.projectile[id].rotation = AnguloDoRaio;
				}
			}
			float quer = (t.Center - PontaDaLanca()).ToRotation();
			AnguloDoRaio = AnguloDoRaio.AngleTowards(quer, Fase >= 2 ? 0.0125f : 0.01f);
			NPC.rotation = Dir == 1 ? MathHelper.Clamp(MathHelper.WrapAngle(AnguloDoRaio), -0.55f, 0.55f) : MathHelper.Clamp(MathHelper.WrapAngle(AnguloDoRaio - MathHelper.Pi), -0.55f, 0.55f);
			foreach (Projectile p in Main.ActiveProjectiles)
				if (p.type == ModContent.ProjectileType<OdinFeixeGungnir>() && (int)p.ai[0] == NPC.whoAmI) p.rotation = AnguloDoRaio;
			if (T >= 85 + OdinFeixeGungnir.Duracao + 25) Muda(Flutuar);
		}

		private void DoTempestade(Player t) {
			pose = P_Aura;
			Encara(t);
			Voar(t.Center + new Vector2(lado * 300f, -260f), 6f, 20f);
			if (T >= 20 && T <= 20 + 16 * 7 && (T - 20) % 16 == 0 && Authority) {
				Proj<OdinRelampagoQueda>(OdinArte.Chao(t.Center.X + t.velocity.X * 20f, t.Center.Y - 40f), Vector2.Zero, 85, 40);
				Proj<OdinRelampagoQueda>(OdinArte.Chao(t.Center.X + Main.rand.NextFloat(-420f, 420f), t.Center.Y - 40f), Vector2.Zero, 85, 50);
			}
			if (T == 20) SoundEngine.PlaySound(SoundID.Item93 with { Pitch = -0.5f }, NPC.Center);
			if (T >= 170) Muda(Flutuar);
		}

		private void DoSelo(Player t) {
			pose = P_Levita;
			Encara(t);
			Voar(t.Center + new Vector2(lado * 340f, -200f), 8f, 16f);
			if ((T == 20 || T == 85) && Authority) {
				float giro = Main.rand.NextFloat(MathHelper.TwoPi);
				Proj<OdinSeloRunico>(t.Center + t.velocity * 10f, Vector2.Zero, 90, 55, giro);
				for (int s = -1; s <= 1; s += 2)
					Proj<OdinSeloRunico>(t.Center + new Vector2(s * 210f, Main.rand.NextFloat(-90f, 90f)), Vector2.Zero, 90, 65, giro + s);
			}
			if (T == 20 || T == 85) SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.2f }, t.Center);
			if (T >= 160) Muda(Flutuar);
		}

		private void DoOrbes(Player t) {
			pose = P_Carga;
			Encara(t);
			Voar(t.Center + new Vector2(lado * 420f, -160f), 10f, 14f);
			if (T == 40) {
				SoundEngine.PlaySound(SoundID.Item117, NPC.Center);
				if (Authority) {
					float a = (t.Center - PontaDaLanca()).ToRotation();
					for (int i = -1; i <= 1; i++) Proj<OdinOrbeRunico>(PontaDaLanca(), (a + i * 0.55f).ToRotationVector2() * 5f, 75);
				}
			}
			if (T >= 110) Muda(Flutuar);
		}

		private void DoMorte(Player t) {
			pose = P_Morte;
			NPC.dontTakeDamage = true;
			NPC.rotation = 0;
			Carregando = false;
			if (T == 0) {
				alvoImpacto = OdinArte.Chao(NPC.Center.X, NPC.Center.Y).Y;
				SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -0.6f }, NPC.Center);
				foreach (Projectile p in Main.ActiveProjectiles) if (p.hostile && p.ModProjectile is OdinGolpe) p.Kill();
			}
			// desce devagar até ajoelhar no chão
			float alvoY = alvoImpacto - 48f;
			NPC.velocity = new Vector2(0, MathHelper.Clamp((alvoY - NPC.Center.Y) * 0.08f, -4f, 4f));
			if (!Main.dedServ) {
				Dust d = Dust.NewDustDirect(NPC.position + new Vector2(-30, 20), NPC.width + 60, NPC.height - 20, DustID.IceTorch, 0, -3f, 0, default, 1.8f);
				d.noGravity = true;
				if (T % 20 == 0) Fx.Shake(3f);
			}
			if (T == 150 && !Main.dedServ) {
				for (int i = 0; i < 60; i++) { Dust d = Dust.NewDustPerfect(NPC.Center, DustID.IceTorch, Main.rand.NextVector2Circular(12, 12), 0, default, 2f); d.noGravity = true; }
				Fx.Shake(16f);
			}
			if (T >= 160 && Authority) {
				morteFinal = true;
				NPC.dontTakeDamage = false;
				NPC.life = 0;
				NPC.HitEffect();
				NPC.checkDead();
				NPC.netUpdate = true;
			}
		}

		private void DoFuga() {
			pose = P_Levita;
			NPC.velocity.Y -= 0.4f;
			NPC.alpha = Math.Min(255, NPC.alpha + 6);
			if (NPC.timeLeft > 60) NPC.timeLeft = 60;
			NPC.EncourageDespawn(10);
			if (NPC.alpha >= 255 && Authority) { NPC.active = false; NPC.netUpdate = true; }
		}

		public override bool CheckDead() {
			if (morteFinal) return true;
			if (State != Morte) {
				NPC.life = 1;
				NPC.dontTakeDamage = true;
				Muda(Morte);
				NPC.netUpdate = true;
			}
			return false;
		}

		// ------------------------------------------------------------------ desenho
		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			Pose p = pose;
			Texture2D tex = ModContent.Request<Texture2D>("EcosDoAbismo/Content/NPCs/Bosses/Odin/Odin" + p.Nome).Value;
			Texture2D luz = ModContent.Request<Texture2D>("EcosDoAbismo/Content/NPCs/Bosses/Odin/Odin" + p.Nome + "_Luz").Value;
			SpriteEffects fx = Dir == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
			Vector2 origem = new(Dir == 1 ? p.Fx : tex.Width - p.Fx, p.Fy);
			Vector2 onde = Corpo - screenPos;
			float op = 1f - NPC.alpha / 255f;
			Color cor = Color.Lerp(drawColor, Color.White, 0.35f) * op;

			// rastro nos golpes rápidos
			bool rapido = (State == Estocada && T % 64 >= 30) || (State == Mergulho && NPC.localAI[2] == 0 && T > 50);
			if (rapido) {
				for (int i = NPC.oldPos.Length - 1; i > 0; i--) {
					Vector2 o = NPC.oldPos[i] + NPC.Size / 2f + new Vector2(0, bob) - screenPos;
					spriteBatch.Draw(tex, o, null, new Color(70, 150, 255, 0) * (0.4f * (1f - i / (float)NPC.oldPos.Length) * op), NPC.rotation, origem, 1f, fx, 0f);
				}
			}
			// aviso da estocada: linha na direção do bote
			if (State == Estocada && T % 64 >= 8 && T % 64 < 30) {
				float a = (T % 64 - 8) / 22f;
				OdinArte.Linha(spriteBatch, NPC.Center, NPC.Center + NPC.localAI[1].ToRotationVector2() * 900f, new Color(120, 200, 255, 0) * (0.5f * a), 2f + 6f * a);
			}
			// aura da fase 2 (contorno azul pulsando)
			if (Fase >= 2 || (State == Despertar && T >= 70)) {
				float pul = 0.35f + 0.2f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f);
				for (int i = 0; i < 4; i++) {
					Vector2 o = (MathHelper.PiOver2 * i + Main.GlobalTimeWrappedHourly).ToRotationVector2() * 3f;
					spriteBatch.Draw(tex, onde + o, null, new Color(60, 150, 255, 0) * (pul * op), NPC.rotation, origem, 1f, fx, 0f);
				}
			}
			spriteBatch.Draw(tex, onde, null, cor, NPC.rotation, origem, 1f, fx, 0f);
			float brilho = 0.75f + 0.25f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
			spriteBatch.Draw(luz, onde, null, new Color(brilho, brilho, brilho, 0f) * op, NPC.rotation, origem, 1f, fx, 0f);
			if (NPC.IsABestiaryIconDummy) return false;
			return false;
		}

		public override void BossHeadSpriteEffects(ref SpriteEffects spriteEffects) {
			spriteEffects = Dir == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
		}

		// ------------------------------------------------------------------ loot e morte
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Gungnir>(), ModContent.ItemType<CajadoDosCorvos>()));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BarraRosaFluorescente>(), 1, 12, 20));
			npcLoot.Add(ItemDropRule.Common(ItemID.Ectoplasm, 1, 10, 20));
		}

		public override void BossLoot(ref int potionType) => potionType = ItemID.GreaterHealingPotion;

		public override void OnKill() {
			DownedBossSystem.downedOdin = true;
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.dedServ) return;
			for (int i = 0; i < (NPC.life <= 0 ? 90 : 4); i++)
				Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 3 == 0 ? DustID.IceTorch : DustID.Wraith, hit.HitDirection * 2, -2, 0, i % 3 == 0 ? default : new Color(30, 34, 60), 1.3f);
		}
	}
}
