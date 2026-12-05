using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Enemies
{
	/// <summary>
	/// Sentinela do Cerco: casco de pedra da Chegada que marcha na frente do
	/// Vazio expandido. Tanque do bioma — lenta, dura, difícil de empurrar.
	/// </summary>
	public class SentinelaDoCerco : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 3;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 28;
			NPC.height = 32;
			NPC.aiStyle = NPCAIStyleID.Fighter;

			NPC.damage = 62;
			NPC.defense = 34;
			NPC.lifeMax = 280;
			NPC.knockBackResist = 0.15f;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = Item.buyPrice(silver: 80);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int count = NPC.life > 0 ? 5 : 18;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone,
					hit.HitDirection * 1.5f, Main.rand.NextFloat(-1.5f, 0.5f));
			}
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			if (spawnInfo.Player.GetModPlayer<ChegadaPlayer>().ZoneChegada)
				return 0.20f;
			return 0f;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Materials.PoDaChegada>(), 1, 2, 4));
		}
	}
}