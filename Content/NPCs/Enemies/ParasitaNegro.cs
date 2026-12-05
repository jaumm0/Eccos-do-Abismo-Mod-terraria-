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
	/// Parasita Negro: criatura alada do Vazio. IA propria: flutua perseguindo
	/// o jogador com movimento ondulado, atravessando espacos apertados.
	/// </summary>
	public class ParasitaNegro : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 26;
			NPC.height = 26;
			NPC.aiStyle = -1; // IA propria

			NPC.damage = 68;
			NPC.defense = 12;
			NPC.lifeMax = 130;
			NPC.knockBackResist = 0.2f;

			NPC.noGravity = true;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = Item.buyPrice(silver: 22);
		}

		public override void AI() {
			NPC.TargetClosest(true);
			Player player = Main.player[NPC.target];

			// Perseguicao flutuante com aceleracao suave.
			Vector2 toPlayer = player.Center - NPC.Center;
			float dist = toPlayer.Length();

			if (dist > 0f) {
				NPC.velocity += Vector2.Normalize(toPlayer) * 0.08f;
			}

			// Ondulacao: o parasita nunca anda em linha reta.
			float wave = (float)System.Math.Sin(Main.GameUpdateCount * 0.05f + NPC.whoAmI) * 0.06f;
			NPC.velocity = NPC.velocity.RotatedBy(wave);

			// Velocidade maxima.
			if (NPC.velocity.Length() > 4.2f)
				NPC.velocity = Vector2.Normalize(NPC.velocity) * 4.2f;

			// Ricocheteia em paredes.
			if (NPC.collideX)
				NPC.velocity.X *= -0.8f;
			if (NPC.collideY)
				NPC.velocity.Y *= -0.8f;

			NPC.spriteDirection = NPC.direction;

			// Rastro de poeira corrompida.
			if (Main.rand.NextBool(12)) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Demonite, 0f, 0f, 100, default, 0.7f);
			}
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			float weight = 0f;

			if (spawnInfo.Player.GetModPlayer<AbyssPlayer>().ZoneAbyss)
				weight += 0.18f;

			if (VoidNightSystem.voidNightActive && spawnInfo.SpawnTileY < Main.worldSurface)
				weight += 0.08f;

			return weight;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDoVazio>(), 5));
		}
	}
}