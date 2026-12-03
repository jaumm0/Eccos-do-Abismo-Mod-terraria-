using EcosDoAbismo.Content.Projectiles.FenrirCombat;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
	public class MatilhaDeFenrirBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
		}
		public override void Update(Player player, ref int buffIndex) {
			if (player.ownedProjectileCounts[ModContent.ProjectileType<LoboDaMatilha>()] > 0)
				player.buffTime[buffIndex] = 18000;
			else
				player.DelBuff(buffIndex--);
		}
	}

	public class FilhoteDeFenrirBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.vanityPet[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
		}
		public override void Update(Player player, ref int buffIndex) {
			player.buffTime[buffIndex] = 18000;
			int type = ModContent.ProjectileType<FenrirFilhote>();
			if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[type] == 0)
				Projectile.NewProjectile(player.GetSource_Buff(buffIndex), player.Center, Vector2.Zero, type, 0, 0f, player.whoAmI);
		}
	}
}
