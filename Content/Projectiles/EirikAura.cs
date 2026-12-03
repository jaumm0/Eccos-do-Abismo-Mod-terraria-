using EcosDoAbismo.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	public class EirikAura : ModProjectile
	{
		private const int Radius = 220;

		public override string Texture => "EcosDoAbismo/Content/Items/Eirik/PedraDeVigia";

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 40;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 5400;
			Projectile.netImportant = true;
		}

		internal static void Place(Player player, Item item, int duration) {
			foreach (Projectile projectile in Main.ActiveProjectiles) {
				if (projectile.owner == player.whoAmI && projectile.ModProjectile is EirikAura)
					projectile.Kill();
			}
			var point = player.Bottom - new Vector2(0f, 20f);
			Projectile.NewProjectile(player.GetSource_ItemUse(item), point, Vector2.Zero,
				ModContent.ProjectileType<EirikAura>(), 0, 0f, player.whoAmI, duration);
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.timeLeft = (int)Projectile.ai[0];
				Projectile.localAI[0] = 1f;
			}
			Lighting.AddLight(Projectile.Center, new Vector3(.22f, .65f, .32f));
			if (!Main.dedServ && Main.LocalPlayer.active && !Main.LocalPlayer.dead &&
				Vector2.DistanceSquared(Projectile.Center, Main.LocalPlayer.Center) <= Radius * Radius) {
				Main.LocalPlayer.AddBuff(ModContent.BuffType<EirikWardBuff>(), 30);
			}
		}

	}
}
