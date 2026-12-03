using System;
using System.Collections.Generic;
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

		private int idleTicks;
		private int gestureTicks;
		private float walkDistance;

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
			button = Text("HistoryButton");
			button2 = Text("JourneyButton");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shop) {
			gestureTicks = GestureDuration;
			if (firstButton) {
				Main.npcChatText = Text(DownedBossSystem.downedOdin ? "Dialogue.FirstSeal" : "Dialogue.Exile");
				return;
			}

			string dialogue = DownedBossSystem.downedOdin ? "Dialogue.AfterOdin"
				: DownedBossSystem.downedFenrir ? "Dialogue.AfterFenrir"
				: Main.hardMode ? "Dialogue.Hardmode"
				: "Dialogue.Journey";
			Main.npcChatText = Text(dialogue);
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
