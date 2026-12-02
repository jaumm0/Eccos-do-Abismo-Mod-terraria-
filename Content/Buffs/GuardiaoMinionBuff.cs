using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
	/// <summary>Buff que mantem o minion Guardião invocado enquanto ele existir.</summary>
	public class GuardiaoMinionBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true; // nao persiste ao sair do mundo
			Main.buffNoTimeDisplay[Type] = true; // nao mostra o cronometro
		}

		public override void Update(Player player, ref int buffIndex) {
			if (player.ownedProjectileCounts[ModContent.ProjectileType<GuardiaoMinion>()] > 0) {
				player.buffTime[buffIndex] = 18000;
			}
			else {
				player.DelBuff(buffIndex);
				buffIndex--;
			}
		}
	}
}