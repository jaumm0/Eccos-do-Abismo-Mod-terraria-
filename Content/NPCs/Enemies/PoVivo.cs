using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Enemies
{
	/// <summary>
	/// Pó Vivo: coágulo de pó da Chegada que aprendeu a flutuar. Atravessa a
	/// pedra lentamente — paredes não protegem, mas ele anda devagar pela
	/// atmosfera da cicatriz. Atingido, se desfaz em nuvem.
	/// </summary>
	public class PoVivo : ModNPC
	{
		private const float MaxSpeed = 3.2f;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 4;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 24;
			NPC.height = 20;
			NPC.aiStyle = -1; // IA própria: deriva e persegue.

			NPC.damage = 48;
			NPC.defense = 16;
			NPC.lifeMax = 140;
			NPC.knockBackResist = 0.9f;

			NPC.noGravity = true;
			NPC.noTileCollide = true;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = Item.buyPrice(silver: 30);
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: true);
			Player target = Main.player[NPC.target];

			NPC.frameCounter++;
			if (NPC.frameCounter >= 8.0) {
				NPC.frameCounter = 0.0;
				NPC.frame.Y = (NPC.frame.Y + NPC.height) % (NPC.height * Main.npcFrameCount[Type]);
			}

			if (target.active && !target.dead) {
				Vector2 aim = target.Center - NPC.Center;
				if (aim.LengthSquared() > 1f) {
					aim.Normalize();
					NPC.velocity += aim * 0.07f;
				}

				if (NPC.velocity.Length() > MaxSpeed)
					NPC.velocity = Vector2.Normalize(NPC.velocity) * MaxSpeed;
			}
			else {
				NPC.velocity *= 0.96f;
			}

			if (Main.rand.NextBool(18)) {
				Dust d = Dust.NewDustPerfect(NPC.Center, DustID.Shadowflame,
					Main.rand.NextVector2Circular(0.5f, 0.5f), 110, default, 1f);
				d.noGravity = true;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int count = NPC.life > 0 ? 4 : 16;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame,
					hit.HitDirection * 1.5f, Main.rand.NextFloat(-1.5f, 0.5f));
			}
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			if (spawnInfo.Player.GetModPlayer<ChegadaPlayer>().ZoneChegada)
				return 0.30f;
			return 0f;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Materials.PoDaChegada>(), 1, 1, 2));
		}
	}
}