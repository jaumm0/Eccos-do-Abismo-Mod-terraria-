using System;
using System.Collections.Generic;
using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Items.Eirik;
using EcosDoAbismo.Content.Particles;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Subworlds;
using EcosDoAbismo.Content.Tiles.BiomaNordico;
using EcosDoAbismo.Content.Tiles.Eirik;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EcosDoAbismo.Content.Systems
{
	public class EirikEquipmentPlayer : ModPlayer
	{
		internal const int BagCapacity = 10;
		internal readonly Item[] Bag = CreateBag();
		internal bool KnowsBlueprint { get; private set; }
		internal bool ShowCompass;
		internal bool GuardianAmulet;
		internal int ManaRegenBonusPercent;
		internal int AccelerationBonusPercent;
		internal Vector2? CompassTarget { get; private set; }
		private int scanCooldown;
		private int manaRegenRemainder;

		internal static bool InNordicRealm => SubworldSystem.IsActive<NiflvarSubworld>();

		private static Item[] CreateBag() {
			var slots = new Item[BagCapacity];
			for (int i = 0; i < slots.Length; i++)
				slots[i] = new Item();
			return slots;
		}

		public override void ResetEffects() {
			ShowCompass = false;
			GuardianAmulet = false;
			ManaRegenBonusPercent = 0;
			AccelerationBonusPercent = 0;
		}

		public override void PostUpdateRunSpeeds() {
			Player.runAcceleration *= 1f + AccelerationBonusPercent / 100f;
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (GuardianAmulet && Player.statLife * 4 < Player.statLifeMax2)
				modifiers.FinalDamage *= .9f;
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (!Main.dedServ && Player.HasBuff(ModContent.BuffType<EirikResistanceBuff>())) {
				for (int i = 0; i < 8; i++)
					Spark(Player.Center, DustID.BlueTorch);
			}
		}

		public override void PostUpdate() {
			if (Main.dedServ || Player.whoAmI != Main.myPlayer || Player.dead)
				return;
			if (ManaRegenBonusPercent > 0 && Player.manaRegen > 0 && Player.statMana < Player.statManaMax2) {
				int scaledRegen = Player.manaRegen * ManaRegenBonusPercent + manaRegenRemainder;
				Player.manaRegenCount += scaledRegen / 100;
				manaRegenRemainder = scaledRegen % 100;
			}
			else
				manaRegenRemainder = 0;
			if (GuardianAmulet && Player.statLife * 4 < Player.statLifeMax2 && Main.rand.NextBool(4))
				Spark(Player.Center + Main.rand.NextVector2Circular(16f, 23f), DustID.BlueTorch);
			if (Player.HasBuff(ModContent.BuffType<EirikFuryBuff>()) && Player.ItemAnimationActive && Main.rand.NextBool(3))
				Spark(Player.itemLocation, DustID.RedTorch);
			if (Player.HasBuff(ModContent.BuffType<EirikWindBuff>()) && Math.Abs(Player.velocity.X) > 1f && Main.rand.NextBool(6))
				Spark(Player.Bottom + new Vector2(-Player.direction * 9f, -3f), DustID.Cloud);
			if (++scanCooldown % 15 == 0)
				UpdateFurnitureBuffs();
			if (ShowCompass && scanCooldown % 45 == 0)
				CompassTarget = FindCompassTarget();
		}

		internal static void Spark(Vector2 position, int type) {
			Dust dust = Dust.NewDustPerfect(position, type, Main.rand.NextVector2Circular(1.4f, 1.4f));
			dust.noGravity = true;
		}

		private void UpdateFurnitureBuffs() {
			const int CampfireRange = 25;
			const int BannerRange = 35;
			int campfireTile = ModContent.TileType<NordicCampfireTile>();
			int bannerTile = ModContent.TileType<NordicWarBannerTile>();
			Point center = Player.Center.ToTileCoordinates();
			bool campfire = false, banner = false;
			for (int x = Math.Max(1, center.X - BannerRange); x <= Math.Min(Main.maxTilesX - 2, center.X + BannerRange); x++) {
				for (int y = Math.Max(1, center.Y - BannerRange); y <= Math.Min(Main.maxTilesY - 2, center.Y + BannerRange); y++) {
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile)
						continue;
					int distance = (x - center.X) * (x - center.X) + (y - center.Y) * (y - center.Y);
					campfire |= tile.TileType == campfireTile && distance <= CampfireRange * CampfireRange;
					banner |= tile.TileType == bannerTile && distance <= BannerRange * BannerRange;
					if (campfire && banner)
						break;
				}
				if (campfire && banner)
					break;
			}
			if (campfire)
				Player.AddBuff(ModContent.BuffType<EirikCampfireBuff>(), 24);
			if (banner)
				Player.AddBuff(ModContent.BuffType<EirikBannerBuff>(), 24);
		}

		private Vector2? FindCompassTarget() {
			Vector2? closest = null;
			float best = float.PositiveInfinity;
			if (!InNordicRealm) {
				foreach (Projectile portal in Main.ActiveProjectiles) {
					if (portal.owner != Player.whoAmI || portal.ModProjectile is not PortalDeNiflvarAtivo)
						continue;
					float distance = Vector2.DistanceSquared(Player.Center, portal.Center);
					if (distance < best) {
						best = distance;
						closest = portal.Center;
					}
				}
				if (closest.HasValue)
					return closest;
			}

			Point origin = Player.Center.ToTileCoordinates();
			int pillar = ModContent.TileType<PilarNordicoPedraGelidaTile>();
			int brick = ModContent.TileType<TijolosNordicosTile>();
			bool nordic = InNordicRealm;
			for (int x = Math.Max(40, origin.X - 180); x < Math.Min(Main.maxTilesX - 40, origin.X + 180); x += 2) {
				for (int y = Math.Max(40, origin.Y - 120); y < Math.Min(Main.maxTilesY - 40, origin.Y + 120); y += 2) {
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile)
						continue;
					if (nordic ? tile.TileType != pillar && tile.TileType != brick : tile.TileType is not (TileID.SnowBlock or TileID.IceBlock))
						continue;
					Vector2 position = new Point(x, y).ToWorldCoordinates();
					float distance = Vector2.DistanceSquared(Player.Center, position);
					if (distance < best && distance > 64f * 64f) {
						best = distance;
						closest = position;
					}
				}
			}
			return closest;
		}

		internal static void RevealMap(Player player, int radius) {
			Point center = player.Center.ToTileCoordinates();
			for (int x = Math.Max(40, center.X - radius); x <= Math.Min(Main.maxTilesX - 41, center.X + radius); x++) {
				for (int y = Math.Max(40, center.Y - radius); y <= Math.Min(Main.maxTilesY - 41, center.Y + radius); y++) {
					int dx = x - center.X;
					int dy = y - center.Y;
					if (dx * dx + dy * dy <= radius * radius)
						Main.Map.Update(x, y, byte.MaxValue);
				}
			}
			Main.refreshMap = true;
		}

		public override void GetFishingLevel(Item fishingRod, Item bait, ref float fishingLevel) {
			if (InNordicRealm && fishingRod.ModItem is EirikWare { Name: "VaraNordica" })
				fishingLevel += 10f;
		}

		internal void LearnBlueprint() {
			KnowsBlueprint = true;
			Recipe.FindRecipes();
			EirikProgressPlayer.ShowMessage("BlueprintLearned");
		}

		public override void SaveData(TagCompound tag) {
			if (KnowsBlueprint)
				tag["knowsBlueprint"] = true;
			var stored = new List<TagCompound>();
			for (int i = 0; i < Bag.Length; i++) {
				if (!Bag[i].IsAir)
					stored.Add(new TagCompound { ["slot"] = i, ["item"] = ItemIO.Save(Bag[i]) });
			}
			if (stored.Count > 0)
				tag["runicBag"] = stored;
		}

		public override void LoadData(TagCompound tag) {
			KnowsBlueprint = tag.GetBool("knowsBlueprint");
			for (int i = 0; i < Bag.Length; i++)
				Bag[i] = new Item();
			foreach (var entry in tag.GetList<TagCompound>("runicBag")) {
				int slot = entry.GetInt("slot");
				if (slot >= 0 && slot < Bag.Length)
					Bag[slot] = ItemIO.Load(entry.GetCompound("item"));
			}
		}
	}

	public class OdinFeatherJump : ExtraJump
	{
		public override Position GetDefaultPosition() => new After(CloudInABottle);
		public override float GetDurationMultiplier(Player player) => 1f;
		public override void OnStarted(Player player, ref bool playSound) {
			if (Main.dedServ)
				return;
			for (int i = 0; i < 14; i++)
				EirikEquipmentPlayer.Spark(player.Bottom + Main.rand.NextVector2Circular(24f, 8f),
					i % 2 == 0 ? ModContent.DustType<OdinFeatherDust>() : DustID.GoldCoin);
		}
	}

	public class EirikWoodBonus : GlobalItem
	{
		public override void OnSpawn(Item item, IEntitySource source) {
			if (Main.netMode == NetmodeID.MultiplayerClient || source is not EntitySource_TileBreak ||
				item.type is not (ItemID.Wood or ItemID.BorealWood or ItemID.PalmWood or ItemID.RichMahogany or
					ItemID.Ebonwood or ItemID.Shadewood or ItemID.Pearlwood or ItemID.AshWood) ||
				item.stack >= item.maxStack)
				return;
			int closest = Player.FindClosest(item.position, item.width, item.height);
			Player player = Main.player[closest];
			if (player.active && !player.dead && player.ItemAnimationActive &&
				player.HeldItem.ModItem is EirikWare { Name: "MachadoDoLenhador" } &&
				Vector2.DistanceSquared(player.Center, item.Center) <= 144f * 144f && Main.rand.Next(100) < 15)
				item.stack++;
		}
	}

	public class EirikMiningParticles : GlobalTile
	{
		public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem) {
			if (!Main.dedServ && !fail && !effectOnly && TileID.Sets.Ore[type] &&
				Main.LocalPlayer.HeldItem.ModItem is EirikWare { Name: "PicaretaRunica" } &&
				Vector2.DistanceSquared(Main.LocalPlayer.Center, new Point(i, j).ToWorldCoordinates()) < 144f * 144f) {
				for (int n = 0; n < 4; n++)
					EirikEquipmentPlayer.Spark(new Point(i, j).ToWorldCoordinates(), DustID.BlueTorch);
			}
		}
	}
}
