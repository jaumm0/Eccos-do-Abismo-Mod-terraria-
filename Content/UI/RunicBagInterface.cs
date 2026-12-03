using System.Collections.Generic;
using EcosDoAbismo.Content.Items.Eirik;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.UI;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.UI
{
	public class RunicBagInterface : ModSystem
	{
		private static bool open;

		internal static void Toggle() {
			open = !open;
			if (open)
				Main.playerInventory = true;
		}

		public override void OnWorldUnload() => open = false;

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
			if (index >= 0)
				layers.Insert(index, new LegacyGameInterfaceLayer("Ecos do Abismo: Bolsa Expandida", DrawBag, InterfaceScaleType.UI));
		}

		private static bool DrawBag() {
			if (!open)
				return true;
			Player player = Main.LocalPlayer;
			if (!Main.playerInventory || player.dead || player.chest != -1 || Main.npcShop != 0 ||
				(!player.HasItem(EirikWare.TypeOf("ExpandedRunicBag")) && !HasEquippedBag(player))) {
				open = false;
				return true;
			}

			const int SlotStep = 43;
			Vector2 top = new(23f, 300f);
			// Draw beside the inventory's crafting area rather than over its slots.
			float width = Main.screenWidth / Main.UIScale;
			top.X = width >= 970f ? 572f : 23f;
			top.Y = width >= 970f ? 126f : 292f;
			var panel = new Rectangle((int)top.X, (int)top.Y, SlotStep * 5 + 19, 120);
			var close = new Rectangle(panel.Right - 27, panel.Top + 4, 22, 22);
			Utils.DrawInvBG(Main.spriteBatch, panel, new Color(25, 38, 58, 244));
			Utils.DrawBorderString(Main.spriteBatch, EirikProgressPlayer.Text("BagTitle"),
				top + new Vector2(10f, 4f), new Color(246, 220, 153), .92f);
			Utils.DrawBorderString(Main.spriteBatch, "×", close.TopLeft() + new Vector2(3f, -1f), Color.White);
			var mouse = new Point(Main.mouseX, Main.mouseY);
			if (panel.Contains(mouse)) {
				player.mouseInterface = true;
				if (close.Contains(mouse) && Main.mouseLeft && Main.mouseLeftRelease) {
					open = false;
					Main.mouseLeftRelease = false;
					return true;
				}
			}

			var slots = player.GetModPlayer<EirikEquipmentPlayer>().Bag;
			float oldScale = Main.inventoryScale;
			Main.inventoryScale = .78f;
			try {
				for (int i = 0; i < slots.Length; i++) {
					Vector2 origin = top + new Vector2(10 + i % 5 * SlotStep, 28 + i / 5 * SlotStep);
					var slot = new Rectangle((int)origin.X, (int)origin.Y, 40, 40);
					if (slot.Contains(mouse) && !PlayerInput.IgnoreMouseInterface)
						ItemSlot.Handle(slots, ItemSlot.Context.BankItem, i);
					ItemSlot.Draw(Main.spriteBatch, slots, ItemSlot.Context.BankItem, i, origin);
				}
			}
			finally {
				Main.inventoryScale = oldScale;
			}
			return true;
		}

		private static bool HasEquippedBag(Player player) {
			foreach (Item item in player.armor) {
				if (item.ModItem is EirikWare { Name: "ExpandedRunicBag" })
					return true;
			}
			return false;
		}
	}

	public class RealmCompassInterface : ModSystem
	{
		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
			if (index >= 0)
				layers.Insert(index, new LegacyGameInterfaceLayer("Ecos do Abismo: Bússola dos Reinos", DrawArrow, InterfaceScaleType.Game));
		}

		private static bool DrawArrow() {
			Player player = Main.LocalPlayer;
			var equipment = player.GetModPlayer<EirikEquipmentPlayer>();
			if (!equipment.ShowCompass || equipment.CompassTarget is not Vector2 target || player.dead || Main.mapFullscreen)
				return true;

			Vector2 direction = (target - player.Center).SafeNormalize(Vector2.UnitX);
			Vector2 origin = player.Center - Main.screenPosition + new Vector2(0f, -42f);
			Vector2 tip = origin + direction * 13f;
			Vector2 flank = new(-direction.Y, direction.X);
			Color color = new(108, 216, 252);
			DrawLine(origin - direction * 7f, tip, color);
			DrawLine(tip - direction * 6f + flank * 5f, tip, color);
			DrawLine(tip - direction * 6f - flank * 5f, tip, color);
			return true;
		}

		private static void DrawLine(Vector2 from, Vector2 to, Color color) {
			Vector2 span = to - from;
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, from, new Rectangle(0, 0, 1, 1), color,
				span.ToRotation(), Vector2.Zero, new Vector2(span.Length(), 2f), Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
		}
	}
}
