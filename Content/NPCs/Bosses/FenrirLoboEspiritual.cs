using EcosDoAbismo.Content.NPCs.Bosses;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Lobo Espiritual: alma de caça do Fenrir, arrancada do próprio pelo no
	/// UIVO FINAL. Espírito de gelem que flutua, persegue em arcos e ATROPELA
	/// o jogador em arrancadas. Morre junto com a caçada (quando Fenrir cai).
	/// </summary>
	public class FenrirLoboEspiritual : ModNPC
	{
		private const int DashWarning = 136;
		public const int FrameW = 60;
		public const int FrameH = 52;

		private static Asset<Texture2D> _texSheet;

		// Estados simples (NPC.ai[0]): 0 flutuando, 1 arrancada.
		private ref float Mode => ref NPC.ai[0];
		private ref float Timer => ref NPC.ai[1];

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1; // desenho próprio: sheet cortada no PreDraw
			_texSheet = ModContent.Request<Texture2D>(
				"EcosDoAbismo/Content/NPCs/Fimbulwinter/Animation/FenrirLoboEspiritual", AssetRequestMode.ImmediateLoad);

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() {
				Hide = true // espírito da caçada: não entra no bestiário por conta própria
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
		}

		public override void SetDefaults() {
			NPC.width = 48;
			NPC.height = 40;
			NPC.scale = 1.1f;
			NPC.aiStyle = -1;

			NPC.damage = 90;
			NPC.defense = 40;
			NPC.lifeMax = 3000;
			NPC.knockBackResist = 0f;

			NPC.npcSlots = 2f;
			NPC.noGravity = true;
			NPC.noTileCollide = true; // espírito: atravessa o terreno

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = 0f; // sem loot próprio: o espírito não deixa presa
			NPC.lavaImmune = true;
		}

		public override void AI() {
			// Manifestação: o espírito FADE-IN do vazio.
			if (NPC.alpha > 0) {
				NPC.alpha -= 8;
				if (NPC.alpha < 0)
					NPC.alpha = 0;
			}

			// Sem o caçador, a caçada termina: o espírito se desfaz.
			if (!NPC.AnyNPCs(ModContent.NPCType<Fenrir>()))
				NPC.timeLeft = System.Math.Min(NPC.timeLeft, 90);
			else
				NPC.timeLeft = 300;

			NPC.TargetClosest(faceTarget: true);
			Player player = Main.player[NPC.target];
			Timer++;

			if (player.dead || !player.active) {
				NPC.velocity *= 0.95f;
				return;
			}

			// Luz fria fraca do espírito.
			if (Main.netMode != NetmodeID.Server) {
				float glow = 0.5f + 0.2f * (float)System.Math.Sin(Main.GameUpdateCount * 0.1f);
				Lighting.AddLight(NPC.Center, 0.1f * glow, 0.25f * glow, 0.45f * glow);
			}

			// Poeira de neve no rastro.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(NPC.Center, DustID.Snow,
					Main.rand.NextVector2Circular(0.6f, 0.6f), 110, default, 1.1f);
				d.noGravity = true;
			}

			NPC.spriteDirection = NPC.direction;

			if (Mode == 0f) {
				// Flutuação: orbita o jogador em arco largo, sempre perto.
				float hoverAngle = Main.GameUpdateCount * 0.04f + NPC.whoAmI * 2.1f;
				Vector2 hover = player.Center + new Vector2(
					(float)System.Math.Cos(hoverAngle) * 160f,
					-60f + (float)System.Math.Sin(hoverAngle) * 90f);

				NPC.velocity += (hover - NPC.Center) * 0.002f;
				NPC.velocity *= 0.97f;
				if (NPC.velocity.Length() > 5f)
					NPC.velocity = Vector2.Normalize(NPC.velocity) * 5f;

				// A cada ~2,5s: arrancada.
				if (Timer > 150f) {
					Mode = 1f;
					Timer = 0f;
					Vector2 dir = Vector2.Normalize(player.Center - NPC.Center);
					NPC.velocity = dir * 13f;
					SoundEngine.PlaySound(SoundID.Item84 with { Volume = 0.4f, Pitch = 0.4f }, NPC.Center);
					NPC.netUpdate = true;
				}
			}
			else {
				// Arrancada: linha reta, desacelerando; depois volta a flutuar.
				NPC.velocity *= 0.97f;
				if (Timer > 30f) {
					Mode = 0f;
					Timer = 0f;
					NPC.netUpdate = true;
				}
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			int frame = Mode == 1f ? Timer < 8f ? 6 : Timer < 19f ? 7 : 8
				: Timer >= DashWarning ? 5 : 1 + (int)(Main.GameUpdateCount / 6 % 4);
			Rectangle src = new Rectangle(0, frame * FrameH, FrameW, FrameH);

			// A arte olha para a DIREITA (mesma convenção do Fenrir).
			SpriteEffects effects = NPC.spriteDirection == -1
				? SpriteEffects.FlipHorizontally
				: SpriteEffects.None;

			Vector2 pos = NPC.Center - screenPos;
			Color color = drawColor * (1f - NPC.alpha / 255f);

			// Glow do espírito atrás do corpo.
			Color glow = new Color(120, 200, 255) * 0.35f;
			spriteBatch.Draw(_texSheet.Value, pos, src, glow, 0f,
				new Vector2(FrameW * 0.5f, FrameH * 0.5f), NPC.scale * 1.2f, effects, 0f);

			spriteBatch.Draw(_texSheet.Value, pos, src, color, 0f,
				new Vector2(FrameW * 0.5f, FrameH * 0.5f), NPC.scale, effects, 0f);
			return false;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			int count = NPC.life > 0 ? 3 : 15;
			for (int i = 0; i < count; i++) {
				Dust d = Dust.NewDustPerfect(
					NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)),
					DustID.BlueCrystalShard, new Vector2(hit.HitDirection, Main.rand.NextFloat(-1f, 0.5f)), 110, default, 1.1f);
				d.noGravity = true;
			}
		}
	}
}
