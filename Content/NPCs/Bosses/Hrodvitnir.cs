using EcosDoAbismo.Content.Items.Hrodvitnir;
using EcosDoAbismo.Content.Projectiles.Hrodvitnir;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class Hrodvitnir : ModNPC
    {
        // ai: estado, relógio, sequência de ataques, fase despertada.
        private int State => (int)NPC.ai[0];
        private int Time => (int)NPC.ai[1];
        private bool Awakened => NPC.ai[3] != 0;
        private bool Authority => Main.netMode != NetmodeID.MultiplayerClient;

        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 8;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frozen] = true;
        }

        public override void SetDefaults() {
            NPC.width = 96;
            NPC.height = 132;
            NPC.lifeMax = 6500;
            NPC.damage = 30;
            NPC.defense = 14;
            NPC.knockBackResist = 0;
            NPC.boss = true;
            NPC.npcSlots = 10f;
            NPC.aiStyle = -1;
            NPC.noGravity = NPC.noTileCollide = true;
            NPC.value = Item.buyPrice(gold: 3);
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.72f * balance * bossAdjustment);
            NPC.damage = (int)(NPC.damage * 0.80f);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
            entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow);
            entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.Bestiary.Hrodvitnir"));
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) =>
            State == 2 && Time >= 46 && Time < 72;

        private void ChangeState(int state) {
            if (!Authority) return;
            NPC.ai[0] = state;
            NPC.ai[1] = 0;
            NPC.netUpdate = true;
        }

        public override void AI() {
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead || Vector2.DistanceSquared(target.Center, NPC.Center) > 3600f * 3600f) {
                NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(0, -12), 0.05f);
                NPC.EncourageDespawn(60);
                return;
            }
            NPC.timeLeft = 600;
            NPC.ai[1]++;
            if (State != 2 || Time < 46)
                NPC.direction = NPC.spriteDirection = target.Center.X < NPC.Center.X ? -1 : 1;

            if (Authority && !Awakened && NPC.life < NPC.lifeMax / 2) {
                NPC.ai[3] = 1;
                ChangeState(4);
            }

            if (State == 0) {
                Vector2 destination = target.Center + new Vector2(-NPC.direction * 280, -150);
                Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * (Awakened ? 6f : 4.5f);
                if (Vector2.DistanceSquared(destination, NPC.Center) < 1600) desired *= 0.25f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.045f);
                if (Time >= (Awakened ? 65 : 100) && Authority) {
                    int next = 1 + (int)NPC.ai[2] % 3;
                    NPC.ai[2]++;
                    ChangeState(next);
                }
            }
            else if (State == 1) {
                NPC.velocity *= 0.92f;
                // Braço levantado por 45 quadros antes do arremesso.
                if (Time == 46 && Authority) {
                    Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
                    for (int i = 0; i < (Awakened ? 3 : 1); i++) {
                        float angle = Awakened ? (i - 1) * 0.24f : 0;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, aim.RotatedBy(angle) * 10f,
                            ModContent.ProjectileType<MachadoDoCarcereiro>(), 16, 2, Main.myPlayer, 0, NPC.whoAmI);
                    }
                }
                if (Time >= 130) ChangeState(0);
            }
            else if (State == 2) {
                if (Time <= 45) NPC.velocity *= 0.88f;
                if (Time == 46 && Authority) {
                    NPC.velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * (Awakened ? 16f : 13f);
                    NPC.netUpdate = true;
                }
                if (Time >= 72) NPC.velocity *= 0.86f;
                if (Time >= 100) ChangeState(0);
            }
            else if (State == 3) {
                NPC.velocity *= 0.92f;
                if (Time == 1 && Authority) {
                    int count = Awakened ? 7 : 5;
                    for (int i = 0; i < count; i++) {
                        float x = target.Center.X + (i - count / 2) * 100;
                        Vector2 floor = FindFloor(x, target.Bottom.Y);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), floor, Vector2.Zero,
                            ModContent.ProjectileType<SeloDeGeada>(), 18, 2, Main.myPlayer, 0, NPC.whoAmI);
                    }
                }
                if (Time >= 120) ChangeState(0);
            }
            else {
                // Despertar: pausa sem dano para o jogador reconhecer a segunda fase.
                NPC.velocity *= 0.92f;
                if (Time >= 90) ChangeState(0);
            }

            if (!Main.dedServ) {
                Lighting.AddLight(NPC.Center, Awakened ? 0.25f : 0.08f, 0.42f, 0.65f);
                if (Time == 46 && (State == 1 || State == 2))
                    SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                if (State == 4 && Time == 1) SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                if (Main.rand.NextBool(State == 4 ? 1 : 5)) {
                    Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.IceTorch, 0, -1, 100);
                    dust.noGravity = true;
                }
            }
        }

        private static Vector2 FindFloor(float worldX, float feetY) {
            int x = Utils.Clamp((int)(worldX / 16), 10, Main.maxTilesX - 11);
            int y = Utils.Clamp((int)(feetY / 16) - 4, 10, Main.maxTilesY - 90);
            for (int step = 0; step < 80; step++) {
                Tile tile = Main.tile[x, y + step];
                if (tile.HasTile && !tile.IsActuated && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]))
                    return new Vector2(x * 16 + 8, (y + step) * 16);
            }
            return new Vector2(x * 16 + 8, feetY + 80);
        }

        public override void FindFrame(int frameHeight) {
            int frame = State == 0 ? (int)(NPC.frameCounter++ / 9) % 4 :
                State == 1 ? (Time < 46 ? 4 : 5) : State == 2 ? (Time < 46 ? 4 : 6) : 7;
            NPC.frame.Y = frame * frameHeight;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            SpriteEffects flip = NPC.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 pos = NPC.Center - screenPos;
            Vector2 origin = NPC.frame.Size() / 2;
            spriteBatch.Draw(texture, pos, NPC.frame, Color.Lerp(drawColor, Color.White, 0.35f), 0, origin, 1f, flip, 0);
            if (Awakened || State == 4)
                spriteBatch.Draw(texture, pos, NPC.frame, new Color(45, 115, 155, 0) * 0.25f, 0, origin, 1f, flip, 0);
            if (State == 2 && Time < 46 && NPC.HasValidTarget) {
                Vector2 delta = Main.player[NPC.target].Center - NPC.Center;
                // Linha de aviso; não representa um projétil que causa dano.
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, pos, new Rectangle(0,0,1,1),
                    new Color(95, 205, 255, 0) * 0.6f, delta.ToRotation(), Vector2.Zero,
                    new Vector2(delta.Length(), 2), SpriteEffects.None, 0);
            }
            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDoCarcereiro>()));
            npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ModContent.ItemType<QuebraGeada>()));
        }

        public override void OnKill() {
            if (!Authority) return;
            DownedBossSystem.downedHrodvitnir = true;
            if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
        }

        public override void HitEffect(NPC.HitInfo hit) {
            if (Main.dedServ) return;
            for (int i = 0; i < (NPC.life <= 0 ? 70 : 5); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.IceTorch, hit.HitDirection * 2, -2);
        }
    }
}
