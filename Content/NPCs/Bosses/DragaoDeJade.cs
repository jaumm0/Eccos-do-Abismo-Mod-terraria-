using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Projectiles.Dragao;
using EcosDoAbismo.Content.Projectiles.Lich;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Dragão de Jade: serpente-dragão oriental (design original) de água e vento, que voa como um chefe-minhoca.
	/// A cabeça é o chefe; corpo, patas e cauda são segmentos que seguem a cabeça e dividem a mesma vida.
	/// A boca fica sempre fechada: os golpes saem da pérola d'água que flutua na frente da cabeça, carregada
	/// pela joia da testa. O corpo é desenhado pela cabeça como uma faixa contínua (Catmull-Rom).
	///
	/// Golpes: investida, jato d'água, bolhas, rajada de lâminas de vento pelo corpo, cerco e onda gigante.
	/// Abaixo de 50%: explode em água e chama o irmão gêmeo, o Dragão Rubro (<see cref="DragaoRubro"/>),
	/// que é o contrário dele em tudo. A partir daí cai chuva de gotas pesadas.
	/// </summary>
	[AutoloadBossHead]
	public class DragaoDeJade : ModNPC
	{
		public const int Segmentos = 20;
		public const float Espaco = 30f;

		protected int State => (int)NPC.ai[0];
		protected int Time => (int)NPC.ai[1];
		public virtual bool Phase2 => NPC.ai[3] != 0;
		protected bool Authority => Main.netMode != NetmodeID.MultiplayerClient;

		protected const int Chase = 0, Dive = 1, Breath = 2, Scales = 3, Coil = 4, Ground = 5, Awaken = 6, Shots = 7, Lances = 8, Espiral = 9;
		private static readonly int[] Phase1Cycle = { Dive, Lances, Shots, Espiral, Breath, Coil };
		private static readonly int[] Phase2Cycle = { Dive, Lances, Ground, Espiral, Scales, Shots, Breath, Coil };

		/// <summary>O irmão de fogo usa as versões de brasa das lanças, orbes e tufões.</summary>
		protected virtual bool Brasa => false;
		private float Br => Brasa ? 1f : 0f;

		// ---------------- o que muda entre os irmãos (o Rubro sobrescreve tudo isto)

		/// <summary>O irmão é o espelho: lados trocados e voltas no sentido contrário.</summary>
		protected virtual float Mirror => 1f;
		protected virtual LichSheet HeadSheet => DragaoSheets.Cabeca;
		protected virtual LichSheet ChargeSheet => DragaoSheets.CabecaCarga;
		protected virtual LichSheet StripSheet => DragaoSheets.Faixa;
		protected virtual LichSheet LegSheet => DragaoSheets.Pata;
		protected virtual LichSheet TipSheet => DragaoSheets.Ponta;
		protected virtual LichSheet PearlSheet => DragaoSheets.PerolaDagua;
		protected virtual string PearlPath => "EcosDoAbismo/Content/Projectiles/Dragao/PerolaDagua";
		protected virtual Vector3 Glow => new Vector3(0.15f, 0.55f, 0.8f);
		protected virtual int DustA => DustID.Water;
		protected virtual int DustB => DustID.GreenTorch;
		protected virtual int BeamType => ModContent.ProjectileType<JatoDagua>();
		protected virtual int BladeType => ModContent.ProjectileType<LaminaDeVento>();
		protected virtual int SegBody => ModContent.NPCType<DragaoDeJadeCorpo>();
		protected virtual int SegLegs => ModContent.NPCType<DragaoDeJadePatas>();
		protected virtual int SegTail => ModContent.NPCType<DragaoDeJadeCauda>();
		public int Blade => BladeType;

		private Asset<Texture2D> chargeTex, faixaTex, pataTex, pontaTex, pearlTex;

		private void LoadArt() {
			if (Main.dedServ || faixaTex != null) return;
			chargeTex = ModContent.Request<Texture2D>(Texture + "_Carga", AssetRequestMode.ImmediateLoad);
			faixaTex = ModContent.Request<Texture2D>(Texture + "Faixa", AssetRequestMode.ImmediateLoad);
			pataTex = ModContent.Request<Texture2D>(Texture + "Pata", AssetRequestMode.ImmediateLoad);
			pontaTex = ModContent.Request<Texture2D>(Texture + "Ponta", AssetRequestMode.ImmediateLoad);
			pearlTex = ModContent.Request<Texture2D>(PearlPath, AssetRequestMode.ImmediateLoad);
		}

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 12;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers() { Scale = 0.8f, PortraitScale = 1f });
		}

		public override void SetDefaults() {
			NPC.width = 64;
			NPC.height = 64;
			NPC.lifeMax = 22000;
			NPC.damage = 70;
			NPC.defense = 22;
			NPC.knockBackResist = 0f;
			NPC.boss = true;
			NPC.npcSlots = 15f;
			NPC.aiStyle = -1;
			NPC.noGravity = NPC.noTileCollide = true;
			NPC.netAlways = true;
			NPC.value = Item.buyPrice(gold: 10);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath10;
			Music = MusicID.Boss3;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			NPC.lifeMax = (int)(NPC.lifeMax * 0.72f * balance * bossAdjustment);
			NPC.damage = (int)(NPC.damage * 0.80f);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
			entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky);
			entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.Bestiary.DragaoDeJade"));
		}

		protected void ChangeState(int state) {
			if (!Authority) return;
			NPC.ai[0] = state;
			NPC.ai[1] = 0;
			NPC.netUpdate = true;
		}

		/// <summary>A joia da testa está carregando um golpe? (a boca nunca abre)</summary>
		public bool Charging => (State == Breath && Time >= 40 && Time < 185) || (State == Awaken && Time < 80) || (State == Shots && Time >= 10 && Time < 110)
			|| (State == Lances && Time % 80 < 30) || (State == Espiral && Time >= 20 && Time < 150) || (State == Dive && Time % DiveCycle >= 40 && Time % DiveCycle < 56);

		/// <summary>A pérola flutua na frente da cabeça, um pouco acima do focinho.</summary>
		public Vector2 PearlPosition {
			get {
				Vector2 fwd = NPC.rotation.ToRotationVector2(), up = (NPC.rotation - MathHelper.PiOver2 * (NPC.spriteDirection < 0 ? -1 : 1)).ToRotationVector2();
				float bob = (float)System.Math.Sin(NPC.localAI[0] * 0.08f) * 4f;
				return NPC.Center + fwd * 74f + up * (14f + bob);
			}
		}

		// ---------------------------------------------------------------- IA

		private void SpawnSegments() {
			int previous = NPC.whoAmI;
			int body = SegBody, legs = SegLegs, tail = SegTail;
			for (int i = 0; i < Segmentos; i++) {
				int type = i == Segmentos - 1 ? tail : (i == 2 || i == 8 || i == 14) ? legs : body;
				int idx = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, previous, NPC.whoAmI, i);
				if (idx >= Main.maxNPCs) break;
				Main.npc[idx].realLife = NPC.whoAmI;
				if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: idx);
				previous = idx;
			}
		}

		public override void AI() {
			if (Authority && NPC.localAI[1] == 0) {
				NPC.localAI[1] = 1;
				SpawnSegments();
				NPC.velocity = new Vector2(0, -8);
				OnSpawned();
			}
			NPC.localAI[0]++;
			NPC.TargetClosest(false);
			Player target = Main.player[NPC.target];
			if (!target.active || target.dead || Vector2.DistanceSquared(target.Center, NPC.Center) > 6000f * 6000f) {
				NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(0, -20), 0.05f);
				NPC.rotation = NPC.velocity.ToRotation();
				NPC.EncourageDespawn(30);
				return;
			}
			NPC.timeLeft = 600;
			NPC.ai[1]++;
			NPC.localAI[2] += NPC.velocity.Length(); // distância percorrida: prende a textura do corpo no lugar
			NPC.dontTakeDamage = State == Awaken;

			if (Authority && !Phase2 && NPC.life < NPC.lifeMax / 2) {
				NPC.ai[3] = 1;
				ChangeState(Awaken);
			}
			if (Phase2) Rain(target);

			switch (State) {
				case Chase: DoChase(target); break;
				case Dive: DoDive(target); break;
				case Breath: DoBreath(target); break;
				case Scales: DoScales(target); break;
				case Coil: DoCoil(target); break;
				case Ground: DoGround(target); break;
				case Shots: DoShots(target); break;
				case Awaken: DoAwaken(target); break;
				case Lances: DoLances(target); break;
				case Espiral: DoEspiral(target); break;
				default: ChangeState(Chase); break;
			}

			if (NPC.velocity.LengthSquared() > 0.01f) NPC.rotation = NPC.velocity.ToRotation();
			NPC.spriteDirection = NPC.velocity.X < 0 ? -1 : 1;

			if (!Main.dedServ) {
				Lighting.AddLight(NPC.Center, Glow * 0.8f);
				Lighting.AddLight(PearlPosition, Glow * (Charging ? 1.6f : 0.9f));
			}
		}

		/// <summary>Vira na direção do alvo com uma curva limitada por tick e ajusta a velocidade aos poucos.</summary>
		protected void Steer(Vector2 goal, float speed, float turn) {
			float cur = NPC.velocity.LengthSquared() > 0.01f ? NPC.velocity.ToRotation() : (goal - NPC.Center).ToRotation();
			float want = (goal - NPC.Center).ToRotation();
			cur += MathHelper.Clamp(MathHelper.WrapAngle(want - cur), -turn, turn);
			float spd = MathHelper.Lerp(NPC.velocity.Length(), speed, 0.035f);
			NPC.velocity = cur.ToRotationVector2() * System.Math.Max(spd, 2f);
		}

		protected virtual void OnSpawned() { }

		protected void Next() {
			if (!Authority) return;
			int[] cycle = Phase2 ? Phase2Cycle : Phase1Cycle;
			int next = cycle[(int)NPC.ai[2] % cycle.Length];
			NPC.ai[2]++;
			ChangeState(next);
		}

		private void DoChase(Player target) {
			Steer(target.Center, Phase2 ? 12.5f : 10.5f, Phase2 ? 0.055f : 0.045f);
			if (Time >= (Phase2 ? 90 : 130)) Next();
		}

		private const int DiveCycle = 100;

		/// <summary>
		/// Investidas (no espírito do Duque): vai para o lado do jogador, PARA, encara e ruge (a joia acende), e só
		/// então dispara reto sem corrigir a mira. Três investidas (quatro na fase 2); depois da última, tufões
		/// nascem do chão perto do jogador.
		/// </summary>
		private void DoDive(Player target) {
			int dives = Phase2 ? 4 : 3, k = Time % DiveCycle;
			if (Time >= dives * DiveCycle) { ChangeState(Chase); return; }
			if (k < 40) {
				float side = NPC.Center.X < target.Center.X ? -1 : 1;
				Steer(target.Center + new Vector2(side * 460, -200 * Mirror), 11f, 0.07f);
			}
			else if (k < 56) {
				// freia e encara o jogador
				NPC.velocity *= 0.86f;
				Vector2 olhar = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = olhar * System.Math.Max(NPC.velocity.Length(), 0.5f);
				if (k == 44 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.3f, Volume = 0.8f }, NPC.Center);
			}
			else if (k == 56) {
				if (Authority) {
					NPC.velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * (Phase2 ? 22f : 19f);
					NPC.netUpdate = true;
				}
				if (!Main.dedServ) { SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.4f }, NPC.Center); Fx.Shake(5f); }
			}
			else if (k > 84) NPC.velocity *= 0.93f;
			// lâminas para os lados no meio da investida
			if (Authority && k == 66) {
				foreach (int side in new[] { -1, 1 }) {
					Vector2 v = (NPC.rotation + side * MathHelper.PiOver2).ToRotationVector2() * 6f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, BladeType, 22, 1f, Main.myPlayer);
				}
			}
			// depois da última investida, os tufões
			if (Authority && Time == dives * DiveCycle - 10) {
				int n = Phase2 ? 2 : 1;
				for (int i = 0; i < n; i++) {
					float off = n == 1 ? Main.rand.NextFloat(-200, 200) : (i == 0 ? -380 : 380);
					Vector2 chao = FindFloor(target.Center.X + off, target.Bottom.Y - 120);
					// o de Jade solta um tornado de vento e um de água (um dos dois na fase 1); o Rubro, de fogo
					float tipo = n == 1 ? Main.rand.Next(2) : i;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), chao, Vector2.Zero, ModContent.ProjectileType<TufaoDoDragao>(), 26, 1f, Main.myPlayer, 0, tipo, Br);
				}
			}
		}

		/// <summary>
		/// Lanças (no espírito da Imperatriz): fileiras de lanças aparecem paradas com um trilho mostrando o caminho e
		/// disparam juntas. Muralha (de um lado da tela, em alturas diferentes), cerco (um anel em volta do jogador) e,
		/// na fase 2, chuva diagonal de cima.
		/// </summary>
		private void DoLances(Player target) {
			float lado = (NPC.ai[2] % 2 == 0 ? 1 : -1) * Mirror;
			Steer(target.Center + new Vector2(-lado * 300, -340), 9f, 0.05f);
			int lanca = ModContent.ProjectileType<LancaDoDragao>(), dano = Phase2 ? 26 : 22;
			if (Authority && Time == 20) {
				for (int i = -4; i <= 4; i++) {
					Vector2 de = target.Center + new Vector2(lado * 900, i * 72);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), de, new Vector2(-lado, 0), lanca, dano, 1f, Main.myPlayer, 50 + System.Math.Abs(i) * 2, 24f, Br);
				}
			}
			if (Authority && Time == 100) {
				int n = Phase2 ? 12 : 10; float giro = Main.rand.NextFloat(MathHelper.TwoPi);
				for (int i = 0; i < n; i++) {
					Vector2 off = (giro + i * MathHelper.TwoPi / n).ToRotationVector2() * 560f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + off, -off.SafeNormalize(Vector2.UnitX), lanca, dano, 1f, Main.myPlayer, 55, 20f, Br);
				}
			}
			if (Authority && Phase2 && Time == 180) {
				for (int i = -6; i <= 6; i++) {
					Vector2 de = target.Center + new Vector2(i * 120 - lado * 260, -620);
					Vector2 dir = new Vector2(lado * 0.42f, 1f).SafeNormalize(Vector2.UnitY);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), de, dir, lanca, dano, 1f, Main.myPlayer, 45 + (i + 6) * 3, 22f, Br);
				}
			}
			if (!Main.dedServ && (Time == 20 || Time == 100 || (Phase2 && Time == 180))) SoundEngine.PlaySound(SoundID.Item29 with { Pitch = Brasa ? -0.5f : 0.1f, Volume = 0.7f }, target.Center);
			if (Time >= (Phase2 ? 250 : 190)) ChangeState(Chase);
		}

		/// <summary>Espiral das Marés (no espírito do arco-íris da Imperatriz): para no alto e a pérola solta braços
		/// de orbes que giram para fora, numa espiral que vai abrindo (3 braços; 4 na fase 2).</summary>
		private void DoEspiral(Player target) {
			Steer(target.Center + new Vector2(0, -320), 5f, 0.05f);
			int bracos = Phase2 ? 4 : 3;
			if (Authority && Time >= 30 && Time <= 150 && Time % 6 == 0) {
				for (int b = 0; b < bracos; b++) {
					float ang = Time * 0.11f * Mirror + b * MathHelper.TwoPi / bracos;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), PearlPosition, ang.ToRotationVector2() * 3.2f, ModContent.ProjectileType<OrbeDoDragao>(),
						Phase2 ? 24 : 20, 1f, Main.myPlayer, 0.011f * Mirror, 0.006f, Br);
				}
			}
			if (!Main.dedServ && Time >= 30 && Time <= 150 && Time % 18 == 0) SoundEngine.PlaySound(SoundID.Item9 with { Pitch = Brasa ? -0.4f : 0.3f, Volume = 0.5f }, PearlPosition);
			if (Time >= 175) ChangeState(Chase);
		}

		/// <summary>Jato: contorna o jogador, desacelera, a joia carrega e a pérola dispara o jato, virando devagar.</summary>
		private void DoBreath(Player target) {
			if (Time < 55) {
				float side = NPC.Center.X < target.Center.X ? -1 : 1;
				Steer(target.Center + new Vector2(side * 420, -160 * Mirror), 12f, 0.07f);
			}
			else {
				Steer(target.Center, 4.5f, Phase2 ? 0.03f : 0.022f);
				if (Time == 55 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.5f }, NPC.Center);
				if (Time == 75 && Authority)
					Projectile.NewProjectile(NPC.GetSource_FromAI(), PearlPosition, Vector2.Zero, BeamType, Phase2 ? 34 : 30, 1f, Main.myPlayer, NPC.whoAmI);
			}
			if (Time >= 195) ChangeState(Chase);
		}

		/// <summary>Os segmentos em ordem, da cabeça para a cauda.</summary>
		protected System.Collections.Generic.List<NPC> Body() {
			var list = new System.Collections.Generic.List<NPC>();
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC n = Main.npc[i];
				if (n.active && n.ModNPC is DragaoDeJadeSegmento && (int)n.ai[1] == NPC.whoAmI) list.Add(n);
			}
			list.Sort((a, b) => a.ai[2].CompareTo(b.ai[2]));
			return list;
		}

		/// <summary>
		/// Rajada de lâminas: dá uma volta larga em torno do jogador e o corpo inteiro dispara lâminas para os
		/// dois lados, numa onda que corre da cabeça até a cauda (duas ondas na fase 2).
		/// </summary>
		private void DoScales(Player target) {
			float ang = (NPC.Center - target.Center).ToRotation() + 0.5f * Mirror;
			Steer(target.Center + ang.ToRotationVector2() * 460f, Phase2 ? 14.5f : 12f, 0.07f);
			if (!Main.dedServ && Time == 28) SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f }, NPC.Center);
			if (Authority) {
				var body = Body();
				int waves = Phase2 ? 2 : 1;
				for (int w = 0; w < waves; w++) {
					int k = Time - (30 + w * 70);
					if (k < 0 || k % 3 != 0 || k / 3 >= body.Count) continue;
					NPC seg = body[k / 3];
					foreach (int side in new[] { -1, 1 }) {
						Vector2 v = (seg.rotation + side * MathHelper.PiOver2).ToRotationVector2() * (Phase2 ? 6.5f : 5.5f);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), seg.Center, v, BladeType, Phase2 ? 24 : 20, 1f, Main.myPlayer);
					}
				}
			}
			if (Time >= (Phase2 ? 190 : 120)) ChangeState(Chase);
		}

		/// <summary>
		/// Cerco: enrola em volta do jogador num anel (o corpo vira uma parede que machuca) e vai apertando;
		/// as patas disparam lâminas para dentro. Para escapar, passe pelo vão perto da cauda.
		/// </summary>
		private void DoCoil(Player target) {
			const int Enter = 45, Hold = 250;
			float r0 = 470f, r1 = Phase2 ? 250f : 320f;
			float r = Time < Enter ? r0 : MathHelper.Lerp(r0, r1, MathHelper.Clamp((Time - Enter) / (float)Hold, 0f, 1f));
			// gira no sentido em que já está indo
			float now = (NPC.Center - target.Center).ToRotation();
			float dirSign = System.Math.Sign(Vector2.Dot(NPC.velocity, (now + MathHelper.PiOver2).ToRotationVector2()));
			if (dirSign == 0) dirSign = Mirror;
			Vector2 goal = target.Center + (now + dirSign * 0.35f).ToRotationVector2() * r;
			Steer(goal, Phase2 ? 17f : 15f, 0.12f);
			if (Authority && Time > Enter && Time % (Phase2 ? 35 : 50) == 0) {
				foreach (NPC seg in Body()) {
					if (seg.ModNPC is not DragaoDeJadePatas) continue;
					Vector2 v = (target.Center - seg.Center).SafeNormalize(Vector2.UnitY) * 7f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), seg.Center, v, BladeType, 22, 1f, Main.myPlayer);
				}
			}
			if (!Main.dedServ && Time == Enter) SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.2f, Volume = 0.7f }, NPC.Center);
			if (Time >= Enter + Hold) ChangeState(Chase);
		}

		/// <summary>Bolhas: a pérola cospe bolhas que vão atrás do jogador devagar e estouram.</summary>
		protected virtual void DoShots(Player target) {
			float side = NPC.Center.X < target.Center.X ? -1 : 1;
			Steer(target.Center + new Vector2(side * 380, -260 * Mirror), 9f, 0.05f);
			int every = Phase2 ? 14 : 20;
			if (Authority && Time >= 25 && Time <= 105 && Time % every == 0) {
				Vector2 v = (target.Center - PearlPosition).SafeNormalize(Vector2.UnitY).RotatedByRandom(0.5f) * 4f;
				Projectile.NewProjectile(NPC.GetSource_FromAI(), PearlPosition, v, ModContent.ProjectileType<Bolha>(), Phase2 ? 26 : 22, 1f, Main.myPlayer, NPC.target);
			}
			if (!Main.dedServ && Time >= 25 && Time <= 105 && Time % every == 0) SoundEngine.PlaySound(SoundID.Item85 with { Pitch = -0.2f }, PearlPosition);
			if (Time >= 130) ChangeState(Chase);
		}

		/// <summary>Onda gigante (fase 2): duas ondas nascem no chão dos lados e rolam até o jogador.</summary>
		protected virtual void DoGround(Player target) {
			Steer(target.Center + new Vector2(0, -420), 11f, 0.05f);
			if (Time == 20 && Authority) {
				foreach (int side in new[] { -1, 1 }) {
					Vector2 floor = FindFloor(target.Center.X + side * 1000f, target.Bottom.Y - 200);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), floor, Vector2.Zero, ModContent.ProjectileType<OndaGigante>(), 32, 3f, Main.myPlayer, -side);
				}
			}
			if (!Main.dedServ && Time == 20) SoundEngine.PlaySound(SoundID.Splash with { Pitch = -0.7f, Volume = 1.3f }, target.Center);
			if (Time >= 170) ChangeState(Chase);
		}

		/// <summary>Chuva da fase 2: gotas pesadas caem perto do jogador de tempos em tempos.</summary>
		protected virtual void Rain(Player target) {
			if (!Authority || State == Awaken || NPC.localAI[0] % 24 != 0) return;
			Vector2 at = target.Center + new Vector2(Main.rand.NextFloat(-700, 700), -620);
			Projectile.NewProjectile(NPC.GetSource_FromAI(), at, new Vector2(0, 4), ModContent.ProjectileType<GotaPesada>(), 20, 1f, Main.myPlayer);
		}

		/// <summary>
		/// Fase 2: invulnerável, a joia carrega, a pérola explode em água e o irmão chega numa explosão de fogo
		/// do outro lado do jogador.
		/// </summary>
		private void DoAwaken(Player target) {
			Steer(target.Center + new Vector2(-300, -350), 6f, 0.05f);
			if (Time == 20 && !Main.dedServ) { SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.6f, Volume = 1.2f }, NPC.Center); Fx.Shake(10f); }
			if (Time == 60 && Authority)
				Projectile.NewProjectile(NPC.GetSource_FromAI(), PearlPosition, Vector2.Zero, ModContent.ProjectileType<ExplosaoDagua>(), 30, 6f, Main.myPlayer);
			if (Time == 80 && Authority && !NPC.AnyNPCs(ModContent.NPCType<DragaoRubro>())) {
				Vector2 at = target.Center + new Vector2(520, -300);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<ExplosaoDeFogo>(), 0, 0f, Main.myPlayer);
				int idx = NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, ModContent.NPCType<DragaoRubro>(), 0, 0, 0, 3, 0, NPC.target);
				if (idx < Main.maxNPCs && Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: idx);
			}
			if (Time == 82 && Main.netMode != NetmodeID.Server)
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.DragaoRubroChega"), new Color(255, 120, 60));
			if (Time >= 130) ChangeState(Chase);
		}

		public static Vector2 FindFloor(float worldX, float feetY) {
			int x = Utils.Clamp((int)(worldX / 16), 10, Main.maxTilesX - 11);
			int y = Utils.Clamp((int)(feetY / 16) - 4, 10, Main.maxTilesY - 90);
			for (int step = 0; step < 80; step++) {
				Tile tile = Main.tile[x, y + step];
				if (tile.HasTile && !tile.IsActuated && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]))
					return new Vector2(x * 16 + 8, (y + step) * 16);
			}
			return new Vector2(x * 16 + 8, feetY + 80);
		}

		// ---------------------------------------------------------------- desenho

		public override void FindFrame(int frameHeight) {
			LichSheet s = HeadSheet;
			NPC.frame = s.Source(s.FrameAt(NPC.localAI[0]));
		}

		private static Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t) {
			float t2 = t * t, t3 = t2 * t;
			return 0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			LoadArt();
			bool dummy = NPC.IsABestiaryIconDummy;
			bool left = NPC.spriteDirection < 0 && !dummy;
			SpriteEffects flip = left ? SpriteEffects.FlipVertically : SpriteEffects.None;
			if (!dummy) DrawBody(spriteBatch, screenPos, left, flip);

			bool charge = Charging && !dummy;
			LichSheet s = charge ? ChargeSheet : HeadSheet;
			Texture2D tex = charge ? chargeTex.Value : TextureAssets.Npc[Type].Value;
			Vector2 origin = left ? new Vector2(s.PivotX, s.FH - s.PivotY) : s.Pivot;
			Color c = Color.Lerp(drawColor, Color.White, 0.35f) * NPC.Opacity;
			if (State == Awaken && Time % 8 < 4) c = Color.Lerp(c, Color.White, 0.5f);
			spriteBatch.Draw(tex, NPC.Center - screenPos, s.Source(s.FrameAt(NPC.localAI[0])), c, dummy ? 0f : NPC.rotation, origin, 1f, flip, 0f);

			// a pérola, flutuando na frente da cabeça; cresce quando carrega
			if (!dummy) {
				LichSheet ps = PearlSheet;
				float sc = charge ? 1.25f + 0.1f * (float)System.Math.Sin(NPC.localAI[0] * 0.4f) : 1f;
				spriteBatch.Draw(pearlTex.Value, PearlPosition - screenPos, ps.Source(ps.FrameAt(NPC.localAI[0])), Color.White * NPC.Opacity, 0f, ps.Pivot, sc, SpriteEffects.None, 0f);
			}
			return false;
		}

		/// <summary>
		/// Desenha o corpo como uma faixa contínua: uma curva Catmull-Rom passa pelo pescoço e por todos os
		/// segmentos, e a textura de escamas é aplicada em fatias finas giradas pela tangente. A textura fica presa
		/// ao corpo (desloca com a distância percorrida), afina no fim e termina na ponta da cauda.
		/// </summary>
		private void DrawBody(SpriteBatch sb, Vector2 screenPos, bool left, SpriteEffects flip) {
			var body = Body();
			if (body.Count < 2) return;
			var ctrl = new System.Collections.Generic.List<Vector2> { NPC.Center + NPC.rotation.ToRotationVector2() * 8f, NPC.Center - NPC.rotation.ToRotationVector2() * 26f };
			foreach (NPC n in body) ctrl.Add(n.Center);
			// amostra a curva
			var pts = new System.Collections.Generic.List<Vector2>();
			for (int i = 1; i < ctrl.Count - 1; i++) {
				Vector2 p0 = ctrl[i - 1], p1 = ctrl[i], p2 = ctrl[i + 1], p3 = i + 2 < ctrl.Count ? ctrl[i + 2] : ctrl[i + 1] * 2 - ctrl[i];
				for (int k = 0; k < 8; k++) pts.Add(CatmullRom(p0, p1, p2, p3, k / 8f));
			}
			pts.Add(ctrl[ctrl.Count - 1]);
			float total = 0f;
			for (int i = 1; i < pts.Count; i++) total += Vector2.Distance(pts[i - 1], pts[i]);

			Texture2D faixa = faixaTex.Value;
			LichSheet fs = StripSheet;
			Rectangle frame = fs.Source(fs.FrameAt(NPC.localAI[0]));
			float originY = left ? fs.FH - fs.PivotY : fs.PivotY;
			const float Step = 2f;
			// percorre da cauda para a cabeça, para a parte da frente ficar por cima
			float sAt = total;
			var slices = new System.Collections.Generic.List<(Vector2 pos, float rot, float s)>();
			float acc = 0f, next = 0f;
			for (int i = 1; i < pts.Count; i++) {
				Vector2 a = pts[i - 1], b = pts[i];
				float len = Vector2.Distance(a, b);
				if (len < 0.001f) continue;
				float rot = (a - b).ToRotation(); // aponta para a frente (para a cabeça)
				while (next <= acc + len) {
					slices.Add((Vector2.Lerp(a, b, (next - acc) / len), rot, next));
					next += Step;
				}
				acc += len;
			}
			for (int i = slices.Count - 1; i >= 0; i--) {
				var (pos, rot, sv) = slices[i];
				float tEnd = sv / total;
				float thick = tEnd > 0.72f ? MathHelper.Lerp(1f, 0.32f, (tEnd - 0.72f) / 0.28f) : 1f;
				int col = (int)(((sv - NPC.localAI[2]) % fs.FW + fs.FW) % fs.FW);
				var src = new Rectangle(frame.X + col, frame.Y, System.Math.Min(3, fs.FW - col), frame.Height);
				Color lc = Color.Lerp(Lighting.GetColor((int)(pos.X / 16f), (int)(pos.Y / 16f)), Color.White, 0.25f) * NPC.Opacity;
				sb.Draw(faixa, pos - screenPos, src, lc, rot, new Vector2(1.5f, originY), new Vector2(1f, thick), flip, 0f);
			}
			// a ponta da cauda, no fim da curva
			{
				Vector2 end = pts[pts.Count - 1], before = pts[System.Math.Max(0, pts.Count - 4)];
				LichSheet ps = TipSheet;
				Vector2 o = left ? new Vector2(ps.PivotX, ps.FH - ps.PivotY) : ps.Pivot;
				Color lc = Color.Lerp(Lighting.GetColor((int)(end.X / 16f), (int)(end.Y / 16f)), Color.White, 0.4f) * NPC.Opacity;
				sb.Draw(pontaTex.Value, end - screenPos, ps.Source(ps.FrameAt(NPC.localAI[0])), lc, (before - end).ToRotation(), o, 0.9f, flip, 0f);
			}
			// as patas, presas embaixo dos segmentos com pata
			LichSheet pa = LegSheet;
			Vector2 po = left ? new Vector2(pa.PivotX, pa.FH - pa.PivotY) : pa.Pivot;
			foreach (NPC n in body) {
				if (n.ModNPC is not DragaoDeJadePatas) continue;
				Vector2 down = (n.rotation + (left ? -1 : 1) * MathHelper.PiOver2).ToRotationVector2();
				Color lc = Color.Lerp(Lighting.GetColor((int)(n.Center.X / 16f), (int)(n.Center.Y / 16f)), Color.White, 0.25f) * NPC.Opacity;
				sb.Draw(pataTex.Value, n.Center + down * 10f - screenPos, pa.Source(pa.FrameAt(NPC.localAI[0] + n.ai[2] * 3)), lc, n.rotation, po, 1f, flip, 0f);
			}
		}

		// ---------------------------------------------------------------- morte e loot

		/// <summary>O outro irmão (para o loot sair só quando os dois caem).</summary>
		protected virtual int Twin => ModContent.NPCType<DragaoRubro>();

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			var last = new UltimoGemeo(Twin);
			npcLoot.Add(ItemDropRule.ByCondition(last, ItemID.Emerald, 1, 10, 20));
			npcLoot.Add(ItemDropRule.ByCondition(last, ItemID.Ruby, 1, 6, 12));
			npcLoot.Add(ItemDropRule.ByCondition(last, ItemID.Feather, 1, 10, 20));
			npcLoot.Add(ItemDropRule.ByCondition(last, ItemID.GreaterHealingPotion, 1, 5, 10));
		}

		public override void BossLoot(ref int potionType) => potionType = ItemID.None;

		protected virtual void DeathFx() {
			Vector2 floor = FindFloor(NPC.Center.X, NPC.Center.Y);
			if (floor.Y - NPC.Center.Y > 900) floor = NPC.Center + new Vector2(0, 300);
			Projectile.NewProjectile(NPC.GetSource_Death(), floor, Vector2.Zero, ModContent.ProjectileType<GeiserDoDragao>(), 0, 0, Main.myPlayer);
			var body = Body();
			for (int i = 0; i < body.Count; i += 3)
				Projectile.NewProjectile(NPC.GetSource_Death(), body[i].Center, Vector2.Zero, ModContent.ProjectileType<Respingo>(), 0, 0, Main.myPlayer);
		}

		public override void OnKill() {
			if (!Authority) return;
			DeathFx();
			if (!NPC.AnyNPCs(Twin)) {
				DownedBossSystem.downedDragaoDeJade = true;
				if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.dedServ) return;
			for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
				Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 3 == 0 ? DustA : DustB, hit.HitDirection * 2, -2);
		}
	}

	/// <summary>Condição de loot: o outro gêmeo já caiu (ou nunca apareceu).</summary>
	public class UltimoGemeo : IItemDropRuleCondition
	{
		private readonly int twin;
		public UltimoGemeo(int twin) => this.twin = twin;
		public bool CanDrop(DropAttemptInfo info) => !NPC.AnyNPCs(twin);
		public bool CanShowItemDropInUI() => true;
		public string GetConditionDescription() => Language.GetTextValue("Mods.EcosDoAbismo.Misc.UltimoGemeo");
	}

	/// <summary>
	/// Segmento do Dragão de Jade: segue o segmento da frente a uma distância fixa, gira pela direção e divide a
	/// vida com a cabeça. ai[0] = segmento da frente; ai[1] = cabeça; ai[2] = posição no corpo.
	/// </summary>
	public abstract class DragaoDeJadeSegmento : ModNPC
	{
		protected abstract LichSheet Sheet { get; }

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 12;
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true });
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
		}

		public override void SetDefaults() {
			NPC.width = 44;
			NPC.height = 44;
			NPC.lifeMax = 22000;
			NPC.damage = 50;
			NPC.defense = 30;
			NPC.knockBackResist = 0f;
			NPC.aiStyle = -1;
			NPC.noGravity = NPC.noTileCollide = true;
			NPC.netAlways = true;
			NPC.dontCountMe = true;
			NPC.npcSlots = 0f;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = null;
		}

		public override bool CheckActive() => false;

		public override void AI() {
			NPC ahead = Main.npc[(int)NPC.ai[0]], head = Main.npc[(int)NPC.ai[1]];
			if (!ahead.active || !head.active || head.ModNPC is not DragaoDeJade) {
				NPC.active = false;
				if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
				return;
			}
			NPC.realLife = head.whoAmI;
			NPC.localAI[0]++;
			Vector2 d = ahead.Center - NPC.Center;
			if (d.LengthSquared() < 0.01f) d = -ahead.rotation.ToRotationVector2();
			NPC.rotation = d.ToRotation();
			NPC.Center = ahead.Center - d.SafeNormalize(Vector2.UnitX) * DragaoDeJade.Espaco;
			NPC.Opacity = head.Opacity;
			NPC.velocity = Vector2.Zero;
			NPC.spriteDirection = d.X < 0 ? -1 : 1;
			NPC.dontTakeDamage = head.dontTakeDamage;
			NPC.target = head.target;
			OnFollow(head);
		}

		protected virtual void OnFollow(NPC head) { }

		public override void FindFrame(int frameHeight) {
			LichSheet s = Sheet;
			NPC.frame = s.Source(s.FrameAt(NPC.localAI[0] + NPC.ai[2] * 3));
		}

		// a cabeça desenha o corpo inteiro como uma faixa contínua; o segmento só aparece no bestiário
		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (!NPC.IsABestiaryIconDummy) return false;
			LichSheet s = Sheet;
			bool left = NPC.spriteDirection < 0;
			Vector2 origin = left ? new Vector2(s.PivotX, s.FH - s.PivotY) : s.Pivot;
			Color c = Color.Lerp(drawColor, Color.White, 0.25f) * NPC.Opacity;
			spriteBatch.Draw(TextureAssets.Npc[Type].Value, NPC.Center - screenPos, s.Source(s.FrameAt(NPC.localAI[0] + NPC.ai[2] * 3)), c, NPC.rotation, origin, 1f,
				left ? SpriteEffects.FlipVertically : SpriteEffects.None, 0f);
			return false;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.dedServ) return;
			int dust = Main.npc[(int)NPC.ai[1]].ModNPC is DragaoRubro ? DustID.Torch : DustID.Water;
			for (int i = 0; i < 3; i++) Dust.NewDust(NPC.position, NPC.width, NPC.height, dust, hit.HitDirection * 2, -2);
		}
	}

	public class DragaoDeJadeCorpo : DragaoDeJadeSegmento
	{
		protected override LichSheet Sheet => DragaoSheets.Corpo;
	}

	public class DragaoDeJadeCauda : DragaoDeJadeSegmento
	{
		protected override LichSheet Sheet => DragaoSheets.Cauda;
	}

	/// <summary>Segmento com pata: na fase 2 dispara lâminas de vez em quando.</summary>
	public class DragaoDeJadePatas : DragaoDeJadeSegmento
	{
		protected override LichSheet Sheet => DragaoSheets.Patas;

		protected override void OnFollow(NPC head) {
			if (Main.netMode == NetmodeID.MultiplayerClient || head.ModNPC is not DragaoDeJade dragon || !dragon.Phase2) return;
			if ((NPC.localAI[0] + NPC.ai[2] * 17) % 100 != 0) return;
			Player target = Main.player[head.target];
			if (!target.active || target.dead) return;
			Vector2 v = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 8f;
			Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, dragon.Blade, 22, 1f, Main.myPlayer);
		}
	}
}
