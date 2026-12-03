using EcosDoAbismo.Content.Projectiles.Fimbulwinter;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
	public class FilhoteDoInvernoBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.vanityPet[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
		}
		public override void Update(Player player, ref int buffIndex) {
			player.buffTime[buffIndex] = 18000;
			int type = ModContent.ProjectileType<FilhoteDoInverno>();
			if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[type] == 0)
				Projectile.NewProjectile(player.GetSource_Buff(buffIndex), player.Center, Vector2.Zero, type, 0, 0f, player.whoAmI);
		}
	}
}
