using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Projectiles.Hostile;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.GlobalNPCs
{
	/// <summary>
	/// Golpes novos injetados no Rei Slime — o boss vanilla ganha camadas de
	/// ataque sem sair da IA original: este GlobalNPC roda DEPOIS dela (o PreAI
	/// permanece true), então os pulos, o teleporte e o encolhimento originais
	/// seguem intactos e os golpes novos se sobrepõem a eles.
	///
	/// Camada de ataques telegrafados:
	///   - Pouso Estrondoso: pousos pesados soltam ondas de gel rastejantes;
	///   - Chuva de Gelatina: gotas caem sobre a área do alvo (coluna de telegrafe);
	///   - Rebento Real (fase 2): duas levas radiais de BolhaDeGel;
	///   - Escudeiros Reais (fase 2): convoca Blue Slimes, com teto de 3 vivos.
	///
	/// Estado mora em campos desta instância (InstancePerEntity) — nunca em
	/// npc.ai[]/localAI[], que pertencem à máquina vanilla do Rei Slime.
	/// Multiplayer: projéteis e NPCs só nascem na autoridade do servidor; poeira
	/// e som são decorativos por lado.
	/// </summary>
	public class ReiSlimeGlobalNPC : GlobalNPC
	{
		private const float Phase2Ratio = 0.5f;

		public override bool InstancePerEntity => true;

		// Agendador próprio (fora do ai[] vanilla). Cooldowns em ticks, com
		// jitter no rearmamento para não virar metrônomo previsível.
		private float rainCooldown = 420f;   // primeira chuva cheia cedo
		private float waveCooldown;          // ondas podem sair já no 1º pouso
		private float burstCooldown = 420f;
		private float burstStage;            // 0 = esperando cd, 1 = telegrafe, 2 = aguardando 2ª leva
		private float burstTimer;
		private float minionCooldown = 700f;

		// Histórico de queda próprio: velocidade máx. de descida desde o pulo.
		private bool wasAirborne;
		private float peakFall;

		public override void AI(NPC npc)
		{
			if (npc.type != NPCID.KingSlime || !npc.active)
				return;

			// Pouso deve ser detectado mesmo sem alvo válido — atualizar o
			// histórico antes de qualquer saída antecipada evita que uma queda
			// antiga "estoure" mais tarde no golpe de ondas.
			bool airborne = npc.velocity.Y != 0f;
			if (airborne && npc.velocity.Y > peakFall)
				peakFall = npc.velocity.Y;

			bool landedThisTick = wasAirborne && !airborne;
			float impact = peakFall;
			if (!airborne)
				peakFall = 0f;
			wasAirborne = airborne;

			if (npc.target < 0 || npc.target >= Main.maxPlayers)
				return;
			Player target = Main.player[npc.target];
			if (!target.active || target.dead)
				return;

			// Fase 2 acompanha o regime vanilla (abaixo da metade de vida).
			bool fase2 = npc.life < npc.lifeMax * Phase2Ratio;

			PousoEstrondoso(npc, landedThisTick, impact, fase2);
			ChuvaDeGelatina(npc, target, fase2);

			if (fase2) {
				RebentoReal(npc);
				EscudeirosReais(npc);
			}
		}

		/// <summary>Impacto de pouso: ondas de gel correm pelo piso nas direções.</summary>
		private void PousoEstrondoso(NPC npc, bool landed, float impact, bool fase2)
		{
			if (waveCooldown > 0f) {
				waveCooldown--;
				return;
			}
			if (!landed || impact < (fase2 ? 5.5f : 9f))
				return;

			waveCooldown = fase2 ? 70f : 100f;

			SoundEngine.PlaySound(SoundID.NPCHit1, npc.Center);
			Fx.Burst(npc.Bottom, npc.width * 0.5f, 20, DustID.BlueTorch, 4f);
			Fx.Shake(fase2 ? 7f : 4.5f);

			// Espuma de geleia: nuvens com a cor do gel do Blue Slime.
			for (int i = 0; i < 8; i++) {
				Dust foam = Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(30f, 20f), DustID.Cloud,
					Main.rand.NextVector2Circular(2.5f, 1.5f), 150, new Color(63, 148, 235), Main.rand.NextFloat(1f, 1.6f));
				foam.noGravity = true;
			}

			if (Main.netMode != NetmodeID.MultiplayerClient) {
				Vector2 born = new Vector2(npc.Center.X, npc.Bottom.Y - 14f);
				int dmg = Dmg(fase2 ? 46 : 34);

				Projectile.NewProjectile(npc.GetSource_FromAI(), born + new Vector2(-40f, 0f), new Vector2(-7.5f, 0f),
					ModContent.ProjectileType<OndaDeGel>(), dmg, 1.5f, Main.myPlayer);
				Projectile.NewProjectile(npc.GetSource_FromAI(), born + new Vector2(40f, 0f), new Vector2(7.5f, 0f),
					ModContent.ProjectileType<OndaDeGel>(), dmg, 1.5f, Main.myPlayer);

				// Esguicho da fase 2: gotas estouram para cima na hora do pouso.
				if (fase2) {
					for (int i = 0; i < 4; i++) {
						Vector2 vel = new Vector2(Main.rand.NextFloat(-3.5f, 3.5f), Main.rand.NextFloat(-8f, -5.5f));
						Projectile.NewProjectile(npc.GetSource_FromAI(),
							npc.Bottom + new Vector2(Main.rand.NextFloat(-40f, 40f), -10f), vel,
							ModContent.ProjectileType<GotaDeGel>(), Dmg(24), 1f, Main.myPlayer);
					}
				}
			}
		}

		/// <summary>Chuva de gelatina: coluna de telegrafe sob o alvo e gotas caem de cima.</summary>
		private void ChuvaDeGelatina(NPC npc, Player target, bool fase2)
		{
			if (rainCooldown > 0f) {
				rainCooldown--;
				return;
			}
			rainCooldown = (fase2 ? 380f : 540f) + Main.rand.Next(0, 120);

			Fx.Telegraph(target.Bottom + new Vector2(0f, 6f), 140f, 16, DustID.BlueTorch);
			SoundEngine.PlaySound(SoundID.NPCHit1, npc.Bottom);

			if (Main.netMode != NetmodeID.MultiplayerClient) {
				int count = fase2 ? 7 : 4;
				for (int i = 0; i < count; i++) {
					Vector2 pos = new Vector2(
						target.Center.X + Main.rand.NextFloat(-170f, 170f),
						target.Center.Y - Main.rand.NextFloat(320f, 460f));
					Vector2 vel = new Vector2(Main.rand.NextFloat(-0.7f, 0.7f), Main.rand.NextFloat(2f, 3.4f));
					Projectile.NewProjectile(npc.GetSource_FromAI(), pos, vel,
						ModContent.ProjectileType<GotaDeGel>(), Dmg(30), 1.2f, Main.myPlayer);
				}
			}
		}

		/// <summary>Rebento Real (fase 2): telegrafe em anéis convergindo e duas levas radiais.</summary>
		private void RebentoReal(NPC npc)
		{
			if (burstStage == 0f) {
				if (burstCooldown > 0f)
					burstCooldown--;
				if (burstCooldown == 0f) {
					burstStage = 1f;
					burstTimer = 34f;
					npc.netUpdate = true;
				}
				return;
			}

			if (burstStage == 1f) {
				burstTimer--;
				if (burstTimer % 8f == 0f)
					Fx.Ring(npc.Center, System.Math.Min(150f, burstTimer * 3.4f), 12, DustID.BlueTorch, 0f);

				if (burstTimer <= 0f) {
					SoltarLeva(npc, 8, 7f, 0f);
					burstStage = 2f;
					burstTimer = 24f;
					npc.netUpdate = true;
				}
				return;
			}

			// Segunda leva: meio-passo girado para encher os cantos do anel.
			burstTimer--;
			if (burstTimer <= 0f) {
				SoltarLeva(npc, 10, 5.5f, MathHelper.Pi / 10f);
				burstStage = 0f;
				burstCooldown = Main.rand.Next(360, 600);
				npc.netUpdate = true;
			}
		}

		private void SoltarLeva(NPC npc, int count, float speed, float offset)
		{
			SoundEngine.PlaySound(SoundID.NPCHit1, npc.Center);
			Fx.Burst(npc.Center, npc.width * 0.5f, 16, DustID.BlueTorch, 5f);
			Fx.Shake(5f);

			// Espuma de geleia acompanhando o rebento.
			for (int i = 0; i < 6; i++) {
				Dust foam = Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(26f, 26f), DustID.Cloud,
					Main.rand.NextVector2Circular(2f, 2f), 150, new Color(63, 148, 235), Main.rand.NextFloat(1f, 1.5f));
				foam.noGravity = true;
			}

			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			for (int i = 0; i < count; i++) {
				Vector2 vel = (offset + (float)i / count * MathHelper.TwoPi).ToRotationVector2()
					* (speed * npc.scale); // Rei encolhido = rebento mais fraco
				Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, vel,
					ModContent.ProjectileType<BolhaDeGel>(), Dmg(38), 1.4f, Main.myPlayer);
			}
		}

		/// <summary>Escudeiros Reais (fase 2): Blue Slimes de escolta, com teto de 3 vivos.</summary>
		private void EscudeirosReais(NPC npc)
		{
			if (minionCooldown > 0f) {
				minionCooldown--;
				return;
			}
			minionCooldown = Main.rand.Next(1300, 1900);

			if (SlimesPequenosPertos(npc) >= 3)
				return;

			Fx.Ring(npc.Center, 70f, 12, DustID.BlueTorch, 2f);
			SoundEngine.PlaySound(SoundID.NPCHit1, npc.Center);

			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			// Nascem sobre os "ombros" do rei, fora do corpo grande dele.
			for (int i = 0; i < 2; i++) {
				Vector2 pos = new Vector2(npc.Center.X + (i * 2 - 1) * 78f, npc.position.Y - 40f);
				NPC.NewNPC(npc.GetSource_FromAI(), (int)pos.X, (int)pos.Y,
					NPCID.BlueSlime, 0, 0f, 0f, 0f, 0f, npc.target);
			}
		}

		private static int SlimesPequenosPertos(NPC npc)
		{
			int count = 0;
			float near = 800f; // 50 tiles
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC other = Main.npc[i];
				if (!other.active)
					continue;
				bool slimeDeEscolta = other.type == NPCID.BlueSlime
					|| other.type == NPCID.GreenSlime;
				if (slimeDeEscolta && other.DistanceSQ(npc.Center) < near * near)
					count++;
			}
			return count;
		}

		/// <summary>Dano clássico escalado pelo regime vanilla (expert x2, master x2,5).</summary>
		private static int Dmg(int classic)
		{
			return (int)(classic * Main.GameModeInfo.EnemyDamageMultiplier);
		}
	}
}