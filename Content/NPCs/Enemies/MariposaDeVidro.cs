using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Enemies
{
	/// <summary>
	/// Mariposa de Vidro: voadora do Jardim Adormecido. Flutua em ondas suaves
	/// ao redor do jogador e desce em mergulho quando ele abre a guarda.
	/// IA própria (flutuante com pulso senoidal).
	/// </summary>
	public class MariposaDeVidro : ModNPC
	{
		// Fases do ciclo: 0 patrulha flutuando, 1 mergulho.
		private ref float Phase => ref NPC.ai[0];
		private ref float Timer => ref NPC.ai[1];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 4;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 28;
			NPC.height = 24;

			NPC.damage = 12;
			NPC.defense = 4;
			NPC.lifeMax = 28;
			NPC.knockBackResist = 0.7f;

			NPC.noGravity = true;
			NPC.HitSound = SoundID.NPCHit25; // som cristalino
			NPC.DeathSound = SoundID.Shatter;
			NPC.value = Item.buyPrice(copper: 35);
		}

		public override void AI() {
			NPC.TargetClosest(true);
			Player player = Main.player[NPC.target];

			Timer++;

			if (Phase == 0f) {
				// Patrulha: onda suave orbitando acima do jogador.
				Vector2 desired = player.Center + new Vector2(
					player.direction * 60f, -70f + (float)System.Math.Sin(Timer * 0.08f) * 22f);
				Vector2 toDesired = desired - NPC.Center;
				NPC.velocity += Vector2.Normalize(toDesired) * 0.08f;

				if (Timer > 150f && Vector2.Distance(NPC.Center, player.Center) < 220f) {
					Phase = 1f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
			else {
				// Mergulho: cai na linha do jogador; recupera depois.
				if (Timer < 45f) {
					Vector2 toTarget = player.Center - NPC.Center;
					NPC.velocity += Vector2.Normalize(toTarget) * 0.3f;
				}
				else if (Timer > 80f) {
					Phase = 0f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}

			// Limita a velocidade (mariposa frágil e lenta).
			if (NPC.velocity.Length() > 5.5f)
				NPC.velocity = Vector2.Normalize(NPC.velocity) * 5.5f;

			NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			// Estilhaços de vidro ao ser atingida.
			int count = NPC.life > 0 ? 3 : 14;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Glass,
					hit.HitDirection * 1.5f, Main.rand.NextFloat(-1.5f, 0.5f));
			}
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			if (spawnInfo.Player.GetModPlayer<GardenPlayer>().ZoneGarden)
				return 0.25f;
			return 0f;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VidroVivo>(), 3, 1, 2));
		}
	}
}