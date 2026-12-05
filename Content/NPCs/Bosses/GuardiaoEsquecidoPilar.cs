using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Pilar rúnico flutuante do Guardião Esquecido — parte decorativa ligada.
	///
	/// Igual às mãos: NPC separado só pela animação/movimento próprios. Não toma
	/// dano, não causa dano de contato e some junto com o corpo-pai. As runas
	/// piscam mais rápido quando o boss entra na Fase 2.
	///
	/// ai[0] = lado (-1 esquerda, +1 direita) · ai[1] = whoAmI do corpo-pai.
	/// </summary>
	public class GuardiaoEsquecidoPilar : ModNPC
	{
		private ref float Side => ref NPC.ai[0];
		private ref float ParentIndex => ref NPC.ai[1];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 2; // GuardiaoEsquecidoPilar.png: 20x80 x2 = 20x160

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPCID.Sets.ImmuneToAllBuffs[Type] = true;
		}

		public override void SetDefaults() {
			NPC.width = 23;
			NPC.height = 83;
			NPC.scale = 1.3f; // acompanha o corpo-pai
			NPC.aiStyle = -1;

			NPC.damage = 0;
			NPC.defense = 0;
			NPC.lifeMax = 1000;
			NPC.knockBackResist = 0f;

			NPC.dontTakeDamage = true;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.npcSlots = 0f;
			NPC.value = 0;
		}

		public override void AI() {
			int p = (int)ParentIndex;
			if (p < 0 || p >= Main.maxNPCs || !Main.npc[p].active
				|| Main.npc[p].type != ModContent.NPCType<GuardiaoEsquecido>()) {
				Vanish();
				return;
			}
			NPC parent = Main.npc[p];
			float side = Side < 0f ? -1f : 1f;

			float t = Main.GameUpdateCount * 0.035f + side * 2.3f;

			// RITUAL DE TRANSFORMAÇÃO: quando o corpo entra na cerimônia, o pilar
			// solta a flutuação e FINCA no chão a uma lateral do corpo — um à
			// esquerda, outro à direita, com o Guardião de pé entre eles. É dele
			// que os arcos de energia do ritual partem (ver TransformState).
			bool ritual = parent.ai[0] == GuardiaoEsquecido.TransformStateValue;
			Vector2 anchor;
			if (ritual) {
				float plantX = parent.Center.X + side * 110f * parent.scale;
				float groundY = GuardiaoEsquecido.GroundYUnder(new Vector2(plantX, parent.Bottom.Y));
				anchor = new Vector2(plantX, groundY - NPC.height * NPC.scale * 0.5f + 8f);
			}
			else {
				// Flutua mais afastado e mais alto que as mãos (offset escalado pelo pai).
				anchor = parent.Center + new Vector2(
					side * (132f + 8f * (float)System.Math.Sin(t * 0.6f)),
					-52f + (float)System.Math.Sin(t) * 12f) * parent.scale;
			}

			// No ritual o assentamento é firme: chega rápido e crava na vertical.
			NPC.Center += (anchor - NPC.Center) * (ritual ? 0.28f : 0.16f);
			NPC.velocity = Vector2.Zero;
			if (ritual)
				NPC.rotation *= 0.6f;
			else
				NPC.rotation = (float)System.Math.Sin(t * 0.4f) * 0.05f * side;

			bool fase2 = parent.life < parent.lifeMax * 0.5f;
			if (fase2 && Main.netMode != NetmodeID.Server && Main.rand.NextBool(20)) {
				// Fagulha de runa: energia subindo pela face do pilar.
				Dust d = Dust.NewDustPerfect(
					NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)),
					DustID.BlueCrystalShard, new Vector2(0f, -1.2f), 110, default, 0.9f);
				d.noGravity = true;
			}

			float glow = fase2 ? 0.45f : 0.18f;
			Lighting.AddLight(NPC.Center, 0.30f * glow, 0.08f * glow, 0.55f * glow);
		}

		public override void FindFrame(int frameHeight) {
			// Runas piscam: devagar na fase 1, frenético na fase 2.
			int p = (int)ParentIndex;
			bool fase2 = p >= 0 && p < Main.maxNPCs && Main.npc[p].active
				&& Main.npc[p].life < Main.npc[p].lifeMax * 0.5f;
			int rate = fase2 ? 4 : 14;

			NPC.frameCounter++;
			if (NPC.frameCounter >= rate) {
				NPC.frameCounter = 0;
				NPC.frame.Y += frameHeight;
				if (NPC.frame.Y >= Main.npcFrameCount[Type] * frameHeight)
					NPC.frame.Y = 0;
			}
		}

		private void Vanish() {
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height,
					i % 2 == 0 ? DustID.Stone : DustID.BlueCrystalShard,
					Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-2f, 0.5f), 120, default, 1.1f);
			}
			NPC.active = false;
			NPC.netUpdate = true;
		}
	}
}
