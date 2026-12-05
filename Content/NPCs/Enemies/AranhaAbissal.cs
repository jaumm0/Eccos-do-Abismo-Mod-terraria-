using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Enemies
{
	/// <summary>
	/// Aranha Abissal: predadora rapida das Florestas Mortas. IA propria:
	/// caminha pelo chao e da investidas saltitantes quando o jogador se aproxima.
	/// </summary>
	public class AranhaAbissal : ModNPC
	{
		private ref float LungeTimer => ref NPC.ai[0];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 34;
			NPC.height = 24;
			NPC.aiStyle = -1; // IA propria

			NPC.damage = 62;
			NPC.defense = 16;
			NPC.lifeMax = 160;
			NPC.knockBackResist = 0.3f;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = Item.buyPrice(silver: 25);
		}

		public override void AI() {
			NPC.TargetClosest(true);
			Player player = Main.player[NPC.target];

			// Gravidade
			NPC.velocity.Y += 0.3f;
			if (NPC.velocity.Y > 10f)
				NPC.velocity.Y = 10f;

			bool grounded = NPC.velocity.Y == 0f;
			float dx = player.Center.X - NPC.Center.X;
			float dist = Vector2.Distance(player.Center, NPC.Center);

			LungeTimer++;

			if (grounded) {
				if (LungeTimer >= 180f && dist < 260f) {
					// Investida saltitante em direcao ao jogador.
					Vector2 dir = Vector2.Normalize(player.Center - NPC.Center);
					NPC.velocity.X = dir.X * 9f;
					NPC.velocity.Y = dir.Y * 6f - 4f;
					LungeTimer = 0f;

					if (Main.netMode != NetmodeID.MultiplayerClient)
						NPC.netUpdate = true;
				}
				else {
					// Perseguicao basica; escala paredes pulando.
					NPC.velocity.X = (dx > 0f ? 1f : -1f) * 2.6f;
					if (NPC.collideX)
						NPC.velocity.Y = -6.5f;
				}
			}

			NPC.spriteDirection = NPC.direction;
			NPC.noGravity = false;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			float weight = 0f;

			if (spawnInfo.Player.GetModPlayer<AbyssPlayer>().ZoneAbyss)
				weight += 0.2f;

			if (VoidNightSystem.voidNightActive && spawnInfo.SpawnTileY < Main.worldSurface)
				weight += 0.1f;

			return weight;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 5));
		}
	}
}