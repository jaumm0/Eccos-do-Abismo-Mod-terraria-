using EcosDoAbismo.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Guardião da Compaixão: lótus-guardião invocado pelo Orbe da Compaixão.
	/// A compaixão dele é ativa — flutua perto do dono e dispara Orbes de
	/// Compaixão que ferem o que ameaça. Quanto mais perto do dono, mais
	/// forte ele dispara (a compaixão nasce de estar junto).
	/// </summary>
	public class GuardiaoDaCompaxao : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			Main.projPet[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.minion = true;
			Projectile.minionSlots = 1f;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 2;
		}

		public override void AI() {
			Player player = Main.player[Projectile.owner];

			if (player.dead || !player.HasBuff(ModContent.BuffType<GuardiaoCompaxaoBuff>())) {
				if (player.dead)
					player.ClearBuff(ModContent.BuffType<GuardiaoCompaxaoBuff>());

				Projectile.Kill();
				return;
			}

			Projectile.timeLeft = 2;

			NPC target = FindTarget(750f);
			if (target != null)
				GuardAI(target);
			else
				IdleAI();

			// Fricção e limite de velocidade (movimento flutuante sereno).
			Projectile.velocity *= 0.9f;
			if (Projectile.velocity.Length() > 10f)
				Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 10f;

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

		/// <summary>Com alvo: fica entre o dono e o alvo e dispara orbes de compaixão.</summary>
		private void GuardAI(NPC target) {
			Player player = Main.player[Projectile.owner];
			Vector2 desired = Vector2.Lerp(player.Center, target.Center, 0.3f) - Vector2.UnitY * 90f;
			Vector2 toDesired = desired - Projectile.Center;

			if (toDesired.Length() > 40f)
				Projectile.velocity += Vector2.Normalize(toDesired) * 0.22f;

			Projectile.ai[0]++;
			if (Projectile.ai[0] >= 65f) {
				Projectile.ai[0] = 0f;
				if (Main.myPlayer == Projectile.owner) {
					Vector2 shotVel = Vector2.Normalize(target.Center - Projectile.Center) * 11f;
					Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, shotVel,
						ModContent.ProjectileType<OrbeLoto>(), Projectile.damage, 2f, Projectile.owner);
				}
				Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin, Vector2.Zero, 80, default, 1.4f);
			}

			Lighting.AddLight(Projectile.Center, 0.7f, 0.5f, 0.15f);
		}

		/// <summary>Sem alvo: acompanha o dono em idle, flutuando sereno.</summary>
		private void IdleAI() {
			Player player = Main.player[Projectile.owner];
			Vector2 idlePos = player.Center + new Vector2(46f * player.direction, -58f);
			Vector2 toIdle = idlePos - Projectile.Center;

			if (toIdle.Length() > 2000f) {
				Projectile.position = idlePos;
				Projectile.netUpdate = true;
			}

			if (toIdle.Length() > 30f)
				Projectile.velocity += Vector2.Normalize(toIdle) * 0.14f;

			if (Projectile.velocity.Length() < 0.5f)
				Projectile.position.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.05f) * 0.15f;

			Lighting.AddLight(Projectile.Center, 0.4f, 0.3f, 0.1f);
		}
	}
}