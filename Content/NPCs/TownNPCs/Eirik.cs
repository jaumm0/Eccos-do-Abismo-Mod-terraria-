using System;
using System.Collections.Generic;
using EcosDoAbismo.Content.Items.Eirik;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EcosDoAbismo.Content.NPCs.TownNPCs
{
	[AutoloadHead]
	public class Eirik : ModNPC
	{
		private const int IdleFrame = 0;
		private const int BreathingFrame = 1;
		private const int FirstWalkingFrame = 2;
		private const int FirstGestureFrame = 5;
		private const int GestureDuration = 36;
		private enum ChatPage { Greeting, Journal, Catalog }

		private int idleTicks;
		private int gestureTicks;
		private float walkDistance;
		private ChatPage page;
		private int catalogTier = 1;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 7;
			NPCID.Sets.CannotSitOnFurniture[Type] = true;
		}

		public override void SetDefaults() {
			NPC.townNPC = true;
			NPC.friendly = true;
			NPC.aiStyle = NPCAIStyleID.Passive;
			NPC.width = 24;
			NPC.height = 46;
			NPC.lifeMax = 250;
			NPC.defense = 20;
			NPC.knockBackResist = 0.5f;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override bool CanTownNPCSpawn(int numTownNPCs) => true;

		public override List<string> SetNPCNameList() => new() { Text("GivenName") };

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
			entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.NPCs.Eirik.Bestiary"));
		}

		public override void FindFrame(int frameHeight) {
			int frame;
			int direction = NPC.direction;
			bool inConversation = !Main.dedServ && Main.LocalPlayer.talkNPC == NPC.whoAmI;
			float speed = Math.Abs(NPC.velocity.X);

			if (inConversation) {
				direction = Main.LocalPlayer.Center.X >= NPC.Center.X ? 1 : -1;
				frame = gestureTicks switch {
					> 24 => FirstGestureFrame,
					> 0 => FirstGestureFrame + 1,
					_ => IdleFrame
				};
				gestureTicks = Math.Max(0, gestureTicks - 1);
				walkDistance = 0;
			}
			else if (speed > 0.1f && NPC.velocity.Y == 0f) {
				walkDistance = (walkDistance + speed) % 24f;
				frame = FirstWalkingFrame + (int)(walkDistance / 8f);
				gestureTicks = 0;
			}
			else {
				idleTicks = (idleTicks + 1) % 96;
				frame = idleTicks >= 64 ? BreathingFrame : IdleFrame;
				gestureTicks = 0;
				walkDistance = 0;
			}

			// A folha original está voltada para a direita. O desenho padrão espera arte voltada para a esquerda.
			NPC.spriteDirection = direction >= 0 ? -1 : 1;
			NPC.frame.Y = frame * frameHeight;
		}

		public override string GetChat() {
			gestureTicks = GestureDuration;
			page = ChatPage.Greeting;
			catalogTier = 1;
			var player = Main.LocalPlayer.GetModPlayer<EirikPlayer>();
			if (!player.HasMetEirik) {
				player.HasMetEirik = true;
				return Text("Dialogue.FirstMeeting");
			}

			if (!Main.dayTime)
				return Text("Dialogue.Night");
			if (DownedBossSystem.downedFenrir)
				return Text("Dialogue.AfterFenrir");
			return Text(Main.hardMode ? "Dialogue.Hardmode" : "Dialogue.Purpose");
		}

		public override void SetChatButtons(ref string button, ref string button2) {
			var progress = Main.LocalPlayer.GetModPlayer<EirikProgressPlayer>();
			switch (page) {
				case ChatPage.Catalog:
					button = EirikProgressPlayer.Text("BuyTier", catalogTier);
					if (progress.Tier > 1)
						button2 = EirikProgressPlayer.Text("NextTier");
					break;
				case ChatPage.Journal:
					button = EirikProgressPlayer.Text("Back");
					button2 = progress.CanDeliver ? EirikProgressPlayer.Text("Deliver") : Text("HistoryButton");
					break;
				default:
					button = EirikProgressPlayer.Text("Shop");
					button2 = EirikProgressPlayer.Text("Journal");
					break;
			}
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shop) {
			gestureTicks = GestureDuration;
			var progress = Main.LocalPlayer.GetModPlayer<EirikProgressPlayer>();
			switch (page) {
				case ChatPage.Catalog:
					if (firstButton && catalogTier <= progress.Tier) {
						shop = ShopName(catalogTier);
						break;
					}
					catalogTier = catalogTier % progress.Tier + 1;
					ShowCatalog(progress);
					break;
				case ChatPage.Journal:
					if (firstButton) {
						page = ChatPage.Greeting;
						Main.npcChatText = EirikProgressPlayer.Text("ShopDialogue" + progress.Tier);
					}
					else if (progress.Deliver()) {
						Main.npcChatText = EirikProgressPlayer.Text("ShopDialogue" + progress.Tier)
							+ "\n" + progress.QuestText(false);
					}
					else {
						Main.npcChatText = Text(progress.Tier == EirikProgressPlayer.HighestTier
							? "Dialogue.FirstSeal" : "Dialogue.Exile");
					}
					break;
				default:
					if (firstButton) {
						page = ChatPage.Catalog;
						catalogTier = progress.Tier;
						ShowCatalog(progress);
					}
					else {
						page = ChatPage.Journal;
						Main.npcChatText = progress.QuestText(true);
					}
					break;
			}
		}

		public override void AddShops() {
			for (int tier = 1; tier <= EirikProgressPlayer.HighestTier; tier++) {
				int stockTier = tier;
				var unlocked = new Condition(EirikProgressPlayer.TextPrefix + "Requirement" + stockTier,
					() => Main.LocalPlayer.GetModPlayer<EirikProgressPlayer>().Tier >= stockTier);
				var shop = new NPCShop(Type, ShopName(stockTier));
				foreach (var stock in EirikCatalog.All) {
					if (stock.Tier == stockTier)
						shop.Add(EirikWare.TypeOf(stock.Id), unlocked);
				}
				shop.Register();
			}
		}

		public override void ModifyActiveShop(string shopName, Item[] items) {
			foreach (var item in items) {
				if (item?.ModItem is EirikWare ware)
					item.shopCustomPrice = ware.Price;
			}
		}

		private static string ShopName(int tier) => $"Stock{tier}";

		private void ShowCatalog(EirikProgressPlayer progress) {
			Main.npcChatText = EirikProgressPlayer.Text("ShopDialogue" + catalogTier)
				+ "\n" + EirikProgressPlayer.Text("CatalogPage", catalogTier, progress.Tier);
		}

		private string Text(string key) => Language.GetTextValue($"Mods.{Mod.Name}.NPCs.{Name}.{key}");
	}

	public class EirikPlayer : ModPlayer
	{
		internal bool HasMetEirik;

		public override void SaveData(TagCompound tag) {
			if (HasMetEirik)
				tag["metEirik"] = true;
		}

		public override void LoadData(TagCompound tag) {
			HasMetEirik = tag.GetBool("metEirik");
		}
	}
}
