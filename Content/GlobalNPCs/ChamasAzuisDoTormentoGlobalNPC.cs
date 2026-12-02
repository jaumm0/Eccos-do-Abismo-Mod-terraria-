using EcosDoAbismo.Content.Buffs;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.GlobalNPCs
{
	/// <summary>
	/// Dano contínuo das Chamas Azuis do Tormento: 15 por segundo, com número
	/// de dano visível. O padrão do tML para debuffs de dano no tempo é
	/// subtrair de NPC.lifeRegen dentro de UpdateLifeRegen (lifeRegen opera em
	/// unidades duplas: 30 = 15 de dano/s).
	/// </summary>
	public class ChamasAzuisDoTormentoGlobalNPC : GlobalNPC
	{
		public override void UpdateLifeRegen(NPC npc, ref int damage)
		{
			if (!npc.HasBuff(ModContent.BuffType<ChamasAzuisDoTormento>()))
				return;
			npc.lifeRegen -= 30;
			if (damage < 15)
				damage = 15;
		}
	}
}