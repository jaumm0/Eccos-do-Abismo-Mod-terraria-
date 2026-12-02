using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
	/// <summary>
	/// Chamas azuis espectrais aplicadas pela onda da Lanterna do Tormento.
	/// O dano contínuo fica no GlobalNPC de mesmo nome; aqui fica o visual.
	/// </summary>
	public class ChamasAzuisDoTormento : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
		}

		public override void Update(NPC npc, ref int buffIndex) {
			if (Main.dedServ || !Main.rand.NextBool(3))
				return;
			Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.BlueTorch,
				0f, -1.4f, 140, default, Main.rand.NextFloat(0.9f, 1.3f));
			dust.noGravity = true;
			dust.velocity.X *= 0.35f;
			dust.velocity.Y -= 0.5f;
		}
	}
}