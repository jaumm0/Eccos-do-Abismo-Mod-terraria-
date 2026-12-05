using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.UI
{
    public class GuardiaoCelestialBar : ModBossBar
    {
        public override bool PreDraw(SpriteBatch spriteBatch, NPC npc, ref BossBarDrawParams drawParams) {
            Texture2D frame = ModContent.Request<Texture2D>(Texture).Value;
            Texture2D fill = ModContent.Request<Texture2D>(Texture + "_Fill").Value;
            float ratio = MathHelper.Clamp(drawParams.Life / drawParams.LifeMax, 0, 1);
            Vector2 topLeft = drawParams.BarCenter - frame.Size() / 2;
            spriteBatch.Draw(frame, topLeft, Color.White);
            if (ratio > 0) {
                Rectangle destination = new Rectangle((int)topLeft.X + 29, (int)topLeft.Y + 19, (int)(306 * ratio), 14);
                Rectangle source = new Rectangle(0, 0, System.Math.Max(1, (int)(fill.Width * ratio)), fill.Height);
                spriteBatch.Draw(fill, destination, source, Color.White);
            }
            // The centre gem marks the 50% transformation threshold.
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(pixel, new Rectangle((int)topLeft.X + 181, (int)topLeft.Y + 18, 2, 16), new Rectangle(0, 0, 1, 1), new Color(255, 239, 170));
            bool phase2 = npc.ModNPC is NPCs.Bosses.GuardiaoCelestial boss && boss.Celestial;
            string label = Language.GetTextValue("Mods.EcosDoAbismo.CelestialUI." + (phase2 ? "Phase2" : "Phase1"));
            Utils.DrawBorderString(spriteBatch, npc.FullName + " — " + label, drawParams.BarCenter + new Vector2(0, -39),
                new Color(255, 227, 160), 0.75f, 0.5f);
            if (drawParams.ShowText)
                Utils.DrawBorderString(spriteBatch, $"{(int)drawParams.Life} / {(int)drawParams.LifeMax}",
                    drawParams.BarCenter + new Vector2(0, 23), Color.White, 0.65f, 0.5f);
            return false;
        }
    }
}
