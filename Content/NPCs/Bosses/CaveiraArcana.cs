using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Caveira Arcana: lacaio que sai do portal do Lich. Voa atrás do jogador com inércia
	/// (dá para correr dela) e se desfaz se o Lich não estiver mais vivo.
	/// </summary>
	public class CaveiraArcana : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true });
		}

		public override void SetDefaults() {
			NPC.width = 40;
			NPC.height = 44;
			NPC.lifeMax = 220;
			NPC.damage = 30;
			NPC.defense = 6;
			NPC.knockBackResist = 0.6f;
			NPC.aiStyle = -1;
			NPC.noGravity = NPC.noTileCollide = true;
			NPC.HitSound = SoundID.NPCHit2;
			NPC.DeathSound = SoundID.NPCDeath2;
			NPC.value = 0;
		}

		public override void AI() {
			NPC.localAI[0]++;
			if (!NPC.AnyNPCs(ModContent.NPCType<LichArcano>())) {
				// sem o mestre, a chama apaga
				if (!Main.dedServ)
					for (int i = 0; i < 20; i++)
						Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.IceTorch, 0, -2);
				NPC.active = false;
				if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
				return;
			}
			NPC.TargetClosest(false);
			Player target = Main.player[NPC.target];
			Vector2 goal = target.Center + new Vector2(0, -40 + 20 * (float)System.Math.Sin(NPC.localAI[0] * 0.05f));
			Vector2 desired = (goal - NPC.Center).SafeNormalize(Vector2.Zero) * 6.5f;
			NPC.velocity = (NPC.velocity * 35f + desired) / 36f;
			if (!Main.dedServ) {
				Lighting.AddLight(NPC.Center, 0.1f, 0.3f, 0.7f);
				if (Main.rand.NextBool(4)) {
					Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height / 2, DustID.IceTorch, 0, -1.5f, 100);
					d.noGravity = true;
				}
			}
		}

		public override void FindFrame(int frameHeight) {
			LichSheet s = LichSheets.CaveiraArcana;
			NPC.frame = s.Source(s.FrameAt(NPC.localAI[0]));
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			Texture2D tex = TextureAssets.Npc[Type].Value;
			LichSheet s = LichSheets.CaveiraArcana;
			spriteBatch.Draw(tex, NPC.Center - screenPos, s.Source(s.FrameAt(NPC.localAI[0])),
				Color.Lerp(drawColor, Color.White, 0.7f) * NPC.Opacity, 0f, s.Pivot, 1f, SpriteEffects.None, 0f);
			return false;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.dedServ) return;
			for (int i = 0; i < (NPC.life <= 0 ? 25 : 4); i++)
				Dust.NewDust(NPC.position, NPC.width, NPC.height, NPC.life <= 0 ? DustID.Bone : DustID.IceTorch, hit.HitDirection * 2, -2);
		}
	}
}
