using System;
using EcosDoAbismo.Content.Items.Celestial;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Projectiles.Celestial;
using EcosDoAbismo.Content.Systems;
using EcosDoAbismo.Content.UI;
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
    public class GuardiaoCelestial : ModNPC
    {
        // Synced NPC.ai slots: state, timer, attack sequence, phase.
        private const int Hover = 0, Orbs = 1, Slash = 2, Impact = 3, Summon = 4,
            Radial = 5, Rays = 6, Charge = 7, Transform = 8;
        private static readonly int[] FirstSequence = { Orbs, Slash, Impact, Summon };
        private static readonly int[] SecondSequence = { Radial, Rays, Charge, Orbs, Slash, Impact, Summon };
        private int State => (int)NPC.ai[0];
        private int Time => (int)NPC.ai[1];
        public bool Celestial => NPC.ai[3] != 0;
        private bool Authority => Main.netMode != NetmodeID.MultiplayerClient;
        private bool Dashing => State == Charge && Time >= 51 && Time < 77;

        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 8;
            NPCID.Sets.TrailCacheLength[Type] = 8;
            NPCID.Sets.TrailingMode[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers {
                PortraitScale = 0.6f, Scale = 0.6f
            });
        }

        public override void SetDefaults() {
            NPC.width = 72;
            NPC.height = 138;
            NPC.lifeMax = 36000;
            NPC.damage = 70;
            NPC.defense = 28;
            NPC.knockBackResist = 0;
            NPC.boss = true;
            NPC.npcSlots = 10;
            NPC.aiStyle = -1;
            NPC.noGravity = NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.value = Item.buyPrice(gold: 12);
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.BossBar = ModContent.GetInstance<GuardiaoCelestialBar>();
            Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance * bossAdjustment);
            NPC.damage = (int)(NPC.damage * 0.8f);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
            entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow);
            entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.Bestiary.GuardiaoCelestial"));
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => Dashing;
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

        private void ChangeState(int state) {
            if (!Authority) return;
            NPC.ai[0] = state;
            NPC.ai[1] = 0;
            NPC.netUpdate = true;
        }

        private void Shoot<T>(Vector2 position, Vector2 velocity, int damage, float variant = 0) where T : ModProjectile {
            if (Authority)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), position, velocity, ModContent.ProjectileType<T>(),
                    damage, 1, Main.myPlayer, 0, NPC.whoAmI, variant);
        }

        private void MoveTo(Vector2 destination, float speed) {
            Vector2 delta = destination - NPC.Center;
            Vector2 desired = delta.SafeNormalize(Vector2.Zero) * Math.Min(speed, delta.Length() * 0.04f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.065f);
        }

        public override void AI() {
            NPC.TargetClosest(false);
            if (!NPC.HasValidTarget || Vector2.DistanceSquared(Main.player[NPC.target].Center, NPC.Center) > 4000f * 4000f) {
                NPC.dontTakeDamage = true;
                NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(0, -14), 0.045f);
                NPC.EncourageDespawn(60);
                // Clear all encounter hazards immediately when the encounter ends.
                if (Authority) ClearEncounter();
                return;
            }
            Player target = Main.player[NPC.target];
            NPC.timeLeft = 600;
            NPC.ai[1]++;
            NPC.dontTakeDamage = State == Transform;
            if (!Dashing)
                NPC.direction = NPC.spriteDirection = target.Center.X < NPC.Center.X ? -1 : 1;

            if (Authority && !Celestial && NPC.life <= NPC.lifeMax / 2) {
                NPC.ai[3] = 1;
                NPC.ai[2] = 0;
                ClearEncounter();
                ChangeState(Transform);
                NPC.dontTakeDamage = true;
            }

            switch (State) {
                case Hover:
                    MoveTo(target.Center + new Vector2(-NPC.direction * 300, -175), Celestial ? 8 : 5.5f);
                    if (Time >= (Celestial ? 52 : 90) && Authority) {
                        int[] sequence = Celestial ? SecondSequence : FirstSequence;
                        int attack = sequence[(int)NPC.ai[2] % sequence.Length];
                        NPC.ai[2]++;
                        ChangeState(attack);
                    }
                    break;
                case Orbs:
                    NPC.velocity *= 0.94f;
                    int interval = Celestial ? 14 : 22;
                    if (Time >= 46 && Time < 46 + interval * 4 && (Time - 46) % interval == 0) {
                        int shot = (Time - 46) / interval;
                        Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
                        Shoot<OrbeCelestial>(NPC.Center + aim * 55, aim * (Celestial ? 9 : 7), 30, shot);
                        if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.65f }, NPC.Center);
                    }
                    if (Time >= 46 + interval * 4 + 28) ChangeState(Hover);
                    break;
                case Slash:
                    NPC.velocity *= 0.90f;
                    if (Time == 51) {
                        Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
                        Shoot<CorteCelestial>(NPC.Center + aim * 65, aim * (Celestial ? 11 : 8), 38);
                        if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                    }
                    if (Time >= 110) ChangeState(Hover);
                    break;
                case Impact:
                    NPC.velocity *= 0.88f;
                    if (Time == 1) {
                        Vector2 floor = CelestialDraw.Ground(target.Center.X, target.Bottom.Y);
                        Shoot<CirculoCelestial>(floor, Vector2.Zero, 34);
                        for (int i = -2; i <= 2; i++)
                            Shoot<RaioCelestial>(CelestialDraw.Ground(floor.X + i * 108, floor.Y), Vector2.Zero, 36, 65);
                    }
                    if (Time >= 132) ChangeState(Hover);
                    break;
                case Summon:
                    NPC.velocity *= 0.92f;
                    if (Time == 61 && Authority) {
                        int count = 0;
                        bool[] occupied = new bool[4];
                        for (int i = 0; i < Main.maxNPCs; i++)
                            if (Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<ServoCelestial>()
                                && (int)Main.npc[i].ai[0] == NPC.whoAmI) {
                                count++;
                                occupied[Utils.Clamp((int)Main.npc[i].ai[1], 0, 3)] = true;
                            }
                        for (int slot = 0; slot < 4 && count < 4; slot++) {
                            if (occupied[slot]) continue;
                            Vector2 point = NPC.Center + new Vector2((slot - 1.5f) * 95, slot % 2 == 0 ? 95 : -30);
                            int id = NPC.NewNPC(NPC.GetSource_FromAI(), (int)point.X, (int)point.Y,
                                ModContent.NPCType<ServoCelestial>(), ai0: NPC.whoAmI, ai1: slot);
                            if (id < Main.maxNPCs) { Main.npc[id].netUpdate = true; count++; }
                        }
                    }
                    if (Time == 61) CelestialDraw.Sparkles(NPC.Center, 115, 32);
                    if (Time >= 120) ChangeState(Hover);
                    break;
                case Radial:
                    NPC.velocity *= 0.9f;
                    if (Time == 61 || Time == 101 || Time == 141) {
                        float offset = (Time - 61) / 40 * MathHelper.Pi / 16;
                        for (int i = 0; i < 16; i++) {
                            Vector2 direction = (MathHelper.TwoPi * i / 16 + offset).ToRotationVector2();
                            Shoot<OrbeCelestial>(NPC.Center + direction * 48, direction * 6.5f, 28);
                        }
                        if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.7f }, NPC.Center);
                    }
                    if (Time >= 180) ChangeState(Hover);
                    break;
                case Rays:
                    NPC.velocity *= 0.9f;
                    if (Time == 1 || Time == 76) {
                        Vector2 floor = CelestialDraw.Ground(target.Center.X, target.Bottom.Y);
                        Shoot<CirculoCelestial>(floor, Vector2.Zero, 0, 1);
                        for (int i = -3; i <= 3; i++) {
                            // A different safe lane on the second wave; each column has its own warning.
                            if (i == (Time == 1 ? 0 : 1)) continue;
                            Shoot<RaioCelestial>(CelestialDraw.Ground(floor.X + i * 92, floor.Y), Vector2.Zero, 36, 54);
                        }
                    }
                    if (Time >= 186) ChangeState(Hover);
                    break;
                case Charge:
                    if (Time <= 50) NPC.velocity *= 0.9f;
                    if (Time == 51 && Authority) {
                        NPC.velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 23;
                        NPC.netUpdate = true;
                    }
                    if (Time == 51 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
                    if (Time >= 77) NPC.velocity *= 0.85f;
                    if (Time >= 108) ChangeState(Hover);
                    break;
                case Transform:
                    NPC.velocity *= 0.93f;
                    if (Time == 1 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                    if (Time == 45 || Time == 85) CelestialDraw.Sparkles(NPC.Center, 95, 48);
                    if (Time >= 120) ChangeState(Hover);
                    break;
            }

            NPC.rotation = Dashing ? MathHelper.Clamp(NPC.velocity.Y * 0.009f, -0.2f, 0.2f) : 0;
            if (!Main.dedServ) {
                Lighting.AddLight(NPC.Center, 0.8f, 0.48f, 0.10f);
                if (Main.rand.NextBool(Celestial ? 3 : 7)) {
                    Dust dust = Dust.NewDustDirect(NPC.position - new Vector2(30, 25), NPC.width + 60, NPC.height + 50,
                        DustID.GoldFlame, 0, -1, 110, default, 0.8f);
                    dust.noGravity = true;
                }
            }
        }

        private void ClearEncounter() {
            if (!Authority) return;
            for (int i = 0; i < Main.maxProjectiles; i++) {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && (int)projectile.ai[1] == NPC.whoAmI
                    && projectile.ModProjectile is CelestialProjectile) projectile.Kill();
            }
            for (int i = 0; i < Main.maxNPCs; i++) {
                NPC servant = Main.npc[i];
                if (servant.active && servant.type == ModContent.NPCType<ServoCelestial>() && (int)servant.ai[0] == NPC.whoAmI) {
                    servant.active = false;
                    if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: i);
                }
            }
        }

        public override void FindFrame(int frameHeight) {
            int frame;
            bool secondForm = Celestial && (State != Transform || Time >= 45);
            if (secondForm) frame = Dashing ? 7 : NPC.velocity.LengthSquared() > 5 ? 6 : 5;
            else if (Math.Abs(NPC.velocity.Y) > 2.2f && Math.Abs(NPC.velocity.Y) > Math.Abs(NPC.velocity.X))
                frame = NPC.velocity.Y < 0 ? 3 : 4;
            else frame = NPC.velocity.X > 1.6f ? 1 : NPC.velocity.X < -1.6f ? 2 : 0;
            NPC.frame.Y = frame * frameHeight;
            NPC.frameCounter++;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
            Texture2D texture = Dashing ? ModContent.Request<Texture2D>(Texture + "_Charge").Value : TextureAssets.Npc[Type].Value;
            Rectangle source = Dashing ? texture.Bounds : NPC.frame;
            Vector2 position = NPC.Center - screenPos + new Vector2(0, (float)Math.Sin(NPC.frameCounter * 0.055f) * 2);
            int pose = NPC.frame.Y / 288;
            bool faceLeft = Dashing ? NPC.spriteDirection < 0 : pose == 6 && NPC.velocity.X < 0;
            SpriteEffects flip = faceLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = new Vector2(Dashing ? 256 : 128, 144);
            if (Dashing) {
                for (int i = NPC.oldPos.Length - 1; i > 0; i--)
                    spriteBatch.Draw(texture, NPC.oldPos[i] + NPC.Size / 2 - screenPos, source,
                        new Color(255, 186, 50, 0) * (0.2f * (1 - i / (float)NPC.oldPos.Length)), NPC.rotation, origin, NPC.scale, flip, 0);
            }
            if (State == Transform) {
                float pulse = (float)Math.Sin(MathHelper.Pi * Time / 120f);
                CelestialDraw.Ring(spriteBatch, position, 85 + Time * 0.55f, 1, CelestialDraw.Gold * pulse, Time * 0.018f);
            }
            // Reference colours remain readable underground, without washing out the charcoal armour.
            spriteBatch.Draw(texture, position, source, Color.White, NPC.rotation, origin, NPC.scale, flip, 0);
            if (State != Hover && Time <= 50 && State != Transform) {
                float power = 0.25f + Time / 75f;
                Vector2 halo = position - new Vector2(0, 53);
                CelestialDraw.Ring(spriteBatch, halo, 38 + (float)Math.Sin(Time * 0.14f) * 3, 1, CelestialDraw.Gold * power);
                if ((State == Charge || State == Slash) && NPC.HasValidTarget) {
                    Vector2 aim = (Main.player[NPC.target].Center - NPC.Center).SafeNormalize(Vector2.UnitX);
                    CelestialDraw.Line(spriteBatch, position + aim * 65, position + aim * 620, CelestialDraw.Gold * 0.38f, 2);
                }
            }
            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<TesouroCelestial>()));
            npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ModContent.ItemType<NucleoCelestial>()));
            npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ModContent.ItemType<FragmentoDaIluminacao>(), 1, 18, 26));
        }

        public override void OnKill() {
            if (!Authority) return;
            ClearEncounter();
            DownedBossSystem.downedGuardiaoCelestial = true;
            if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
        }

        public override void HitEffect(NPC.HitInfo hit) {
            if (NPC.life <= 0) CelestialDraw.Sparkles(NPC.Center, 85, 70);
            else CelestialDraw.Sparkles(NPC.Center, 24, 4);
        }
    }
}
