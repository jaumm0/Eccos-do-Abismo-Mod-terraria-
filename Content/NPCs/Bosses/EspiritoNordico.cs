using System;
using EcosDoAbismo.Content.Projectiles.Jormund;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
    public class EspiritoNordico : ModNPC
    {
        public override void SetStaticDefaults() { Main.npcFrameCount[Type]=4; NPCID.Sets.NPCBestiaryDrawOffset.Add(Type,new NPCID.Sets.NPCBestiaryDrawModifiers{Hide=true}); }
        public override void SetDefaults() { NPC.width=42; NPC.height=72; NPC.lifeMax=500; NPC.damage=34; NPC.defense=8; NPC.knockBackResist=.1f; NPC.noGravity=true; NPC.noTileCollide=true; NPC.aiStyle=-1; NPC.npcSlots=0; }
        public override bool CheckActive()=>false;
        public override bool CanHitPlayer(Player target,ref int cooldownSlot)=>true;
        public override void AI(){
            int boss=(int)NPC.ai[0]; if(boss<0||boss>=Main.maxNPCs||!Main.npc[boss].active||Main.npc[boss].type!=ModContent.NPCType<Jormund>()){NPC.active=false;return;}
            NPC.ai[2]++; NPC.TargetClosest(false); if(!NPC.HasValidTarget)return; Player p=Main.player[NPC.target]; Vector2 d=p.Center-NPC.Center; NPC.velocity=Vector2.Lerp(NPC.velocity,d.SafeNormalize(Vector2.Zero)*Math.Min(7,d.Length()*.04f),.05f); NPC.rotation=NPC.velocity.X*.02f;
            if(Main.netMode!=NetmodeID.MultiplayerClient&&NPC.ai[2]>50&&((int)NPC.ai[2]+(int)NPC.ai[1]*17)%110==0){Vector2 aim=d.SafeNormalize(Vector2.UnitX);Projectile.NewProjectile(NPC.GetSource_FromAI(),NPC.Center,aim*6,ModContent.ProjectileType<LancaDeGeloJormund>(),20,1,Main.myPlayer,0,boss);}
            if(!Main.dedServ)Lighting.AddLight(NPC.Center,.04f,.18f,.4f);
        }
        public override void FindFrame(int frameHeight)=>NPC.frame.Y=Utils.Clamp((int)NPC.ai[1],0,3)*frameHeight;
        public override bool PreDraw(SpriteBatch sb,Vector2 screenPos,Color drawColor){Texture2D t=TextureAssets.Npc[Type].Value;sb.Draw(t,NPC.Center-screenPos,NPC.frame,Color.White,0,new Vector2(64,79),1f,SpriteEffects.None,0);return false;}
    }
}
