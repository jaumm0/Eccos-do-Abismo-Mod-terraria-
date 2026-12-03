using System;
using EcosDoAbismo.Content.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.FenrirCombat
{
	public class GarraEncadeada : ModProjectile
	{
		private const int Duration = 17;
		private const float Reach = 108f;
		public override string Texture => "EcosDoAbismo/Content/Items/Fenrir/GarrasDeGleipnir";
		private float Progress => MathHelper.Clamp(1f - Projectile.timeLeft / (float)Duration, 0f, 1f);

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 60;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Duration;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}
		public override bool ShouldUpdatePosition() => false;
		public override bool? CanDamage() => Progress is > .16f and < .84f;

		private float Angle(float progress) {
			float normalized = MathHelper.Clamp(progress, 0f, 1f);
			float ease = normalized * normalized * (3f - 2f * normalized);
			return Projectile.ai[0] + Projectile.ai[1] * MathHelper.Lerp(-1.25f, 1.25f, ease);
		}

		public override void AI() {
			Player player = Main.player[Projectile.owner];
			if (!player.active || player.dead) {
				Projectile.Kill();
				return;
			}
			Projectile.Center = player.MountedCenter;
			player.ChangeDir(MathF.Cos(Projectile.ai[0]) >= 0f ? 1 : -1);
			player.heldProj = Projectile.whoAmI;
			Projectile.rotation = Angle(Progress);
			if (!Main.dedServ && Progress is > .22f and < .72f)
				Dust.NewDustPerfect(Projectile.Center + Projectile.rotation.ToRotationVector2() * Reach,
					DustID.BlueTorch, Projectile.rotation.ToRotationVector2() * 1.7f).noGravity = true;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (!Collision.CanHitLine(Projectile.Center, 1, 1, targetHitbox.Center.ToVector2(), 1, 1))
				return false;
			float hit = 0;
			for (int i = 0; i < 3; i++) {
				Vector2 direction = Angle(Progress - i * .07f).ToRotationVector2();
				if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
					Projectile.Center + direction * 12f, Projectile.Center + direction * Reach, 26f, ref hit))
					return true;
			}
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Frostburn, 155);
			FenrirEffects.Impact(target.Center, false);
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 pivot = Projectile.Center - Main.screenPosition;
			for (int i = 1; i <= 12; i++) {
				float age = i / 12f;
				float tail = age * .33f;
				Vector2 start = pivot + Angle(Progress - tail).ToRotationVector2() * Reach;
				Vector2 end = pivot + Angle(Progress - tail + .028f).ToRotationVector2() * Reach;
				float alpha = (1f - age) * MathF.Sin(Progress * MathHelper.Pi);
				FenrirEffects.Line(Main.spriteBatch, start, end, 24f - 14f * age, FenrirEffects.Ice * (alpha * .47f));
				FenrirEffects.Line(Main.spriteBatch, start, end, 4f, new Color(206, 244, 255, 0) * alpha);
			}
			Texture2D glove = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(glove, pivot + Projectile.rotation.ToRotationVector2() * 32f, null, lightColor,
				Projectile.rotation, glove.Size() / 2f, 1f, SpriteEffects.None);
			return false;
		}
	}

	public class UivoPrimordial : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/FenrirCombat/SoproDeFenrir";
		public override void SetDefaults() {
			Projectile.width = 42;
			Projectile.height = 28;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 77;
			Projectile.penetrate = 2;
		}
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (!Main.dedServ && Main.GameUpdateCount % 3 == 0)
				Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * .18f).noGravity = true;
		}
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => FenrirEffects.Impact(target.Center, false);
	}

	public class FlechaDoDevorador : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Fimbulwinter/FlechaDaNevasca";
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.FrostburnArrow);
			AIType = ProjectileID.FrostburnArrow;
		}
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (!Main.dedServ)
				Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * .19f, Scale: .75f).noGravity = true;
		}
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 200);
	}

	public class LoboDaMatilha : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 56; Projectile.height = 32;
			Projectile.friendly = true;
			Projectile.minion = true;
			Projectile.minionSlots = 1f;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;
		public override bool? CanDamage() => Projectile.ai[1] == 1f;

		public override void AI() {
			Player player = Main.player[Projectile.owner];
			if (!player.active || player.dead || !player.HasBuff(ModContent.BuffType<MatilhaDeFenrirBuff>()))
				return;
			Projectile.timeLeft = 2;
			if (Vector2.DistanceSquared(Projectile.Center, player.Center) > 1400f * 1400f && Projectile.owner == Main.myPlayer) {
				Projectile.Center = player.Center;
				Projectile.netUpdate = true;
			}
			NPC target = FindTarget(player);
			Vector2 waypoint = player.Center + new Vector2(-player.direction * (44 + Projectile.minionPos * 16), -14);
			bool chase = target != null;
			if (chase)
				waypoint = target.Center;
			Projectile.ai[1] = chase ? 1f : 0f;
			Vector2 motion = (waypoint - Projectile.Center).SafeNormalize(Vector2.Zero) *
				Math.Min(chase ? 12f : 9f, Vector2.Distance(Projectile.Center, waypoint) / 7f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, motion, chase ? .23f : .16f);
			if (Math.Abs(Projectile.velocity.X) > .4f)
				Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			if (!Main.dedServ && Main.GameUpdateCount % 4 == 0)
				Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * .16f, Scale: .76f).noGravity = true;
		}

		private NPC FindTarget(Player owner) {
			if (owner.HasMinionAttackTargetNPC) {
				NPC selected = Main.npc[owner.MinionAttackTargetNPC];
				if (selected.CanBeChasedBy(Projectile) && Vector2.DistanceSquared(selected.Center, owner.Center) < 900f * 900f)
					return selected;
			}
			float nearest = 600f * 600f;
			NPC best = null;
			foreach (NPC npc in Main.ActiveNPCs) {
				float distance = Vector2.DistanceSquared(npc.Center, Projectile.Center);
				if (distance < nearest && npc.CanBeChasedBy(Projectile) && Vector2.DistanceSquared(npc.Center, owner.Center) < 800f * 800f) {
					best = npc;
					nearest = distance;
				}
			}
			return best;
		}
	}

	public class FenrirFilhote : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projPet[Type] = true;
		public override void SetDefaults() {
			Projectile.width = 54; Projectile.height = 35;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
		}
		public override bool? CanDamage() => false;
		public override void AI() {
			Player player = Main.player[Projectile.owner];
			if (!player.active || player.dead || !player.HasBuff(ModContent.BuffType<FilhoteDeFenrirBuff>()))
				return;
			Projectile.timeLeft = 2;
			Vector2 where = player.Bottom + new Vector2(-player.direction * 57, -19 + MathF.Sin(Projectile.ai[0]++ * .1f) * 4f);
			float distance = Vector2.Distance(Projectile.Center, where);
			if (distance > 1400f && Projectile.owner == Main.myPlayer) {
				Projectile.Center = where;
				Projectile.netUpdate = true;
			}
			Vector2 goal = (where - Projectile.Center).SafeNormalize(Vector2.Zero) * Math.Min(distance / 8f, 11f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, goal, .16f);
			if (Math.Abs(Projectile.velocity.X) > .3f)
				Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
		}
	}
}
