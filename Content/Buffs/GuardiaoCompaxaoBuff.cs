using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
	/// <summary>Buff que mantém o Guardião da Compaixão invocado enquanto existir.</summary>
	public class GuardiaoCompaxaoBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true; // não persiste ao sair do mundo
			Main.buffNoTimeDisplay[Type] = true; // não mostra o cronômetro
		}

		public override void Update(Player player, ref int buffIndex) {
			if (player.ownedProjectileCounts[ModContent.ProjectileType<GuardiaoDaCompaxao>()] > 0) {
				player.buffTime[buffIndex] = 18000;
			}
			else {
				player.DelBuff(buffIndex);
				buffIndex--;
			}
		}
	}
}