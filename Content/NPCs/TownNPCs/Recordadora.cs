using System.Collections.Generic;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.TownNPCs
{
	/// <summary>
	/// A Recordadora — guardiã de memórias que "cheira" a Eco nos vivos. Chega à
	/// vila quando alguém completa o Rito da Primeira Voz e é a detentora das
	/// quests (linha evolutiva) do mod, aceitas e entregues pelo diálogo.
	/// </summary>
	[AutoloadHead]
	public class Recordadora : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 25;
		}

		public override void SetDefaults() {
			NPC.townNPC = true;
			NPC.friendly = true;

			NPC.width = 20;
			NPC.height = 38;
			NPC.aiStyle = NPCAIStyleID.Passive;

			NPC.damage = 10;
			NPC.defense = 40;
			NPC.lifeMax = 250;
			NPC.knockBackResist = 0.5f;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		/// <summary>Vem quando um corpo finalmente respondeu ao Rito.</summary>
		public override bool CanTownNPCSpawn(int numTownNPCs) {
			for (int i = 0; i < Main.maxPlayers; i++) {
				Player p = Main.player[i];
				if (p.active && RacePlayer.Get(p).HasRace)
					return true;
			}
			return false;
		}

		public override List<string> SetNPCNameList() {
			return new List<string> {
				"Verena",
				"Órnia",
				"Sela",
				"Ionna",
				"Marcia"
			};
		}

		public override string GetChat() {
			var rp = RacePlayer.Get(Main.LocalPlayer);
			var qp = QuestPlayer.Get(Main.LocalPlayer);

			// Completa tudo: descanso da memória.
			if (qp.ActiveQuestId == 0 && qp.Completed.Count >= Quests.All.Length)
				return Lang("AllDone");

			// Com quest pronta, lembra o caminho de volta.
			if (qp.ActiveQuestId != 0 && qp.Ready)
				return Lang("TurnInReady");

			// Com quest ativa em andamento.
			if (qp.ActiveQuestId != 0)
				return Lang("QuestActive");

			// Sem quest e sem raça? O rito vem antes das memórias.
			if (!rp.HasRace)
				return Lang("NoRace");

			return Main.rand.NextBool()
				? Lang("OfferQuest")
				: Lang("Idle");
		}

		public override void SetChatButtons(ref string button, ref string button2) {
			var qp = QuestPlayer.Get(Main.LocalPlayer);

			if (qp.ActiveQuestId != 0)
				button = qp.Ready ? Lang("ButtonTurnIn") : Lang("ButtonStatus");
			else
				button = qp.Completed.Count >= Quests.All.Length ? Lang("ButtonNone") : Lang("ButtonAccept");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shop) {
			if (!firstButton)
				return;

			var qp = QuestPlayer.Get(Main.LocalPlayer);

			if (qp.ActiveQuestId != 0) {
				if (qp.Ready) {
					var def = qp.TurnIn();

					if (def != null) {
						string name = Language.GetTextValue($"Mods.EcosDoAbismo.Quests.{def.Key}.Name");
						Main.NewText($"{Lang("QuestDone")} «{name}»", Palette.BossDowned);

						Fx.Ring(Main.LocalPlayer.Center, 90f, 22, DustID.Demonite, 1.8f);
						Fx.Shake(2f);
					}
				}
				else {
					var def = Quests.Get(qp.ActiveQuestId);
					string goal = Language.GetTextValue($"Mods.EcosDoAbismo.Quests.{def.Key}.Goal");
					Main.NewText($"{def.GoalSummary} — {goal}: {qp.Progress}/{def.GoalCount}", Palette.Voice);
				}
				return;
			}

			int acceptedId = qp.AcceptNext();
			if (acceptedId != 0) {
				var def = Quests.Get(acceptedId);
				string name = Language.GetTextValue($"Mods.EcosDoAbismo.Quests.{def.Key}.Name");
				string goal = Language.GetTextValue($"Mods.EcosDoAbismo.Quests.{def.Key}.Goal");

				Main.NewText($"{Lang("QuestAccepted")} «{name}» — {goal}", Palette.UiAmber);
			}
			else {
				Main.NewText(Lang("AllDone"), Palette.Voice);
			}
		}

		private static string Lang(string key) =>
			Language.GetTextValue($"Mods.EcosDoAbismo.NPCs.Recordadora.{key}");
	}
}