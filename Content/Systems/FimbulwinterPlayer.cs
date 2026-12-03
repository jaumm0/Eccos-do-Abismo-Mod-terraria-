using EcosDoAbismo.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Microsoft.Xna.Framework;

namespace EcosDoAbismo.Content.Systems
{
	public class FimbulwinterPlayer : ModPlayer
	{
		internal bool EventQuestAccepted { get; private set; }
		internal float Temperature { get; private set; } = 100f;
		private bool insulated;

		internal static bool HasCompletedRuneQuest(Player player) => player.GetModPlayer<EirikProgressPlayer>().Tier >= 4;

		internal void AcceptQuest() {
			if (!HasCompletedRuneQuest(Player) || EventQuestAccepted)
				return;
			EventQuestAccepted = true;
			Recipe.FindRecipes();
			SyncPlayer(-1, -1, false);
		}

		public override void ResetEffects() => insulated = false;
		public override void UpdateDead() => Temperature = 100f;

		internal void Insulate() => insulated = true;

		internal void WarmUp(float amount) {
			if (FimbulwinterSystem.InArena(Player))
				Temperature = MathHelper.Clamp(Temperature + amount, 0f, 100f);
		}

		public override void PostUpdate() {
			if (Main.dedServ || Player.whoAmI != Main.myPlayer)
				return;
			if (!FimbulwinterSystem.Active) {
				Temperature = 100f;
				return;
			}
			if (!FimbulwinterSystem.InArena(Player)) {
				Temperature = MathHelper.Clamp(Temperature + .08f, 0f, 100f);
				return;
			}
			float delta = Player.HasBuff(ModContent.BuffType<EirikCampfireBuff>()) ? .20f : insulated ? -.027f : -.043f;
			WarmUp(delta);
			if (Temperature <= 25f)
				Player.AddBuff(ModContent.BuffType<Hipotermia>(), 20);
		}

		public override void SaveData(TagCompound tag) {
			if (EventQuestAccepted)
				tag["winterQuest"] = true;
		}
		public override void LoadData(TagCompound tag) {
			EventQuestAccepted = tag.GetBool("winterQuest");
			Temperature = 100f;
		}

		public override void SyncPlayer(int toWho, int fromWho, bool newPlayer) {
			if (Main.netMode == NetmodeID.SinglePlayer || !EventQuestAccepted)
				return;
			var packet = Mod.GetPacket();
			packet.Write((byte)EcosPacket.WinterQuest);
			packet.Write((byte)Player.whoAmI);
			packet.Send(toWho, fromWho);
		}
		internal static void ReceiveQuest(int index, int sender) {
			if (index < 0 || index >= Main.maxPlayers ||
				(Main.netMode == NetmodeID.Server && index != sender))
				return;
			var quest = Main.player[index].GetModPlayer<FimbulwinterPlayer>();
			quest.EventQuestAccepted = true;
			if (Main.netMode == NetmodeID.Server)
				quest.SyncPlayer(-1, sender, false);
		}
	}
}
