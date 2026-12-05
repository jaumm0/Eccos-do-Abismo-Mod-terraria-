using EcosDoAbismo.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Miniatura do Guardião Esquecido — REFEITO com dois modos:
	///   0 Guarda: flutua perto do dono e dispara Fagulhas de Vazio;
	///   1 Agressivo: mergulha no alvo causando dano de contato.
	/// O modo fica em ai[1] e é alternado pelo Cajado do Guardião (botão alt).
	/// </summary>
	public class GuardiaoMinion : ModProjectile
	{
		private const float ModeGuard = 0f;
		private const float ModeAggressive = 1f;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			Main.projPet[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.minion = true;
			Projectile.minionSlots = 1f;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 2;
		}

		/// <summary>
		/// Alterna o modo de TODOS os Guardiões do jogador (chamado pelo alt-use do cajado).
		/// </summary>
		public static void ToggleModeAll(Player player) {
			bool anyWillTurnAggressive = false;

			for (int i = 0; i < Main.maxProjectiles; i++) {
				Projectile p = Main.projectile[i];
				if (p.active && p.owner == player.whoAmI && p.ModProjectile is GuardiaoMinion) {
					float nextMode = p.ai[1] == ModeGuard ? ModeAggressive : ModeGuard;
					if (nextMode == ModeAggressive)
						anyWillTurnAggressive = true;

					p.ai[1] = nextMode;
					p.netUpdate = true;
				}
			}

			if (anyWillTurnAggressive)
				SoundEngine.PlaySound(SoundID.NPCHit57, player.Center); // rugido de pedra
		}

		public override void AI() {
			Player player = Main.player[Projectile.owner];

			if (player.dead || !player.HasBuff(ModContent.BuffType<GuardiaoMinionBuff>())) {
				if (player.dead)
					player.ClearBuff(ModContent.BuffType<GuardiaoMinionBuff>());

				Projectile.Kill();
				return;
			}

			Projectile.timeLeft = 2;

			bool aggressive = Projectile.ai[1] == ModeAggressive;
			NPC target = FindTarget(aggressive ? 900f : 700f);

			if (aggressive && target != null) {
				AggressiveAI(target);
			}
			else if (target != null) {
				GuardAI(target);
			}
			else {
				IdleAI();
			}

			// Fricção e limite de velocidade (movimento flutuante).
			Projectile.velocity *= 0.92f;
			float maxSpeed = aggressive ? 12f : 9f;
			if (Projectile.velocity.Length() > maxSpeed)
				Projectile.velocity = Vector2.Normalize(Projectile.velocity) * maxSpeed;

			Projectile.spriteDirection = player.direction;
		}

		private NPC FindTarget(float range) {
			NPC target = null;
			float targetDist = range;
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC npc = Main.npc[i];
				if (!npc.active || npc.friendly || npc.lifeMax <= 5 || npc.dontTakeDamage)
					continue;

				float dist = Vector2.Distance(npc.Center, Projectile.Center);
				if (dist < targetDist) {
					targetDist = dist;
					target = npc;
				}
			}
			return target;
		}

		/// <summary>Modo Guarda: posiciona-se acima do alvo e atira Fagulhas em ciclos.</summary>
		private void GuardAI(NPC target) {
			Vector2 desired = target.Center - Vector2.UnitY * 110f;
			Vector2 toDesired = desired - Projectile.Center;
			float distToDesired = toDesired.Length();

			if (distToDesired > 40f)
				Projectile.velocity += Vector2.Normalize(toDesired) * 0.25f;

			Projectile.ai[0]++;
			if (Projectile.ai[0] >= 75f && distToDesired < 260f) {
				Projectile.ai[0] = 0f;
				if (Main.myPlayer == Projectile.owner) {
					Vector2 shotVel = Vector2.Normalize(target.Center - Projectile.Center) * 13f;
					Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, shotVel,
						ModContent.ProjectileType<FagulhaGuardiao>(), Projectile.damage, 2f, Projectile.owner);
				}
				SoundEngine.PlaySound(SoundID.Item12, Projectile.position);
			}
		}

		/// <summary>Modo Agressivo: mergulha no alvo; dano vem do contato (melee de minion).</summary>
		private void AggressiveAI(NPC target) {
			Vector2 toTarget = target.Center - Projectile.Center;

			Projectile.velocity += Vector2.Normalize(toTarget) * 0.4f;
			Projectile.rotation = Projectile.velocity.ToRotation();

			// Recuperação: se for longe demais, volta ao dono para "respirar".
			Player player = Main.player[Projectile.owner];
			if (Vector2.Distance(player.Center, Projectile.Center) > 1400f)
				Projectile.Center = player.Center;
		}

		/// <summary>Sem alvo: acompanha o dono em idle.</summary>
		private void IdleAI() {
			Player player = Main.player[Projectile.owner];
			Vector2 idlePos = player.Center + new Vector2(-46f * player.direction, -64f);
			Vector2 toIdle = idlePos - Projectile.Center;

			if (toIdle.Length() > 2000f) {
				Projectile.position = idlePos;
				Projectile.netUpdate = true;
			}

			if (toIdle.Length() > 30f)
				Projectile.velocity += Vector2.Normalize(toIdle) * 0.15f;

			if (Projectile.velocity.Length() < 0.5f)
				Projectile.position.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.05f) * 0.15f;
		}
	}
}