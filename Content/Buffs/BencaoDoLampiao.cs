using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
	/// <summary>Bênção do Lampião: +5 de vida por segundo (lifeRegen +10) enquanto durar (10 s).</summary>
	public class BencaoDoLampiao : ModBuff
	{
		public const int Duracao = 600;

		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
			Main.debuff[Type] = false;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.lifeRegen += 10;
			if (!Main.dedServ && Main.rand.NextBool(12)) {
				Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.GreenFairy, 0f, -1.2f, 120, default, 0.8f);
				d.noGravity = true; d.velocity.X *= 0.2f;
			}
			Lighting.AddLight(player.Center, new Vector3(0.12f, 0.3f, 0.12f));
		}
	}
}
