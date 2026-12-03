using System;
using EcosDoAbismo.Content.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Fimbulwinter
{
	public abstract class FimbulwinterHazard : ModProjectile
	{
		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Chilled, 165);

		protected void IceDust() {
			if (!Main.dedServ && Main.rand.NextBool(3)) {
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * .12f);
				dust.noGravity = true;
			}
		}
	}

	public class FendaDeNiflheim : FimbulwinterHazard
	{
		public override void SetDefaults() {
			Projectile.width = 32;
			Projectile.height = 32;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 55;
			Projectile.netImportant = true;
		}
		public override bool? CanDamage() => false;

		public override void AI() {
			Lighting.AddLight(Projectile.Center, new Vector3(.16f, .48f, .80f));
			IceDust();
			Projectile.rotation += .04f;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D mask = TextureAssets.Projectile[Type].Value;
			float fade = Math.Min((55f - Projectile.timeLeft) / 12f, Projectile.timeLeft / 12f);
			Main.EntitySpriteDraw(mask, Projectile.Center - Main.screenPosition, null, Color.White * fade,
				Projectile.rotation, mask.Size() / 2f, new Vector2(1.2f, 1.95f), SpriteEffects.None);
			return false;
		}
	}

	public class FlechaDaNevasca : FimbulwinterHazard
	{
		public override void SetDefaults() {
			Projectile.width = 13;
			Projectile.height = 7;
			Projectile.hostile = true;
			Projectile.timeLeft = 160;
		}
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity.Y += .09f;
			IceDust();
		}
	}

	public class CristalDaNevasca : FimbulwinterHazard
	{
		public override void SetDefaults() {
			Projectile.width = 17;
			Projectile.height = 17;
			Projectile.hostile = true;
			Projectile.timeLeft = 150;
		}
		public override void AI() {
			Projectile.rotation += .14f;
			IceDust();
		}
	}

	public class PilarDaNevasca : FimbulwinterHazard
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Fimbulwinter/CristalDaNevasca";

		public override void SetDefaults() {
			Projectile.width = 27;
			Projectile.height = 76;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 92;
		}
		public override bool? CanDamage() => Projectile.timeLeft <= 60 && Projectile.timeLeft > 15;

		public override void AI() {
			Lighting.AddLight(Projectile.Center, new Vector3(.13f, .44f, .62f));
			IceDust();
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D mask = TextureAssets.Projectile[Type].Value;
			Vector2 foot = Projectile.Bottom - Main.screenPosition;
			bool warning = Projectile.timeLeft > 60;
			Vector2 scale = warning ? new Vector2(.75f, .32f) : new Vector2(.9f, 2.65f);
			Color color = warning ? new Color(120, 213, 255) * .47f : Color.White;
			Main.EntitySpriteDraw(mask, foot, null, color, 0f, new Vector2(mask.Width * .5f, mask.Height), scale, SpriteEffects.None);
			return false;
		}
	}

	public class EstilhacoDeNiflheim : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Fimbulwinter/CristalDaNevasca";
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 17;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
		}
		public override void AI() {
			Projectile.rotation += .15f;
			if (!Main.dedServ && Main.rand.NextBool(3))
				Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * .12f).noGravity = true;
		}
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 180);
	}

	public class FilhoteDoInverno : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projPet[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 48;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead)
				return;
			if (owner.HasBuff(ModContent.BuffType<FilhoteDoInvernoBuff>()))
				Projectile.timeLeft = 2;
			Vector2 target = owner.Bottom + new Vector2(-owner.direction * 48f, -17f + MathF.Sin(Projectile.ai[0]++ * .11f) * 6f);
			float distance = Vector2.Distance(Projectile.Center, target);
			if (distance > 1600f && Projectile.owner == Main.myPlayer) {
				Projectile.Center = target;
				Projectile.netUpdate = true;
			}
			Vector2 desired = (target - Projectile.Center).SafeNormalize(Vector2.Zero) * Math.Min(distance * .12f, 12f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, .15f);
			if (Math.Abs(Projectile.velocity.X) > .3f)
				Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
			Lighting.AddLight(Projectile.Center, new Vector3(.05f, .16f, .25f));
		}
	}
}
