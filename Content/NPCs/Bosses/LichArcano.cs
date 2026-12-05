using EcosDoAbismo.Common.Effects;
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
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Lich Arcano: uma caveira coroada em chamas azuis, num manto espectral, com duas mãos
	/// esqueléticas segurando esferas. Toda a arte vem do pixelfx (ver LichSheets).
	///
	/// Fase 1: mísseis teleguiados, chuva de estrelas, mãos sombrias do chão.
	/// Abaixo de 50%: explosão de runas (pausa sem dano) e a fase 2 acrescenta o raio arcano
	/// (3 raios seguidos, cada um com aviso no chão) e o portal que solta Caveiras Arcanas.
	/// </summary>
	[AutoloadBossHead]
	public class LichArcano : ModNPC
	{
		// ai: estado, relógio do estado, contador da sequência de ataques, fase 2 despertada.
		private int State => (int)NPC.ai[0];
		private int Time => (int)NPC.ai[1];
		private bool Phase2 => NPC.ai[3] != 0;
		private bool Authority => Main.netMode != NetmodeID.MultiplayerClient;

		private const int Idle = 0, Missiles = 1, StarFall = 2, Grasp = 3, Awaken = 4, Lightning = 5, Summon = 6, Dash = 7, Almas = 8;
		private static readonly int[] Phase1Cycle = { Missiles, Dash, StarFall, Almas, Grasp, Lightning };
		private static readonly int[] Phase2Cycle = { Missiles, Dash, Almas, Lightning, StarFall, Summon, Dash, Grasp, Almas, Lightning };

		private static Asset<Texture2D> castTexture, slamTexture, idle2Texture, cast2Texture, slam2Texture;

		public override void Load() {
			if (Main.dedServ) return;
			castTexture = ModContent.Request<Texture2D>(Texture + "_Cast");
			slamTexture = ModContent.Request<Texture2D>(Texture + "_Slam");
			// segunda forma (Lich Desperto), desenhada no pixelfx: critters/arcane-lich-2
			idle2Texture = ModContent.Request<Texture2D>(Texture + "2");
			cast2Texture = ModContent.Request<Texture2D>(Texture + "2_Cast");
			slam2Texture = ModContent.Request<Texture2D>(Texture + "2_Slam");
		}

		public override void Unload() {
			castTexture = slamTexture = idle2Texture = cast2Texture = slam2Texture = null;
		}

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 2; // a folha parada tem 2 linhas de quadros (FindFrame escolhe a coluna)
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.TrailCacheLength[Type] = 8;
			NPCID.Sets.TrailingMode[Type] = 1;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers() { Scale = 0.5f, PortraitScale = 0.6f, PortraitPositionYOverride = 10f });
		}

		public override void SetDefaults() {
			NPC.width = 100;
			NPC.height = 150;
			NPC.lifeMax = 9000;
			NPC.damage = 36;
			NPC.defense = 16;
			NPC.knockBackResist = 0f;
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			NPC.noGravity = NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 5);
			NPC.HitSound = SoundID.NPCHit2;
			NPC.DeathSound = SoundID.NPCDeath52;
			Music = MusicID.Boss2;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			NPC.lifeMax = (int)(NPC.lifeMax * 0.72f * balance * bossAdjustment);
			NPC.damage = (int)(NPC.damage * 0.80f);
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
			entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
			entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.Bestiary.LichArcano"));
		}

		private void ChangeState(int state) {
			if (!Authority) return;
			NPC.ai[0] = state;
			NPC.ai[1] = 0;
			NPC.netUpdate = true;
		}

		// ---------------------------------------------------------------- pose e mãos

		private enum Pose { Idle, Cast, Slam }

		private Pose CurrentPose => State switch {
			Missiles or StarFall or Lightning or Awaken or Almas => Pose.Cast,
			Dash when Time % DashCycle < DashWindup => Pose.Cast,
			Grasp or Summon => Pose.Slam,
			_ => Pose.Idle,
		};

		/// <summary>Onde está a esfera da mão <paramref name="side"/> (-1 esquerda, 1 direita) no mundo.</summary>
		private Vector2 OrbPosition(int side) => NPC.Center + CurrentPose switch {
			Pose.Cast => new Vector2(side * 96, -42),
			Pose.Slam => new Vector2(side * 68, 62),
			_ => new Vector2(side * 80, 18),
		};

		// ---------------------------------------------------------------- IA

		public override void AI() {
			NPC.localAI[0]++; // relógio da animação
			NPC.TargetClosest(false);
			Player target = Main.player[NPC.target];
			if (!target.active || target.dead || Vector2.DistanceSquared(target.Center, NPC.Center) > 4000f * 4000f) {
				NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(0, -12), 0.05f);
				NPC.EncourageDespawn(60);
				return;
			}
			NPC.timeLeft = 600;
			NPC.ai[1]++;
			NPC.dontTakeDamage = State == Awaken;

			if (Authority && !Phase2 && NPC.life < NPC.lifeMax / 2) {
				NPC.ai[3] = 1;
				ChangeState(Awaken);
			}

			switch (State) {
				case Idle: DoIdle(target); break;
				case Missiles: DoMissiles(target); break;
				case StarFall: DoStarFall(target); break;
				case Grasp: DoGrasp(target); break;
				case Awaken: DoAwaken(); break;
				case Almas: DoAlmas(target); break;
				case Lightning: DoLightning(target); break;
				case Summon: DoSummon(target); break;
				case Dash: DoDash(target); break;
				default: ChangeState(Idle); break;
			}

			if (!Main.dedServ) {
				if (Phase2) Lighting.AddLight(NPC.Center, 0.7f, 0.3f, 1.2f); else Lighting.AddLight(NPC.Center, 0.2f, 0.5f, 1.0f);
				Lighting.AddLight(OrbPosition(-1), 0.1f, 0.3f, 0.8f);
				Lighting.AddLight(OrbPosition(1), 0.1f, 0.3f, 0.8f);
				if (Main.rand.NextBool(Phase2 ? 2 : 4)) {
					Dust d = Dust.NewDustDirect(NPC.position + new Vector2(10, NPC.height * 0.6f), NPC.width - 20, NPC.height / 3, DustID.IceTorch, 0, 1.2f, 100);
					d.noGravity = true;
				}
			}
		}

		/// <summary>Flutua acima e ao lado do jogador, no lado em que já está.</summary>
		private void Hover(Player target, float speed, float inertia) {
			float side = NPC.Center.X < target.Center.X ? -1 : 1;
			Vector2 goal = target.Center + new Vector2(side * 280, -220);
			// fugir não adianta: longe do jogador ele acelera muito
			if (Vector2.DistanceSquared(goal, NPC.Center) > 1100f * 1100f) speed *= 2.5f;
			Vector2 desired = (goal - NPC.Center).SafeNormalize(Vector2.Zero) * speed;
			if (Vector2.DistanceSquared(goal, NPC.Center) < 60 * 60) desired *= 0.3f;
			NPC.velocity = (NPC.velocity * (inertia - 1) + desired) / inertia;
		}

		private void DoIdle(Player target) {
			Hover(target, Phase2 ? 10f : 7.5f, 16f);
			// fase 2: mesmo "descansando" ele solta um anel de mísseis lentos
			if (Phase2 && Time == 12 && Authority) {
				for (int i = 0; i < 10; i++) {
					Vector2 v = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 10f + Main.rand.NextFloat(0.3f)) * 4.5f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, ModContent.ProjectileType<MisselArcano>(), 22, 1f, Main.myPlayer, NPC.target, 1f);
				}
			}
			if (Time >= (Phase2 ? 30 : 50) && Authority) {
				int[] cycle = Phase2 ? Phase2Cycle : Phase1Cycle;
				int next = cycle[(int)NPC.ai[2] % cycle.Length];
				NPC.ai[2]++;
				ChangeState(next);
			}
		}

		/// <summary>Almas Necróticas: ergue as mãos e solta uma alma verde com caveirinhas girando (duas na fase 2),
		/// que flutuam devagar atrás do jogador.</summary>
		private void DoAlmas(Player target) {
			Hover(target, Phase2 ? 7f : 5.5f, 16f);
			if (Time == 28) {
				if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.5f, Volume = 1f }, NPC.Center);
				if (Authority) {
					int n = Phase2 ? 2 : 1;
					for (int i = 0; i < n; i++) {
						Vector2 at = NPC.Center + new Vector2(n == 1 ? 0 : (i == 0 ? -150 : 150), -50);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<AlmaNecrotica>(), Phase2 ? 28 : 24, 0f, Main.myPlayer, NPC.target);
					}
				}
			}
			if (Time >= 95) ChangeState(Idle);
		}

		private void DoMissiles(Player target) {
			Hover(target, 3.5f, 26f);
			// as esferas incham por 30 ticks (pose de conjuração) antes do primeiro disparo
			int shots = Phase2 ? 8 : 5;
			if (Authority && Time >= 30 && Time < 30 + shots * 12 && (Time - 30) % 12 == 0) {
				int side = (Time - 30) / 12 % 2 == 0 ? 1 : -1;
				Vector2 from = OrbPosition(side);
				Vector2 v = (target.Center - from).SafeNormalize(Vector2.UnitX).RotatedBy(side * -0.6f) * 8.5f;
				Projectile.NewProjectile(NPC.GetSource_FromAI(), from, v, ModContent.ProjectileType<MisselArcano>(), Phase2 ? 26 : 22, 1f, Main.myPlayer, NPC.target);
			}
			if (Time >= 30 + shots * 12 + 30) ChangeState(Idle);
		}

		private void DoStarFall(Player target) {
			Hover(target, 2f, 30f);
			if ((Time == 30 || (Phase2 && Time == 75)) && Authority) {
				int count = Phase2 ? 13 : 9;
				for (int i = 0; i < count; i++) {
					float x = target.Center.X + Main.rand.NextFloat(-440f, 440f);
					float y = target.Center.Y - 640f - Main.rand.NextFloat(0f, 260f); // alturas diferentes = quedas escalonadas
					Vector2 v = new Vector2((target.Center.X - x) * 0.006f, 4f);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(x, y), v, ModContent.ProjectileType<EstrelaArcana>(), Phase2 ? 26 : 22, 1f, Main.myPlayer, 0, target.Bottom.Y);
				}
			}
			if (!Main.dedServ && Time == 30) SoundEngine.PlaySound(SoundID.Item9, NPC.Center);
			if (Time >= (Phase2 ? 130 : 105)) ChangeState(Idle);
		}

		private void DoGrasp(Player target) {
			NPC.velocity *= 0.9f;
			if (Time == 26) {
				if (!Main.dedServ) { SoundEngine.PlaySound(SoundID.Item104, NPC.Center); Fx.Shake(4f); }
				if (Authority) {
					float[] offsets = Phase2 ? new[] { -340f, -170f, 0f, 170f, 340f } : new[] { -170f, 0f, 170f };
					foreach (float dx in offsets) {
						Vector2 floor = FindFloor(target.Center.X + dx, target.Bottom.Y);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), floor, Vector2.Zero, ModContent.ProjectileType<MaosSombrias>(), Phase2 ? 30 : 26, 2f, Main.myPlayer);
					}
				}
			}
			if (Time >= 140) ChangeState(Idle);
		}

		private void DoAwaken() {
			// pausa sem dano para o jogador reconhecer a fase 2
			NPC.velocity *= 0.9f;
			if (Time == 1 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
			if (Time == 30) {
				if (!Main.dedServ) { Fx.Shake(9f); SoundEngine.PlaySound(SoundID.Item119, NPC.Center); }
				if (Authority)
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<ExplosaoRunica>(), 0, 0, Main.myPlayer);
			}
			if (Time >= 110) ChangeState(Idle);
		}

		private void DoLightning(Player target) {
			Hover(target, 2f, 30f);
			// três raios, cada um mirando onde o jogador vai estar; o selo no chão avisa 0,76 s antes
			int strikes = Phase2 ? 4 : 2, gap = Phase2 ? 28 : 40;
			if (Authority && Time >= 20 && Time < 20 + strikes * gap && (Time - 20) % gap == 0) {
				Vector2 floor = FindFloor(target.Center.X + target.velocity.X * 30f, target.Bottom.Y);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), floor, Vector2.Zero, ModContent.ProjectileType<RaioArcano>(), 32, 3f, Main.myPlayer);
			}
			if (Time >= 20 + strikes * gap + 70) ChangeState(Idle);
		}

		private void DoSummon(Player target) {
			NPC.velocity *= 0.9f;
			if (Time == 30 && Authority && NPC.CountNPCS(ModContent.NPCType<CaveiraArcana>()) < PortalArcano.MaxCaveiras) {
				// o portal abre no chão entre o Lich e o jogador
				Vector2 floor = FindFloor(MathHelper.Lerp(target.Center.X, NPC.Center.X, 0.45f), target.Bottom.Y);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), floor, Vector2.Zero, ModContent.ProjectileType<PortalArcano>(), 0, 0, Main.myPlayer);
			}
			if (Time >= 130) ChangeState(Idle);
		}

		private const int DashWindup = 34, DashCycle = 64;

		/// <summary>
		/// Investida espectral: recua brilhando (aviso de 34 ticks com uma linha mirando), dispara em linha reta
		/// atravessando o jogador e deixa um rastro de imagens. 2 investidas (3 na fase 2).
		/// </summary>
		private void DoDash(Player target) {
			int dashes = Phase2 ? 3 : 2, k = Time % DashCycle;
			if (Time >= dashes * DashCycle) { ChangeState(Idle); return; }
			if (k < DashWindup) {
				// recua um pouco, mirando
				Vector2 away = (NPC.Center - target.Center).SafeNormalize(Vector2.UnitY);
				NPC.velocity = Vector2.Lerp(NPC.velocity, away * 3f, 0.12f);
				if (k == 1 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.4f }, NPC.Center);
			}
			else if (k == DashWindup) {
				if (Authority) {
					Vector2 aim = target.Center + target.velocity * 10f - NPC.Center;
					NPC.velocity = aim.SafeNormalize(Vector2.UnitX) * (Phase2 ? 24f : 20f);
					NPC.netUpdate = true;
				}
				if (!Main.dedServ) { SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.5f, Volume = 0.6f }, NPC.Center); Fx.Shake(5f); }
			}
			else if (k > DashWindup + 22) {
				NPC.velocity *= 0.9f;
			}
		}

		private bool Dashing => State == Dash && Time % DashCycle > DashWindup && Time % DashCycle <= DashWindup + 22;

		private static Vector2 FindFloor(float worldX, float feetY) {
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
			// usado pelo bestiário; o desenho em jogo é feito em PreDraw
			LichSheet s = LichSheets.Idle;
			NPC.frame = s.Source(s.FrameAt(NPC.localAI[0]));
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			Pose pose = NPC.IsABestiaryIconDummy ? Pose.Idle : CurrentPose;
			// segunda forma: na fase 2; durante o despertar ele pisca entre as duas formas, cada vez mais na nova
			bool forma2 = Phase2 && !NPC.IsABestiaryIconDummy && !(State == Awaken && Time < 70 && Time % (Time < 35 ? 10 : 6) < (Time < 35 ? 6 : 2));
			LichSheet s = forma2
				? (pose == Pose.Cast ? LichSheets.Cast2 : pose == Pose.Slam ? LichSheets.Slam2 : LichSheets.Idle2)
				: (pose == Pose.Cast ? LichSheets.Cast : pose == Pose.Slam ? LichSheets.Slam : LichSheets.Idle);
			Texture2D tex = forma2
				? (pose == Pose.Cast ? cast2Texture.Value : pose == Pose.Slam ? slam2Texture.Value : idle2Texture.Value)
				: (pose == Pose.Cast ? castTexture.Value : pose == Pose.Slam ? slamTexture.Value : TextureAssets.Npc[Type].Value);
			Color tom = forma2 ? new Color(190, 110, 255, 0) : new Color(80, 150, 255, 0);
			Rectangle src = s.Source(s.FrameAt(NPC.localAI[0]));
			Vector2 pos = NPC.Center - screenPos;
			// as chamas e esferas brilham sozinhas: pouco afetado pela luz do mundo
			Color body = Color.Lerp(drawColor, Color.White, 0.75f);
			if (State == Awaken && Time % 8 < 4) body = Color.Lerp(body, new Color(220, 180, 255), 0.6f);
			if (Dashing) // rastro de imagens fantasma
				for (int i = NPC.oldPos.Length - 1; i > 0; i--) {
					Vector2 p = NPC.oldPos[i] + NPC.Size / 2f - screenPos;
					spriteBatch.Draw(tex, p, src, tom * (0.5f * (1f - i / (float)NPC.oldPos.Length)), 0f, s.Pivot, 1f, SpriteEffects.None, 0f);
				}
			if (State == Dash && Time % DashCycle < DashWindup && !NPC.IsABestiaryIconDummy) { // linha de mira
				Player t = Main.player[NPC.target];
				Vector2 d = t.Center - NPC.Center;
				float len = d.Length();
				float a = 0.25f + 0.5f * (Time % DashCycle) / (float)DashWindup;
				Texture2D px = TextureAssets.MagicPixel.Value;
				spriteBatch.Draw(px, NPC.Center - screenPos, new Rectangle(0, 0, 1, 1), (forma2 ? new Color(200, 140, 255, 0) : new Color(120, 190, 255, 0)) * a, d.ToRotation(), new Vector2(0, 0.5f), new Vector2(len, 3f), SpriteEffects.None, 0f);
			}
			spriteBatch.Draw(tex, pos, src, body * NPC.Opacity, 0f, s.Pivot, 1f, SpriteEffects.None, 0f);
			if (forma2) // o fogo violeta brilha um pouco por cima
				spriteBatch.Draw(tex, pos, src, new Color(150, 70, 255, 0) * 0.16f, 0f, s.Pivot, 1f, SpriteEffects.None, 0f);
			return false;
		}

		// ---------------------------------------------------------------- morte e loot

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ItemID.Bone, 1, 25, 45));
			npcLoot.Add(ItemDropRule.Common(ItemID.Sapphire, 1, 4, 8));
			npcLoot.Add(ItemDropRule.Common(ItemID.GreaterManaPotion, 1, 5, 10));
		}

		public override void OnKill() {
			if (!Authority) return;
			Projectile.NewProjectile(NPC.GetSource_Death(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<MorteDoLich>(), 0, 0, Main.myPlayer);
			DownedBossSystem.downedLichArcano = true;
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.dedServ) return;
			for (int i = 0; i < (NPC.life <= 0 ? 60 : 5); i++)
				Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 3 == 0 ? DustID.Bone : DustID.IceTorch, hit.HitDirection * 2, -2);
		}
	}
}
