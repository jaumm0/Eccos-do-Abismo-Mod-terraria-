using EcosDoAbismo.Content.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	public class EirikAura : ModProjectile
	{
		private const int Radius = 220;
		private bool Ward => Projectile.ai[0] == 1f;

		public override string Texture => "EcosDoAbismo/Content/Items/Eirik/PedraDeVigia";

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 40;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 5400;
			Projectile.netImportant = true;
		}

		internal static void Place(Player player, Item item, bool ward, int duration) {
			float kind = ward ? 1f : 0f;
			foreach (Projectile projectile in Main.ActiveProjectiles) {
				if (projectile.owner == player.whoAmI && projectile.ModProjectile is EirikAura aura && aura.Ward == ward)
					projectile.Kill();
			}
			var point = player.Bottom - new Vector2(0f, 20f);
			Projectile.NewProjectile(player.GetSource_ItemUse(item), point, Vector2.Zero,
				ModContent.ProjectileType<EirikAura>(), 0, 0f, player.whoAmI, kind, duration);
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.timeLeft = (int)Projectile.ai[1];
				Projectile.localAI[0] = 1f;
			}
			Lighting.AddLight(Projectile.Center, Ward ? new Vector3(.22f, .65f, .32f) : new Vector3(.48f, .35f, .16f));
			if (!Main.dedServ && Main.LocalPlayer.active && !Main.LocalPlayer.dead &&
				Vector2.DistanceSquared(Projectile.Center, Main.LocalPlayer.Center) <= Radius * Radius) {
				int buff = Ward ? ModContent.BuffType<EirikWardBuff>() : ModContent.BuffType<EirikBannerBuff>();
				Main.LocalPlayer.AddBuff(buff, 30);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			var texture = ModContent.Request<Texture2D>(Ward ? Texture : "EcosDoAbismo/Content/Items/Eirik/EstandarteNordico").Value;
			Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, 0f,
				texture.Size() / 2f, 1f, SpriteEffects.None);
			return false;
		}
	}
}
