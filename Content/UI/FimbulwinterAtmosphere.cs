using System;
using System.Collections.Generic;
using EcosDoAbismo.Content.Items.Eirik;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace EcosDoAbismo.Content.UI
{
	public class FimbulwinterAtmosphere : ModSystem
	{
		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
			if (!Main.dedServ && FimbulwinterSystem.InArena(Main.LocalPlayer)) {
				bool dark = FimbulwinterSystem.FinalBoss?.Phase == 3;
				tileColor = Color.Lerp(tileColor, dark ? new Color(41, 32, 51) : new Color(85, 123, 175), dark ? .68f : .40f);
				backgroundColor = Color.Lerp(backgroundColor, dark ? new Color(9, 7, 20) : new Color(16, 38, 86), dark ? .91f : .63f);
			}
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int weatherIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Inventory");
			if (weatherIndex >= 0)
				layers.Insert(weatherIndex, new LegacyGameInterfaceLayer("Fimbulwinter: Nevasca", DrawWeather, InterfaceScaleType.UI));
			int hudIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
			if (hudIndex >= 0)
				layers.Insert(hudIndex, new LegacyGameInterfaceLayer("Fimbulwinter: Progresso", DrawHud, InterfaceScaleType.UI));
		}

		private static bool DrawWeather() {
			Player player = Main.LocalPlayer;
			if (Main.mapFullscreen || !FimbulwinterSystem.InArena(player))
				return true;
			int width = (int)Math.Ceiling(Main.screenWidth / Main.UIScale);
			int height = (int)Math.Ceiling(Main.screenHeight / Main.UIScale);
			bool lantern = player.HeldItem.ModItem is EirikWare { Name: "LanternaDoNorte" };
			Fill(new Rectangle(0, 0, width, height), lantern ? new Color(62, 114, 169) * .09f : new Color(68, 123, 182) * .22f);
			float clock = Main.GameUpdateCount % 12000;
			for (int i = 0; i < (lantern ? 52 : 106); i++) {
				float drift = .9f + (i % 8) * .22f;
				float x = (i * 117.3f + clock * drift) % (width + 20) - 10f;
				float y = (i * 95.1f + clock * (.31f + i % 5 * .18f)) % (height + 20) - 10f;
				Fill(new Rectangle((int)x, (int)y, 3 + i % 4, i % 3 == 0 ? 2 : 1), new Color(190, 225, 255) * (lantern ? .38f : .59f));
			}
			return true;
		}

		private static bool DrawHud() {
			Player player = Main.LocalPlayer;
			if (Main.hideUI || Main.mapFullscreen || !FimbulwinterSystem.InArena(player))
				return true;
			var state = player.GetModPlayer<FimbulwinterPlayer>();
			int wave = FimbulwinterSystem.Wave;
			int goal = FimbulwinterSystem.WaveGoal;
			float progress = goal > 0 ? (float)FimbulwinterSystem.Kills / goal : 0f;
			var fenrir = FimbulwinterSystem.FinalBoss;
			if (fenrir != null)
				progress = fenrir.DefeatAnimationPlaying ? 1f : 1f - fenrir.NPC.life / (float)fenrir.NPC.lifeMax;
			int width = 342;
			int x = (int)(Main.screenWidth / Main.UIScale / 2f) - width / 2;
			int y = 53;
			var panel = new Rectangle(x, y, width, 113);
			Fill(panel, new Color(13, 27, 47, 221));
			Fill(new Rectangle(x, y, width, 2), new Color(113, 201, 249, 227));
			DrawText(FimbulwinterSystem.Text("Title"), x + 12, y + 5, .88f);
			DrawText(FimbulwinterSystem.Text("WaveHud", wave,
				FimbulwinterSystem.Text(fenrir != null ? "FenrirPhase" + fenrir.Phase : "Wave" + wave)), x + 12, y + 27, .78f);
			DrawText(FimbulwinterSystem.Text("WavePercent", Math.Round(progress * 100f)), x + 12, y + 47, .68f);
			Bar(new Rectangle(x + 12, y + 64, width - 24, 5), progress, new Color(87, 174, 247));
			string key = state.Temperature <= 25f ? "Cold" : "Temperature";
			DrawText(FimbulwinterSystem.Text(key, Math.Round(state.Temperature)), x + 12, y + 78, .78f);
			Bar(new Rectangle(x + 12, y + 98, width - 24, 6), state.Temperature / 100f,
				state.Temperature <= 25f ? new Color(248, 137, 114) : new Color(119, 215, 215));
			return true;
		}

		private static void DrawText(string text, int x, int y, float scale) =>
			Utils.DrawBorderString(Main.spriteBatch, text, new Vector2(x, y), Color.White, scale);

		private static void Bar(Rectangle rect, float percent, Color color) {
			Fill(rect, new Color(43, 63, 88));
			rect.Width = (int)(rect.Width * MathHelper.Clamp(percent, 0f, 1f));
			if (rect.Width > 0)
				Fill(rect, color);
		}

		private static void Fill(Rectangle rectangle, Color color) =>
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, rectangle, new Rectangle(0, 0, 1, 1), color);
	}

	public class FimbulwinterScene : ModSceneEffect
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.Event;
		public override int Music => MusicLoader.GetMusicSlot(Mod, "Content/Music/Fimbulwinter");
		public override bool IsSceneEffectActive(Player player) => FimbulwinterSystem.InArena(player);
	}
}
