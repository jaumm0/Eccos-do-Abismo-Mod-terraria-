using System;
using EcosDoAbismo.Content.Items.Jormund;
using EcosDoAbismo.Content.Projectiles.Jormund;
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
    public class Jormund : ModNPC
    {
        private const int Idle=0, Axe=1, Charge=2, Ice=3, Summon=4, Blizzard=5, Transform=6;
        private int State => (int)NPC.ai[0];
        private int Time => (int)NPC.ai[1];
        private bool Phase2 => NPC.ai[3] != 0;
        private bool Authority => Main.netMode != NetmodeID.MultiplayerClient;
        private bool Dashing => State == Charge && Time >= 42 && Time < 76;

        public override void SetStaticDefaults() {
            // Folha nova: 31 poses de 256px (idle/walk/axe/jump/cast/summon/fase 2).
            Main.npcFrameCount[Type] = 31;
            NPCID.Sets.TrailCacheLength[Type] = 8;
            NPCID.Sets.TrailingMode[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frozen] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
        }

        public override void SetDefaults() {
            NPC.width=104; NPC.height=164; NPC.lifeMax=26000; NPC.damage=64; NPC.defense=20;
            NPC.knockBackResist=0f; NPC.boss=true; NPC.npcSlots=10f; NPC.aiStyle=-1;
            NPC.noGravity=true; NPC.noTileCollide=true; NPC.lavaImmune=true;
            NPC.value=Item.buyPrice(gold:8); NPC.HitSound=SoundID.NPCHit4; NPC.DeathSound=SoundID.NPCDeath14;
            Music=MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers,float balance,float bossAdjustment) {
            NPC.lifeMax=(int)(NPC.lifeMax*0.72f*balance*bossAdjustment); NPC.damage=(int)(NPC.damage*0.82f);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
            entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow);
            entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.Bestiary.Jormund"));
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => Dashing || (State==Axe && Time>=42 && Time<67);

        private void ChangeState(int state) { if (!Authority) return; NPC.ai[0]=state; NPC.ai[1]=0; NPC.netUpdate=true; }
        private static Vector2 Floor(float x,float y) {
            int tx=Utils.Clamp((int)(x/16),10,Main.maxTilesX-11), ty=Utils.Clamp((int)(y/16)-4,10,Main.maxTilesY-90);
            for(int i=0;i<80;i++){ Tile t=Main.tile[tx,ty+i]; if(t.HasTile&&!t.IsActuated&&(Main.tileSolid[t.TileType]||Main.tileSolidTop[t.TileType])) return new Vector2(tx*16+8,(ty+i)*16); }
            return new Vector2(x,y+80);
        }
        private void Shoot<T>(Vector2 pos,Vector2 vel,int damage,float ai2=0) where T:ModProjectile {
            if(Authority) Projectile.NewProjectile(NPC.GetSource_FromAI(),pos,vel,ModContent.ProjectileType<T>(),damage,2,Main.myPlayer,0,NPC.whoAmI,ai2);
        }
        private void MoveTo(Vector2 destination,float speed) { Vector2 d=destination-NPC.Center; NPC.velocity=Vector2.Lerp(NPC.velocity,d.SafeNormalize(Vector2.Zero)*Math.Min(speed,d.Length()*0.04f),0.06f); }

        public override void AI() {
            NPC.TargetClosest(false);
            if(!NPC.HasValidTarget || Main.player[NPC.target].dead || Vector2.DistanceSquared(NPC.Center,Main.player[NPC.target].Center)>3800f*3800f){ NPC.velocity=Vector2.Lerp(NPC.velocity,new Vector2(0,-12),0.05f); NPC.EncourageDespawn(60); return; }
            Player target=Main.player[NPC.target]; NPC.timeLeft=600; NPC.ai[1]++;
            if(!Dashing) NPC.direction=NPC.spriteDirection=target.Center.X<NPC.Center.X?-1:1;
            if(Authority&&!Phase2&&NPC.life<=NPC.lifeMax/2){ NPC.ai[3]=1; ClearHazards(); ChangeState(Transform); }

            switch(State){
                case Idle:
                    MoveTo(target.Center+new Vector2(-NPC.direction*260,-135),Phase2?7f:4.3f);
                    if(Time>=(Phase2?52:88)&&Authority){ int[] seq=Phase2?new[]{Axe,Ice,Charge,Blizzard,Summon}:new[]{Axe,Charge,Ice,Summon}; ChangeState(seq[(int)NPC.ai[2]%seq.Length]); NPC.ai[2]++; }
                    break;
                case Axe:
                    NPC.velocity*=0.9f;
                    if(Time==42){ Vector2 aim=(target.Center-NPC.Center).SafeNormalize(Vector2.UnitX); Shoot<MachadoJormund>(NPC.Center+aim*50,aim*(Phase2?13:10),35); if(!Main.dedServ)SoundEngine.PlaySound(SoundID.Item71,NPC.Center); }
                    if(Time>=105)ChangeState(Idle); break;
                case Charge:
                    if(Time<42)NPC.velocity*=0.88f;
                    if(Time==42&&Authority){ NPC.velocity=(target.Center-NPC.Center).SafeNormalize(Vector2.UnitX)*(Phase2?20:15); NPC.netUpdate=true; }
                    if(Time>=76)NPC.velocity*=0.86f; if(Time>=105)ChangeState(Idle); break;
                case Ice:
                    NPC.velocity*=0.92f;
                    if(Time==32){ int n=Phase2?5:3; Vector2 aim=(target.Center-NPC.Center).SafeNormalize(Vector2.UnitX); for(int i=0;i<n;i++){float a=(i-(n-1)/2f)*0.16f; Shoot<LancaDeGeloJormund>(NPC.Center+aim*50,aim.RotatedBy(a)*(Phase2?10:8),28);} if(!Main.dedServ)SoundEngine.PlaySound(SoundID.Item28,NPC.Center); }
                    if(Time>=105)ChangeState(Idle); break;
                case Summon:
                    NPC.velocity*=0.93f;
                    if(Time==26&&Authority){ for(int i=0;i<(Phase2?3:2);i++){ Vector2 p=NPC.Center+new Vector2((i-(Phase2?1:0.5f))*105,65); int id=NPC.NewNPC(NPC.GetSource_FromAI(),(int)p.X,(int)p.Y,ModContent.NPCType<EspiritoNordico>(),ai0:NPC.whoAmI,ai1:i); if(id<Main.maxNPCs)Main.npc[id].netUpdate=true; } }
                    if(Time>=116)ChangeState(Idle); break;
                case Blizzard:
                    NPC.velocity*=0.92f;
                    if(Time==28){ Vector2 p=target.Center+new Vector2(0,-40); Shoot<TempestadeDeNeve>(p,Vector2.Zero,38); for(int i=-2;i<=2;i++)Shoot<PilarDeGeloJormund>(Floor(target.Center.X+i*100,target.Bottom.Y),Vector2.Zero,34,55); }
                    if(Time>=145)ChangeState(Idle); break;
                case Transform:
                    NPC.velocity*=0.93f; if(Time==1&&!Main.dedServ)SoundEngine.PlaySound(SoundID.Roar,NPC.Center); if(Time>=110)ChangeState(Idle); break;
            }
            if(!Main.dedServ){ Lighting.AddLight(NPC.Center,0.08f,0.25f,0.55f); if(Main.rand.NextBool(Phase2?2:5)){Dust d=Dust.NewDustDirect(NPC.position,NPC.width,NPC.height,DustID.IceTorch,0,-1,100);d.noGravity=true;} }
        }

        private void ClearHazards(){ if(!Authority)return; for(int i=0;i<Main.maxProjectiles;i++){Projectile p=Main.projectile[i];if(p.active&&(int)p.ai[1]==NPC.whoAmI&&p.ModProjectile is JormundProjectile)p.Kill();} for(int i=0;i<Main.maxNPCs;i++){NPC n=Main.npc[i];if(n.active&&n.type==ModContent.NPCType<EspiritoNordico>()&&(int)n.ai[0]==NPC.whoAmI)n.active=false;} }
        // Poses na folha (256px cada): 0-4 idle, 5-10 walk, 11-16 machado,
        // 17-20 salto, 21-24 conjuração, 25 invocar, 26-30 fase 2.
        public override void FindFrame(int frameHeight) {
            int f;
            if (State == Transform) f = Time < 30 ? 25 : Time < 70 ? 30 : 26; // brado -> explosão -> assentamento
            else if (State == Axe) f = 11 + (Time < 14 ? 0 : Time < 28 ? 1 : Time < 42 ? 2 : Time < 60 ? 3 : Time < 78 ? 4 : 5); // arcos de gelo acertam em Time 42-78
            else if (State == Charge) f = Time < 42 ? 17 : Time < 76 ? 20 : 19; // agacha -> investida -> derrapagem
            else if (State == Ice) f = Time < 16 ? 21 : Time < 32 ? 22 : 24; // lanças saem em Time 32, junto com o estouro (24)
            else if (State == Summon) f = Time < 26 ? (Phase2 ? 28 : 21) : (Phase2 ? 29 : 25); // espíritos nascem em Time 26
            else if (State == Blizzard) f = Time < 28 ? 28 : 24; // tempestade nasce em Time 28; só ocorre na fase 2, mantém a forma até o disparo
            else if (Phase2) f = NPC.velocity.LengthSquared() > 0.8f ? 27 : 26;
            else if (System.Math.Abs(NPC.velocity.X) > 1.2f) f = 5 + (int)(NPC.frameCounter++ / 5) % 6;
            else f = (int)(NPC.frameCounter++ / 9) % 5;
            NPC.frame.Y = f * frameHeight;
        }
        public override bool PreDraw(SpriteBatch sb,Vector2 screenPos,Color drawColor){ Texture2D tex=TextureAssets.Npc[Type].Value; Vector2 center=NPC.Center-screenPos; Vector2 pos=NPC.Bottom-screenPos; SpriteEffects fx=NPC.spriteDirection<0?SpriteEffects.FlipHorizontally:SpriteEffects.None; bool p2Ataque=Phase2&&(State==Axe||State==Ice||State==Charge||State==Blizzard); sb.Draw(tex,pos,NPC.frame,p2Ataque?new Color(150,195,255):Color.White,0,new Vector2(128,220),1f,fx,0); if(State==Charge&&Time<42&&NPC.HasValidTarget){Vector2 d=Main.player[NPC.target].Center-NPC.Center;sb.Draw(TextureAssets.MagicPixel.Value,center,new Rectangle(0,0,1,1),new Color(80,180,255,0)*0.5f,d.ToRotation(),Vector2.Zero,new Vector2(d.Length(),3),SpriteEffects.None,0);} return false; }
        public override void ModifyNPCLoot(NPCLoot loot){ loot.Add(ItemDropRule.BossBag(ModContent.ItemType<SacoDoJormund>())); loot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(),ModContent.ItemType<MachadoDoNorte>())); }
        public override void OnKill(){if(!Authority)return;ClearHazards();DownedBossSystem.downedJormund=true;if(Main.netMode==NetmodeID.Server)NetMessage.SendData(MessageID.WorldData);}
        public override void HitEffect(NPC.HitInfo hit){if(Main.dedServ)return;for(int i=0;i<(NPC.life<=0?80:5);i++)Dust.NewDust(NPC.position,NPC.width,NPC.height,DustID.IceTorch,hit.HitDirection*2,-2);}
    }
}
