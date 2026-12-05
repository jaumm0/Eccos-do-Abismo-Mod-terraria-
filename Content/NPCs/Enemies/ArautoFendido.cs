using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Enemies
{
	/// <summary>
	/// Arauto Fendido: cunha de Vazio que anuncia a Origem. Voa rápido em
	/// curvas fechadas — incomoda, corta e morre em quase-silêncio.
	/// </summary>
	public class ArautoFendido : ModNPC
	{
		private const float MaxSpeed = 5.5f;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 2;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 26;
			NPC.height = 34;
			NPC.aiStyle = -1; // IA própria: voo agressivo em curvas.

			NPC.damage = 58;
			NPC.defense = 24;
			NPC.lifeMax = 360;
			NPC.knockBackResist = 0.1f;

			NPC.noGravity = true;
			NPC.noTileCollide = true;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath26;
			NPC.value = Item.buyPrice(silver: 10);
		}

		public override void AI() {
			NPC.TargetClosest(faceTarget: true);
			Player target = Main.player[NPC.target];

			NPC.frameCounter++;
			if (NPC.frameCounter >= 10.0) {
				NPC.frameCounter = 0.0;
				NPC.frame.Y = (NPC.frame.Y + NPC.height) % (NPC.height * Main.npcFrameCount[Type]);
			}

			if (target.active && !target.dead) {
				// Curva: direção alvo girada por um senoide — movimento de navalha.
				Vector2 aim = target.Center - NPC.Center;
				if (aim.LengthSquared() > 1f) {
					aim.Normalize();
					float curl = (float)System.Math.Sin(NPC.localAI[0] * 0.06f) * 0.55f;
					aim = aim.RotatedBy(curl);

					NPC.velocity += aim * 0.16f;
					if (NPC.velocity.Length() > MaxSpeed)
						NPC.velocity = Vector2.Normalize(NPC.velocity) * MaxSpeed;
				}
			}
			else {
				NPC.velocity *= 0.95f;
			}

			NPC.localAI[0]++;

			NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;

			if (Main.rand.NextBool(12)) {
				Dust d = Dust.NewDustPerfect(NPC.Center, DustID.Shadowflame, Vector2.Zero, 110, default, 1.1f);
				d.noGravity = true;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int count = NPC.life > 0 ? 4 : 14;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame,
					hit.HitDirection * 1.5f, Main.rand.NextFloat(-1.5f, 0.5f));
			}
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			// Minions de chefe não soltam loot — o chefe paga a conta.
		}
	}
}