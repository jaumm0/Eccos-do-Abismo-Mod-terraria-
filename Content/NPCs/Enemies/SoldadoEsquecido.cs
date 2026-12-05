using Microsoft.Xna.Framework;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Enemies
{
	/// <summary>
	/// Soldado Esquecido: resto da civilizacao desaparecida. Usa a IA fighter
	/// vanilla (aiStyle 3): caminha em direcao ao jogador e pula obstaculos.
	/// Aparece no Abismo e na superficie durante a Noite do Vazio.
	/// </summary>
	public class SoldadoEsquecido : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			// Escala 2.8x: quase 3 blocos de altura — um golem de guerra, maior
			// que o próprio jogador. Hitbox acompanha o visual (24x42 * 2.8 ≈ 67x118).
			NPC.width = 44;
			NPC.height = 84;
			NPC.scale = 2.8f;
			NPC.aiStyle = NPCAIStyleID.Fighter;

			NPC.damage = 55;
			NPC.defense = 20;
			NPC.lifeMax = 200;
			NPC.knockBackResist = 0.4f;

			NPC.HitSound = SoundID.NPCHit2;
			NPC.DeathSound = SoundID.NPCDeath2;
			NPC.value = Item.buyPrice(silver: 30);
		}

		public override void AI() {
			// A chama-do-vazio no elmo ilumina e solta fagulhas — client-side.
			if (Main.netMode != NetmodeID.Server) {
				Lighting.AddLight(NPC.Center, 0.25f, 0.06f, 0.45f);
				if (Main.rand.NextBool(16)) {
					Dust d = Dust.NewDustPerfect(
						NPC.Center + new Vector2(0f, -NPC.height * 0.5f),
						DustID.Shadowflame,
						new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), Main.rand.NextFloat(-1f, -0.4f)),
						120, default, 0.9f);
					d.noGravity = true;
				}
			}
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			float weight = 0f;

			if (spawnInfo.Player.GetModPlayer<AbyssPlayer>().ZoneAbyss)
				weight += 0.25f;

			// Invasao de superficie durante a Noite do Vazio.
			if (VoidNightSystem.voidNightActive && spawnInfo.SpawnTileY < Main.worldSurface)
				weight += 0.12f;

			return weight;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			// 25% de chance de soltar um Fragmento do Vazio.
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 4));
		}
	}
}