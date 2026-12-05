using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.NPCs;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.BossItems;
using EcosDoAbismo.Content.Items.Materials;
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
	/// A Benção que Caiu — MINI-CHEFE de A Chegada (MOD_ROADMAP §6.3).
	///
	/// Um anjo celestial que caiu na atmosfera do outro plano: o ouro virou
	/// BRONZE QUEIMADO, os panos viraram cinza-de-fuligem — mas o halo e a luz
	/// do rosto seguem FRIOS e brancos, porque a luz dele não apagou (arte
	/// recolorida do Servo em tools/recolor_minibosses.py, nada redesenhado).
	///
	/// Por isso o kit é de LUZ, não de vazio:
	///   • QUEDA   — entra rasgando o céu, com rastro e aviso no ponto de pouso;
	///     o impacto abre uma Explosão Divina. Enquanto cai, NÃO fere por contato.
	///   • PAIRA   — se mantém acima do jogador, fora de alcance.
	///   • COLUNAS — Feixes de Luz caem sobre onde o jogador está (a coluna avisa
	///     1s antes de acender; sair do aviso é simples).
	///   • ESFERAS — leque de Esferas da Iluminação, que caçam depois de um tempo.
	///   • MERGULHO — investida em arco; erro do anjo é o que abre a janela de dano.
	///
	/// É um encontro NATURAL de A Chegada (o retângulo da Cicatriz já exige o
	/// Colosso derrotado — ver ChegadaPlayer), e não tem item de invocação.
	/// </summary>
	public class BencaoQueCaiu : BossTemplate
	{
		// ---- Estados (BState = ai[0]) ------------------------------------------
		private const float StateHover = 0f;    // paira acima, rondando
		private const float StateBeams = 1f;    // colunas de luz
		private const float StateSpheres = 2f;  // leque de esferas
		private const float StateDive = 3f;     // mergulho em arco

		/// <summary>Dano do corpo (zerado durante a queda, por justiça).</summary>
		private const int DanoCorpo = 52;

		/// <summary>Velocidade da queda de entrada — a mesma do Selo do Vazio.</summary>
		private const float FallSpeed = 9f;

		/// <summary>Altura de onde a criatura começa a cair, sobre o próprio spawn.</summary>
		private const float FallHeight = 700f;

		private const int FallFailsafe = 480;  // chão não encontrado: pousa mesmo assim

		private static Asset<Texture2D> _tex;

		/// <summary>0 = ainda caindo · 1 = no chão, lutando.</summary>
		private ref float Caiu => ref NPC.localAI[0];

		/// <summary>0 = aviso da queda ainda não emitido · 1 = já avisou.</summary>
		private ref float AvisoFeito => ref NPC.localAI[1];

		/// <summary>0 = ainda não foi erguida para a queda · 1 = queda já montada.</summary>
		private ref float Iniciado => ref NPC.localAI[2];

		public override void SetStaticDefaults() {
			// Sheet vertical de 4 frames de 64x100 (BencaoQueCaiu.png = 64x400).
			Main.npcFrameCount[Type] = 4;
			_tex = ModContent.Request<Texture2D>(
				"EcosDoAbismo/Content/NPCs/Bosses/BencaoQueCaiu",
				AssetRequestMode.ImmediateLoad);

			NPCID.Sets.NPCBestiaryDrawModifiers modifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				PortraitScale = 0.8f,
				PortraitPositionXOverride = 0,
				PortraitPositionYOverride = 0
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, modifiers);

			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 44;
			NPC.height = 92;
			NPC.scale = 1.35f;   // frame 64x100 → visual ~86x135
			NPC.aiStyle = -1;    // IA própria (BossTemplate)

			NPC.damage = DanoCorpo;
			NPC.defense = 22;
			NPC.lifeMax = 9000;
			NPC.knockBackResist = 0f;

			NPC.boss = true;
			NPC.npcSlots = 3f;
			NPC.noGravity = true;
			NPC.noTileCollide = true; // atravessa o terreno na queda (como o Selo do Vazio)

			NPC.HitSound = SoundID.NPCHit5;    // metal queimado
			NPC.DeathSound = SoundID.NPCDeath7; // sino quebrado
			NPC.value = Item.buyPrice(gold: 5);

			Music = MusicID.Boss2;
		}

		/// <summary>Encontro natural da Cicatriz — raro e um por vez.</summary>
		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			if (!spawnInfo.Player.GetModPlayer<ChegadaPlayer>().ZoneChegada)
				return 0f;

			// Um por vez: a Cicatriz não comporta duas quedas.
			if (NPC.AnyNPCs(Type))
				return 0f;

			return DownedBossSystem.downedBencao ? 0.04f : 0.09f;
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: false);
			Player player = Main.player[NPC.target];

			if (TryRetreatWhenTargetDead(player))
				return;

			// ---- QUEDA: monta a entrada no PRIMEIRO tick ---------------------
			// (Feito aqui e não num OnSpawn: esta build do tModLoader não expõe
			// um OnSpawn de NPC sem parâmetro. Na prática fica igual — a criatura
			// nasce junto ao chão e é erguida 700 px antes de qualquer desenho.)
			if (Caiu == 0f && Iniciado == 0f) {
				Iniciado = 1f;
				NPC.Center = new Vector2(NPC.Center.X, NPC.Center.Y - FallHeight);
				NPC.timeLeft = 1800;
				BTimer = 0f;
				NPC.netUpdate = true;
			}

			float dist = Vector2.Distance(NPC.Center, player.Center);
			if (dist > 3200f)
				NPC.timeLeft = 10;
			else if (NPC.timeLeft < 1800)
				NPC.timeLeft = 1800;

			BTimer++;

			// ---- QUEDA: a criatura ainda não é uma ameaça --------------------
			if (Caiu == 0f) {
				Queda();
				return;
			}

			// ---- LUTA --------------------------------------------------------
			switch (BState) {
				case StateHover: Hover(player); break;
				case StateBeams: Beams(player); break;
				case StateSpheres: Spheres(player); break;
				case StateDive: Dive(player); break;
			}

			// A luz santa não apagou: a criatura ilumina o escuro da Cicatriz.
			if (Main.netMode != NetmodeID.Server)
				Lighting.AddLight(NPC.Center, 0.85f, 0.68f, 0.36f);
		}

		// ---- QUEDA ---------------------------------------------------------------
		private void Queda() {
			NPC.damage = 0;   // caindo por cima do jogador não fere: sem dano surpresa

			// Aviso uma única vez: o jogador precisa saber que algo cai.
			if (AvisoFeito == 0f) {
				AvisoFeito = 1f;
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					string texto = Language.GetTextValue("Mods.EcosDoAbismo.Misc.BencaoCaindo");
					if (Main.netMode == NetmodeID.Server)
						ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(texto), Palette.UiAmber);
					else
						Main.NewText(texto, Palette.UiAmber);
				}
			}

			NPC.Center += new Vector2(0f, FallSpeed);
			NPC.velocity = Vector2.Zero;

			float groundY = GuardiaoEsquecido.GroundYUnder(NPC.Bottom);
			bool noChao = groundY > 0f && NPC.Bottom.Y >= groundY - 4f;

			if (Main.netMode != NetmodeID.Server) {
				// Rastro de brasa e fuligem atrás da queda.
				if (Main.rand.NextBool(2)) {
					Dust d = Dust.NewDustPerfect(
						NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.5f, NPC.height * 0.4f),
						DustID.Torch, new Vector2(0f, -1.6f), 120, default, 1.3f);
					d.noGravity = true;
				}
				if (Main.rand.NextBool(3)) {
					Dust d = Dust.NewDustPerfect(NPC.Center, DustID.Smoke, new Vector2(0f, -1f), 130, default, 1.1f);
					d.noGravity = true;
				}

				// Aviso no ponto de pouso — a sombra que desce antes do corpo.
				if (Main.GameUpdateCount % 6 < 1) {
					float landY = groundY > 0f ? groundY : NPC.Bottom.Y + 200f;
					for (int i = 0; i < 3; i++) {
						Dust d = Dust.NewDustPerfect(
							new Vector2(NPC.Center.X + Main.rand.NextFloat(-22f, 22f), landY),
							DustID.GoldFlame, Vector2.Zero, 130, default, 1f);
						d.noGravity = true;
					}
				}
			}

			if (noChao || BTimer > FallFailsafe)
				Pouso(groundY);
		}

		private void Pouso(float groundY) {
			Caiu = 1f;
			NPC.damage = DanoCorpo;
			BTimer = 0f;
			NPC.velocity = Vector2.Zero;

			Vector2 basePouso = new Vector2(NPC.Center.X, groundY > 0f ? groundY : NPC.Bottom.Y);
			Fx.Shake(7f);
			Fx.Ring(basePouso, 90f, 20, DustID.GoldFlame, 3f);
			Fx.Burst(basePouso, 70f, 20, DustID.Torch, 5f);
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.1f }, basePouso);

			// O impacto abre uma Explosão Divina: a luz que o trouxe ainda está nele.
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), basePouso, Vector2.Zero,
					ModContent.ProjectileType<ExplosaoDivina>(), 40, 1.5f, Main.myPlayer);
			}

			ChangeState(StateHover);
		}

		// ---- PAIRA ---------------------------------------------------------------
		private void Hover(Player player) {
			// Se mantém ACIMA e a uma distância lateral: contato é dano, então
			// pairar em cima do jogador seria dano grátis sem leitura.
			Vector2 alvo = new Vector2(
				player.Center.X + (float)System.Math.Sin(Main.GameUpdateCount * 0.02f) * 130f,
				player.Center.Y - 230f);
			Vector2 direcao = alvo - NPC.Center;

			Vector2 desejada = direcao.SafeNormalize(Vector2.Zero)
				* MathHelper.Min(direcao.Length() * 0.07f, 6f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, desejada, 0.09f);

			if (BTimer > 110f) {
				BCounter++;
				switch ((int)BCounter % 3) {
					case 0: ChangeState(StateBeams); break;
					case 1: ChangeState(StateSpheres); break;
					default: ChangeState(StateDive); break;
				}
			}
		}

		// ---- COLUNAS DE LUZ ------------------------------------------------------
		private void Beams(Player player) {
			NPC.velocity.X *= 0.86f;
			NPC.velocity.Y *= 0.9f;
			NPC.velocity.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.04f) * 0.08f;

			// Uma coluna a cada 30 ticks; cada uma mira onde o jogador ESTÁ.
			if (BTimer > 20f && BTimer % 30f == 0f) {
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					Vector2 at = player.Center + Main.rand.NextVector2Circular(28f, 0f);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero,
						ModContent.ProjectileType<FeixeDeLuz>(), 46, 0.6f, Main.myPlayer);
				}
				if (Main.rand.NextBool(2))
					SoundEngine.PlaySound(SoundID.Item111 with { Volume = 0.4f, Pitch = 0.2f }, NPC.Center);
			}

			GuardStall(StateHover, 150);
		}

		// ---- LEQUE DE ESFERAS ----------------------------------------------------
		private void Spheres(Player player) {
			if (BTimer < 30f) {
				// Carga: anel de luz se adensa na frente do anjo.
				NPC.velocity *= 0.9f;
				if (BTimer % 4f < 2f)
					Fx.Ring(NPC.Center, 30f + BTimer, 8, DustID.GoldFlame, 1.6f);
				return;
			}

			if (BTimer == 30f) {
				Vector2 origem = NPC.Center;
				Vector2 mira = (player.Center - origem).SafeNormalize(Vector2.UnitX);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int tiros = 4;
					for (int i = 0; i < tiros; i++) {
						float spread = (i - (tiros - 1) / 2f) * 0.24f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), origem,
							mira.RotatedBy(spread) * 6.2f,
							ModContent.ProjectileType<EsferaDaIluminacao>(),
							44, 1f, Main.myPlayer);
					}
				}

				SoundEngine.PlaySound(SoundID.Item20 with { Pitch = 0.25f }, origem);
				Fx.Burst(origem, 36f, 12, DustID.GoldFlame, 3f);
			}

			NPC.velocity *= 0.93f;
			GuardStall(StateHover, 70);
		}

		// ---- MERGULHO ------------------------------------------------------------
		private void Dive(Player player) {
			// Arco: larga em direção ao jogador e vai freando — o anjo erra, e o
			// erro dele é a janela de dano do jogador.
			if (BTimer == 1f) {
				Vector2 mira = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
				NPC.velocity = mira * 19f;
				SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.2f, Volume = 0.7f }, NPC.Center);
				Fx.Burst(NPC.Center, 40f, 12, DustID.GoldFlame, 3.4f);
			}

			NPC.velocity *= 0.965f;

			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(NPC.Center, DustID.Torch,
					-NPC.velocity * 0.12f, 110, default, 1.3f);
				d.noGravity = true;
			}

			GuardStall(StateHover, 45);
		}

		// ---- Desenho -------------------------------------------------------------
		public override void FindFrame(int frameHeight) {
			// Bate as asas mais rápido no mergulho; devagar pairando.
			int ritmo = NPC.velocity.Length() > 6f ? 4 : 9;

			NPC.frameCounter++;
			if (NPC.frameCounter >= ritmo) {
				NPC.frameCounter = 0;
				NPC.frame.Y += frameHeight;
				if (NPC.frame.Y >= frameHeight * 4)
					NPC.frame.Y = 0;
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			Texture2D tex = _tex.Value;
			int altura = tex.Height / 4;
			Rectangle fonte = new Rectangle(0, NPC.frame.Y, tex.Width, altura);

			// Halo próprio: o corpo emite luz, então desenhamos um fantasma
			// dourado esticado atrás dele — sem textura nova.
			if (Caiu == 1f) {
				float pulso = 1f + 0.08f * (float)System.Math.Sin(Main.GameUpdateCount * 0.12f);
				Main.spriteBatch.Draw(tex, NPC.Center - screenPos, fonte,
					new Color(255, 214, 140) * 0.22f, 0f,
					new Vector2(tex.Width * 0.5f, altura * 0.5f),
					NPC.scale * 1.18f * pulso, SpriteEffects.None, 0f);
			}

			spriteBatch.Draw(tex, NPC.Center - screenPos, fonte, drawColor, 0f,
				new Vector2(tex.Width * 0.5f, altura * 0.5f), NPC.scale, SpriteEffects.None, 0f);
			return false;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int brasa = NPC.life > 0 ? 4 : 22;
			int cinza = NPC.life > 0 ? 3 : 16;

			for (int i = 0; i < brasa; i++) {
				Dust d = Dust.NewDustPerfect(
					NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)),
					DustID.Torch, new Vector2(hit.HitDirection, Main.rand.NextFloat(-1.5f, 0.5f)), 120, default, 1.3f);
				d.noGravity = true;
			}
			for (int i = 0; i < cinza; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke,
					hit.HitDirection * 1.8f, Main.rand.NextFloat(-1.5f, 0.5f), 0, default, 1.2f);
			}
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			// Material de A Chegada: é onde a criatura caiu, então o pó é dela.
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PoDaChegada>(), 1, 6, 12));

			// E um pedaço da luz que não apagou.
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaIluminacao>(), 1, 2, 4));

			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDaBencao>()));
		}

		public override void OnKill() {
			DownedBossSystem.downedBencao = true;

			string text = Language.GetTextValue("Mods.EcosDoAbismo.Misc.BencaoDowned");
			var color = Palette.BossDowned;

			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
			else
				Main.NewText(text, color);
		}
	}
}
