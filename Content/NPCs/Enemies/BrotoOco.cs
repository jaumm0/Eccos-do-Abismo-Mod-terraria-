using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Enemies
{
	/// <summary>
	/// Broto Oco: caule oco do Jardim Adormecido que aprendeu a andar. Paciente
	/// e frágil — o inimigo tutorial do bioma. IA fighter vanilla (aiStyle 3).
	/// </summary>
	public class BrotoOco : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 22;
			NPC.height = 26;
			NPC.aiStyle = NPCAIStyleID.Fighter;

			NPC.damage = 16;
			NPC.defense = 6;
			NPC.lifeMax = 40;
			NPC.knockBackResist = 0.55f;

			NPC.HitSound = SoundID.NPCHit7; // som vegetal
			NPC.DeathSound = SoundID.NPCDeath4;
			NPC.value = Item.buyPrice(copper: 45);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			// Folhas ao ser atingido.
			int count = NPC.life > 0 ? 3 : 12;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Grass,
					hit.HitDirection * 1.5f, Main.rand.NextFloat(-1.5f, 0.5f));
			}
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			if (spawnInfo.Player.GetModPlayer<GardenPlayer>().ZoneGarden)
				return 0.35f;
			return 0f;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			// Vidro Vivo: material do bioma (reforço recompensa por caçar).
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VidroVivo>(), 2, 1, 3));
		}
	}
}