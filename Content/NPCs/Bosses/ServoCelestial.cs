using System;
using EcosDoAbismo.Content.Projectiles.Celestial;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
    public class ServoCelestial : ModNPC
    {
        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
        }
        public override void SetDefaults() {
            NPC.width = 30;
            NPC.height = 62;
            NPC.lifeMax = 700;
            NPC.damage = 0;
            NPC.defense = 14;
            NPC.knockBackResist = 0.2f;
            NPC.noGravity = NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 0;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CheckActive() => false;
        public override void AI() {
            if (!CelestialDraw.BossAlive(NPC.ai[0]) || NPC.ai[2] > 660) {
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    NPC.active = false;
                    if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                }
                return;
            }
            NPC boss = Main.npc[(int)NPC.ai[0]];
            NPC.target = boss.target;
            NPC.ai[2]++;
            if (!NPC.HasValidTarget) return;
            int slot = (int)NPC.ai[1];
            Vector2 destination = boss.Center + new Vector2((slot - 1.5f) * 112,
                slot % 2 == 0 ? 100 : -35) + new Vector2(0, (float)Math.Sin(NPC.ai[2] * 0.04f + slot) * 10);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (destination - NPC.Center) * 0.04f, 0.08f);
            int interval = boss.ai[3] != 0 ? 100 : 130;
            if (NPC.ai[2] > 70 && ((int)NPC.ai[2] + slot * 19) % interval == 0) {
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    Vector2 aim = (Main.player[NPC.target].Center - NPC.Center).SafeNormalize(Vector2.UnitY);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, aim * 6,
                        ModContent.ProjectileType<OrbeCelestial>(), 22, 1, Main.myPlayer, 0, boss.whoAmI);
                }
                if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.3f }, NPC.Center);
            }
            if (!Main.dedServ) Lighting.AddLight(NPC.Center, 0.45f, 0.28f, 0.03f);
        }
        public override void FindFrame(int frameHeight) => NPC.frame.Y = Utils.Clamp((int)NPC.ai[1], 0, 3) * frameHeight;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
            float fade = MathHelper.Clamp(NPC.ai[2] / 25f, 0, 1) * MathHelper.Clamp((660-NPC.ai[2]) / 25f, 0, 1);
            Vector2 center = NPC.Center - screenPos;
            CelestialDraw.Ring(spriteBatch, center + new Vector2(0, 48), 35, 0.22f, CelestialDraw.Gold * fade * 0.7f);
            spriteBatch.Draw(TextureAssets.Npc[Type].Value, center, NPC.frame, Color.White * fade,
                0, new Vector2(32, 50), NPC.scale, SpriteEffects.None, 0);
            return false;
        }
        public override void HitEffect(NPC.HitInfo hit) {
            if (NPC.life <= 0) CelestialDraw.Sparkles(NPC.Center, 25, 16);
        }
    }
}
