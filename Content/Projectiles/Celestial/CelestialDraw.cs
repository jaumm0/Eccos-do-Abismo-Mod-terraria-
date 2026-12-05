using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Celestial
{
    internal static class CelestialDraw
    {
        internal const string Path = "EcosDoAbismo/Content/Projectiles/Celestial/";
        internal static readonly Color Gold = new Color(255, 190, 48, 0);

        internal static bool BossAlive(float index) => index >= 0 && index < Main.maxNPCs
            && Main.npc[(int)index].active
            && Main.npc[(int)index].type == ModContent.NPCType<NPCs.Bosses.GuardiaoCelestial>();

        internal static void Line(SpriteBatch batch, Vector2 start, Vector2 end, Color color, float width = 2f) {
            Vector2 delta = end - start;
            batch.Draw(TextureAssets.MagicPixel.Value, start, new Rectangle(0, 0, 1, 1), color,
                delta.ToRotation(), new Vector2(0, 0.5f), new Vector2(delta.Length(), width), SpriteEffects.None, 0);
        }

        internal static void Ring(SpriteBatch batch, Vector2 center, float radius, float flatten, Color color, float rotation = 0) {
            Texture2D texture = ModContent.Request<Texture2D>(Path + "AnelCelestial").Value;
            batch.Draw(texture, center, null, color, rotation, texture.Size() / 2,
                new Vector2(radius * 2 / texture.Width, radius * 2 * flatten / texture.Height), SpriteEffects.None, 0);
        }

        internal static void Sparkles(Vector2 position, float radius, int count) {
            if (Main.dedServ) return;
            for (int i = 0; i < count; i++) {
                Vector2 velocity = (MathHelper.TwoPi * i / count).ToRotationVector2();
                Dust dust = Dust.NewDustPerfect(position + velocity * radius, Terraria.ID.DustID.GoldFlame, velocity * 3, 80, default, 1.1f);
                dust.noGravity = true;
            }
        }

        internal static Vector2 Ground(float x, float y) {
            int tileX = Utils.Clamp((int)(x / 16), 10, Main.maxTilesX - 11);
            int tileY = Utils.Clamp((int)(y / 16) - 3, 10, Main.maxTilesY - 100);
            for (int step = 0; step < 90; step++) {
                Tile tile = Main.tile[tileX, tileY + step];
                if (tile.HasTile && !tile.IsActuated && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]))
                    return new Vector2(tileX * 16 + 8, (tileY + step) * 16);
            }
            return new Vector2(x, y + 80);
        }

        internal static float Fade(int timeLeft, int duration = 20) => MathHelper.Clamp(timeLeft / (float)duration, 0, 1);
    }
}
