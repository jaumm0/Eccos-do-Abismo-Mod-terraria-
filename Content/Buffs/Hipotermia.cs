using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
	public class Hipotermia : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
		}
		public override void Update(Player player, ref int buffIndex) {
			player.moveSpeed -= .25f;
			player.maxRunSpeed *= .78f;
		}
	}
}
