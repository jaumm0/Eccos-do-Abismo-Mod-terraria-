using System;
using System.IO;
using EcosDoAbismo.Content.Items.Eirik;
using EcosDoAbismo.Content.Items.Materials.Barras;
using EcosDoAbismo.Content.Items.Placeable.BiomaNordico;
using EcosDoAbismo.Content.Items.Placeable.Forjas;
using EcosDoAbismo.Content.Items.Tools;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.NPCs.TownNPCs;
using EcosDoAbismo.Content.Subworlds;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EcosDoAbismo.Content.Systems
{
	public class EirikProgressPlayer : ModPlayer
	{
		internal const string TextPrefix = "Mods.EcosDoAbismo.EirikProgress.";
		internal const int HighestTier = 7;
		private const int FragmentCount = 15;
		private const int WoodCount = 10;
		private const int BarCount = 5;
		private const int KeyCount = 3;

		internal int Tier { get; private set; } = 1;
		internal float EquipmentLuck;
		private bool visitedNiflvar;
		private bool madeForge;
		private int craftedBars;

		internal bool CanDeliver => Tier switch {
			1 => Count("FragmentoRunico", FragmentCount) >= FragmentCount,
			2 => visitedNiflvar && Count(ModContent.ItemType<MadeiraNordica>(), WoodCount) >= WoodCount,
			3 => madeForge && craftedBars >= BarCount,
			4 => DownedBossSystem.downedFenrir && Count("CoracaoDeFenrir", 1) > 0,
			5 => Main.hardMode && Count(ModContent.ItemType<PortalDeNiflvar>(), 1) > 0 && Count("ChaveAncestral", KeyCount) >= KeyCount,
			6 => DownedBossSystem.downedOdin,
			_ => false
		};

		internal string QuestText(bool offerDelivery) {
			if (Tier == HighestTier)
				return Text("Complete");
			string objective = Tier switch {
				1 => Text("Objective1", Count("FragmentoRunico", FragmentCount), FragmentCount),
				2 => Text("Objective2", Text(visitedNiflvar ? "Yes" : "No"),
					Count(ModContent.ItemType<MadeiraNordica>(), WoodCount), WoodCount),
				3 => Text("Objective3", Text(madeForge ? "Yes" : "No"), craftedBars, BarCount),
				4 => Text("Objective4", Text(DownedBossSystem.downedFenrir ? "Yes" : "No"), Count("CoracaoDeFenrir", 1)),
				5 => Text("Objective5", Text(Main.hardMode ? "Yes" : "No"),
					Text(Count(ModContent.ItemType<PortalDeNiflvar>(), 1) > 0 ? "Yes" : "No"), Count("ChaveAncestral", KeyCount), KeyCount),
				_ => Text("Objective6", Text(DownedBossSystem.downedOdin ? "Yes" : "No"))
			};
			string summary = Text("QuestSummary", Text("Quest" + Tier), objective, Text("Reward" + Tier));
			return offerDelivery && CanDeliver ? summary + "\n" + Text("Ready") : summary;
		}

		internal bool Deliver() {
			if (!CanDeliver)
				return false;

			switch (Tier) {
				case 1:
					Take(EirikWare.TypeOf("FragmentoRunico"), FragmentCount);
					Give("AmuletoDoViajante");
					break;
				case 2:
					Take(ModContent.ItemType<MadeiraNordica>(), WoodCount);
					break;
				case 4:
					Take(EirikWare.TypeOf("CoracaoDeFenrir"), 1);
					Give("AmuletoDoGuardiao");
					break;
				case 5:
					Take(EirikWare.TypeOf("ChaveAncestral"), KeyCount);
					Give("ChaveDosReinos");
					break;
				case 6:
					Give("ReliquiaDoPaiDeTodos");
					break;
			}

			Tier++;
			SyncPlayer(-1, -1, false);
			ShowMessage("Unlocked", Tier);
			return true;
		}

		private void Give(string name) => Player.QuickSpawnItem(Player.GetSource_FromThis(), EirikWare.TypeOf(name));

		private int Count(string name, int max) => Count(EirikWare.TypeOf(name), max);
		private int Count(int type, int max) {
			int count = 0;
			foreach (var item in Player.inventory) {
				if (item.type == type)
					count += item.stack;
			}
			return Math.Min(count, max);
		}

		private void Take(int type, int amount) {
			for (int i = 0; i < Player.inventory.Length && amount > 0; i++) {
				Item item = Player.inventory[i];
				if (item.type != type)
					continue;
				int used = Math.Min(amount, item.stack);
				item.stack -= used;
				amount -= used;
				if (item.stack <= 0)
					item.TurnToAir();
				if (Main.netMode == NetmodeID.MultiplayerClient)
					NetMessage.SendData(MessageID.SyncEquipment, number: Player.whoAmI, number2: i);
			}
		}

		public override void PostUpdate() {
			if (Player.whoAmI == Main.myPlayer && SubworldSystem.IsActive<NiflvarSubworld>())
				visitedNiflvar = true;
		}

		internal void NoteCraft(Item item) {
			if (item.type == ModContent.ItemType<ForjaNordica>())
				madeForge = true;
			if (madeForge && (item.type == ModContent.ItemType<BarraDeMangnitaAzul>() ||
				item.type == ModContent.ItemType<BarraDeAmetistaRunica>()))
				craftedBars = Math.Min(BarCount, craftedBars + item.stack);
		}

		public override void ModifyLuck(ref float luck) => luck += EquipmentLuck;
		public override void ResetEffects() => EquipmentLuck = 0f;

		public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition) {
			if (itemDrop == ItemID.Bass && npcSpawn == 0 && Main.rand.NextBool(80))
				itemDrop = EirikWare.TypeOf("PeixeDourado");
		}

		public override bool CanBuyItem(NPC vendor, Item[] shopInventory, Item item) =>
			vendor.ModNPC is not Eirik ||
				(item.shopSpecialCurrency == Items.Fimbulwinter.NiflheimCurrency.CurrencyId
					? FimbulwinterSystem.Completed
					: item.ModItem is not EirikWare ware || (ware.Stock.Tier > 0 && Tier >= ware.Stock.Tier));

		public override void SaveData(TagCompound tag) {
			tag["tier"] = Tier;
			tag["visitedNiflvar"] = visitedNiflvar;
			tag["madeForge"] = madeForge;
			tag["craftedBars"] = craftedBars;
		}
		public override void LoadData(TagCompound tag) {
			Tier = Math.Clamp(tag.GetInt("tier"), 1, HighestTier);
			visitedNiflvar = tag.GetBool("visitedNiflvar");
			madeForge = tag.GetBool("madeForge");
			craftedBars = Math.Clamp(tag.GetInt("craftedBars"), 0, BarCount);
		}

		public override void SyncPlayer(int toWho, int fromWho, bool newPlayer) {
			if (Main.netMode == NetmodeID.SinglePlayer)
				return;
			var packet = Mod.GetPacket();
			packet.Write((byte)EcosPacket.EirikProgress);
			packet.Write((byte)Player.whoAmI);
			packet.Write((byte)Tier);
			packet.Send(toWho, fromWho);
		}

		internal static void ReceivePacket(BinaryReader reader, int sender) {
			int owner = reader.ReadByte();
			int tier = reader.ReadByte();
			if (owner >= Main.maxPlayers || tier < 1 || tier > HighestTier)
				return;
			if (Main.netMode == NetmodeID.Server && owner != sender)
				return;
			var progress = Main.player[owner].GetModPlayer<EirikProgressPlayer>();
			progress.Tier = Math.Max(progress.Tier, tier);
			if (Main.netMode == NetmodeID.Server)
				progress.SyncPlayer(-1, sender, false);
		}

		internal static string Text(string key, params object[] args) => Language.GetTextValue(TextPrefix + key, args);
		internal static void ShowMessage(string key, params object[] args) => Main.NewText(Text(key, args), new Color(124, 211, 237));
	}

	public class EirikCraftTracking : GlobalItem
	{
		public override void OnCreated(Item item, ItemCreationContext context) {
			if (!Main.dedServ && context is RecipeItemCreationContext)
				Main.LocalPlayer.GetModPlayer<EirikProgressPlayer>().NoteCraft(item);
		}
	}

	public class EirikQuestLoot : GlobalNPC
	{
		public override void ModifyNPCLoot(NPC npc, NPCLoot loot) {
			if (npc.type is NPCID.BlueSlime or NPCID.GreenSlime or NPCID.Zombie or NPCID.DemonEye or NPCID.SnowFlinx)
				loot.Add(ItemDropRule.Common(EirikWare.TypeOf("FragmentoRunico"), 3));
			if (npc.type == ModContent.NPCType<Fenrir>())
				loot.Add(ItemDropRule.Common(EirikWare.TypeOf("CoracaoDeFenrir")));
			if (npc.type is NPCID.SnowFlinx or NPCID.ArmoredViking or NPCID.IceElemental)
				loot.Add(ItemDropRule.Common(EirikWare.TypeOf("ReliquiaSelada"), 15));
		}
	}

	public class EirikQuestRecipes : ModSystem
	{
		private bool lastFenrirDefeated;

		public override void OnWorldLoad() => lastFenrirDefeated = false;

		public override void PostUpdateWorld() {
			bool defeated = DownedBossSystem.downedFenrir;
			if (defeated && !lastFenrirDefeated && Main.netMode == NetmodeID.Server)
				NetMessage.SendData(MessageID.WorldData);
			lastFenrirDefeated = defeated;
		}

		public override void AddRecipes() {
			var studiedRunes = new Condition(EirikProgressPlayer.TextPrefix + "Requirement2",
				() => Main.LocalPlayer.GetModPlayer<EirikProgressPlayer>().Tier >= 2);
			var visitedNiflvar = new Condition(EirikProgressPlayer.TextPrefix + "Requirement3",
				() => Main.LocalPlayer.GetModPlayer<EirikProgressPlayer>().Tier >= 3);
			Recipe.Create(EirikWare.TypeOf("PocaoDeCuraRunica"), 4)
				.AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Daybloom).AddIngredient(EirikWare.TypeOf("EssenciaRunica"))
				.AddTile(TileID.Bottles).AddCondition(studiedRunes).Register();
			Recipe.Create(ModContent.ItemType<PortalDeNiflvar>())
				.AddIngredient(ItemID.SnowBlock, 20).AddIngredient(ItemID.BorealWood, 10)
				.AddIngredient(EirikWare.TypeOf("EssenciaRunica"), 2)
				.AddTile(TileID.WorkBenches).AddCondition(studiedRunes).Register();
			Recipe.Create(ModContent.ItemType<ForjaNordica>())
				.AddIngredient<PedraNordica>(15).AddIngredient<EstanhoNordico>(8).AddIngredient(ItemID.Torch, 2)
				.AddTile(TileID.WorkBenches).AddCondition(visitedNiflvar).Register();
			Recipe.Create(EirikWare.TypeOf("ChaveAncestral"))
				.AddIngredient(ItemID.SoulofLight, 2).AddIngredient(ItemID.SoulofNight, 2).AddIngredient(EirikWare.TypeOf("CristalAncestral"))
				.AddTile(TileID.MythrilAnvil).AddCondition(Condition.Hardmode).Register();
			Recipe.Create(EirikWare.TypeOf("PocaoDaImortalidade"), 3)
				.AddIngredient(ItemID.BottledWater, 3).AddIngredient(ItemID.Moonglow).AddIngredient(EirikWare.TypeOf("EssenciaDivina"))
				.AddTile(TileID.Bottles).Register();
			Recipe.Create(EirikWare.TypeOf("RunaDoDestino"))
				.AddIngredient(EirikWare.TypeOf("LagrimaDeYggdrasil"), 2).AddIngredient(EirikWare.TypeOf("ReliquiaDoPaiDeTodos"))
				.AddTile<global::EcosDoAbismo.Content.Tiles.Forjas.ForjaDeOdinTile>()
				.AddCondition(Condition.DownedMoonLord).Register();

			var blueprint = new Condition(EirikProgressPlayer.TextPrefix + "BlueprintRequired",
				() => Main.LocalPlayer.GetModPlayer<EirikEquipmentPlayer>().KnowsBlueprint);
			int forge = ModContent.TileType<global::EcosDoAbismo.Content.Tiles.Forjas.ForjaRunicaTile>();
			int essence = EirikWare.TypeOf("EssenciaRunica");
			Recipe.Create(EirikWare.TypeOf("ArcoRunico"))
				.AddIngredient<BarraDeMangnitaAzul>(8).AddIngredient(essence, 2)
				.AddTile(forge).AddCondition(blueprint).Register();
			Recipe.Create(EirikWare.TypeOf("MachadoRunico"))
				.AddIngredient<BarraDeMangnitaAzul>(10).AddIngredient(essence, 2)
				.AddTile(forge).AddCondition(blueprint).Register();
			Recipe.Create(EirikWare.TypeOf("RunaDaProtecao"))
				.AddIngredient<BarraDeMangnitaAzul>(3).AddIngredient(essence, 2)
				.AddTile(forge).AddCondition(blueprint).Register();
			Recipe.Create(EirikWare.TypeOf("EscudoNordico"))
				.AddIngredient<BarraDeMangnitaAzul>(6).AddIngredient(ItemID.BorealWood, 12).AddIngredient(essence)
				.AddTile(forge).AddCondition(blueprint).Register();
			Recipe.Create(EirikWare.TypeOf("FogueiraNordica"))
				.AddIngredient(ItemID.BorealWood, 10).AddIngredient(ItemID.StoneBlock, 8).AddIngredient(essence)
				.AddTile(forge).AddCondition(blueprint).Register();
			Recipe.Create(EirikWare.TypeOf("EstandarteNordico"))
				.AddIngredient(ItemID.Silk, 6).AddIngredient(ItemID.BorealWood, 4).AddIngredient(essence, 2)
				.AddTile(forge).AddCondition(blueprint)
				.AddCondition(new Condition(EirikProgressPlayer.TextPrefix + "Requirement5",
					() => Main.LocalPlayer.GetModPlayer<EirikProgressPlayer>().Tier >= 5)).Register();
		}
	}
}
