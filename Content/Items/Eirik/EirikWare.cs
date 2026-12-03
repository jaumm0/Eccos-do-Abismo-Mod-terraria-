using System;
using System.IO;
using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Items.Armor.AmbarNordico;
using EirikNpc = EcosDoAbismo.Content.NPCs.TownNPCs.Eirik;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Subworlds;
using EcosDoAbismo.Content.Systems;
using EcosDoAbismo.Content.Tiles.Eirik;
using EcosDoAbismo.Content.UI;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EcosDoAbismo.Content.Items.Eirik
{
	[Autoload(false)]
	internal sealed class EirikWare : ModItem
	{
		internal readonly EirikStock Stock;
		private const int MaximumWear = 180;
		private int wear;

		internal EirikWare(EirikStock stock) => Stock = stock;
		public override string Name => Stock.Id;
		public override string Texture => "EcosDoAbismo/Content/Items/Eirik/" + Name;
		protected override bool CloneNewInstances => true;

		internal int Power => Configured(ModContent.GetInstance<EirikBalance>().Powers, Stock.Power, 1000);
		internal int Price => Configured(ModContent.GetInstance<EirikBalance>().PricesInCopper, Stock.Price, 100000000);
		private int Duration => Configured(ModContent.GetInstance<EirikBalance>().DurationsInSeconds, Stock.Seconds, 3600) * 60;
		private int Configured(System.Collections.Generic.Dictionary<string, int> values, int fallback, int limit) {
			if (values != null && (values.TryGetValue(Name, out int value) ||
				(Stock.AlternateId != null && values.TryGetValue(Stock.AlternateId, out value))))
				return Math.Clamp(value, 0, limit);
			return fallback;
		}
		internal static int TypeOf(string name) => ModContent.GetInstance<global::EcosDoAbismo.EcosDoAbismo>().Find<ModItem>(name).Type;

		private bool WearsOut => Stock.Tier == 4 && Stock.Effect is WareEffect.Weapon or WareEffect.Tool;
		private bool IsBag => Stock.Effect is WareEffect.HerbBag or WareEffect.Chest || Name == "ArmaduraDoGuardiao";

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = Stock.Tier == 0 ? 0 : 1;
		}

		public override void SetDefaults() {
			if (Stock.Vanilla != 0)
				Item.CloneDefaults(Stock.Vanilla);

			Item.width = 32;
			Item.height = 36;
			Item.value = Price;
			Item.rare = Stock.Tier switch {
				>= 7 => ItemRarityID.Yellow, >= 6 => ItemRarityID.LightRed,
				>= 5 => ItemRarityID.Orange, >= 3 => ItemRarityID.Green, >= 2 => ItemRarityID.Blue,
				_ => ItemRarityID.White
			};
			if (Name == "OdinsFeather")
				Item.rare = ItemRarityID.Pink;

			switch (Stock.Effect) {
				case WareEffect.Weapon:
					Item.damage = Power;
					break;
				case WareEffect.Tool:
					if (Item.axe > 0)
						Item.axe = Power / 5;
					else
						Item.pick = Power;
					Item.autoReuse = true;
					Item.crit = 4;
					bool axe = Name == "MachadoDoLenhador";
					Item.damage = axe ? 16 : 14;
					Item.knockBack = axe ? 5f : 3f;
					Item.useTime = axe ? 24 : 18;
					Item.useAnimation = axe ? 24 : 20;
					break;
				case WareEffect.Fishing:
					Item.fishingPole = Power;
					Item.shootSpeed = 12f;
					break;
				case WareEffect.Campfire:
					Item.DefaultToPlaceableTile(ModContent.TileType<NordicCampfireTile>());
					break;
				case WareEffect.Banner:
					Item.DefaultToPlaceableTile(ModContent.TileType<NordicWarBannerTile>());
					break;
				case WareEffect.Defense:
				case WareEffect.MoveSpeed:
				case WareEffect.Life:
				case WareEffect.Feather:
				case WareEffect.OdinFeather:
				case WareEffect.ExpandedBag:
				case WareEffect.Luck:
				case WareEffect.MeleeDamage:
				case WareEffect.Damage:
				case WareEffect.Critical:
					Item.accessory = !IsBag;
					if (!IsBag && Stock.Effect == WareEffect.Defense)
						Item.defense = Power;
					if (Name == "AmuletoDoGuardiao")
						Item.defense = 3;
					break;
				case WareEffect.Light:
					Item.maxStack = 1;
					Item.holdStyle = ItemHoldStyleID.HoldFront;
					break;
				case WareEffect.Material:
				case WareEffect.Fish:
				case WareEffect.HerbBag:
				case WareEffect.Chest:
					Item.maxStack = Item.CommonMaxStack;
					break;
				default:
					ConfigureUsable();
					break;
			}
		}

		private void ConfigureUsable() {
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useTime = Item.useAnimation = 20;
			Item.UseSound = SoundID.Item3;
			Item.consumable = Stock.Effect != WareEffect.RealmKey;
			Item.maxStack = Item.consumable ? Item.CommonMaxStack : 1;
			Item.noMelee = true;

			switch (Stock.Effect) {
				case WareEffect.Food:
					Item.useStyle = ItemUseStyleID.EatFood;
					Item.UseSound = SoundID.Item2;
					Item.buffType = Stock.Power;
					break;
				case WareEffect.Invisibility: Item.buffType = BuffID.Invisibility; break;
				case WareEffect.Mead: Item.buffType = ModContent.BuffType<TravelerMeadBuff>(); break;
				case WareEffect.AgedMead: Item.buffType = ModContent.BuffType<AgedMeadBuff>(); break;
				case WareEffect.Wind: Item.buffType = ModContent.BuffType<EirikWindBuff>(); break;
				case WareEffect.Resistance: Item.buffType = ModContent.BuffType<EirikResistanceBuff>(); break;
				case WareEffect.Fury: Item.buffType = ModContent.BuffType<EirikFuryBuff>(); break;
				case WareEffect.Endurance: Item.buffType = ModContent.BuffType<EirikEnduranceBuff>(); break;
				case WareEffect.Heal:
					Item.potion = true;
					Item.healLife = Power;
					break;
				default:
					Item.useStyle = ItemUseStyleID.HoldUp;
					Item.UseSound = SoundID.Item8;
					break;
			}

			Item.buffTime = Duration;
			if (Stock.Effect == WareEffect.ReturnToEirik)
				Item.useTime = Item.useAnimation = 180;
			if (Stock.Effect == WareEffect.ExplorerMap)
				Item.maxStack = 99;
			if (Stock.Effect == WareEffect.Blueprint)
				Item.maxStack = 1;
			if (Stock.Effect == WareEffect.RealmCompass) {
				Item.accessory = true;
				Item.consumable = false;
				Item.maxStack = 1;
			}
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			switch (Stock.Effect) {
				case WareEffect.RealmCompass:
					player.GetModPlayer<EirikEquipmentPlayer>().ShowCompass |= !hideVisual;
					break;
				case WareEffect.MoveSpeed: player.moveSpeed += Power / 100f; break;
				case WareEffect.Life:
					player.statLifeMax2 += Power;
					if (Name == "AmuletoDoGuardiao")
						player.GetModPlayer<EirikEquipmentPlayer>().GuardianAmulet = true;
					break;
				case WareEffect.Feather:
					player.jumpSpeedBoost += Power / 4f;
					player.moveSpeed += Power / 100f;
					break;
				case WareEffect.OdinFeather:
					player.moveSpeed += Power / 100f;
					player.jumpSpeedBoost += Player.jumpSpeed * (MathF.Sqrt(1.25f) - 1f);
					player.noFallDmg = true;
					player.GetJumpState<OdinFeatherJump>().Enable();
					break;
				case WareEffect.MeleeDamage: player.GetDamage(DamageClass.Melee) += Power / 100f; break;
				case WareEffect.Damage: player.GetDamage(DamageClass.Generic) += Power / 100f; break;
				case WareEffect.Critical: player.GetCritChance(DamageClass.Generic) += Power; break;
				case WareEffect.Luck: player.GetModPlayer<EirikProgressPlayer>().EquipmentLuck += Power / 100f; break;
			}
		}

		public override void HoldItem(Player player) {
			if (Stock.Effect == WareEffect.Light && !Main.dedServ)
				Lighting.AddLight(player.Center, .9f, .73f, .46f);
			if (Stock.Effect == WareEffect.RealmCompass)
				player.GetModPlayer<EirikEquipmentPlayer>().ShowCompass = true;
			if (Name == "PicaretaRunica" && EirikEquipmentPlayer.InNordicRealm)
				player.pickSpeed /= 1.10f;
		}

		public override void PostUpdate() {
			if (Name == "EssenciaRunica" && !Main.dedServ && Main.rand.NextBool(25))
				EirikEquipmentPlayer.Spark(Item.Center, DustID.BlueTorch);
		}

		public override bool CanUseItem(Player player) {
			if (WearsOut && wear >= MaximumWear)
				return false;

			return Stock.Effect switch {
				WareEffect.ReturnToEirik => FindEirikLanding(player, out _),
				WareEffect.ReturnToCamp => !SubworldSystem.AnyActive(),
				WareEffect.RealmKey => player.GetModPlayer<EirikProgressPlayer>().Tier >= 6 &&
					(!SubworldSystem.AnyActive() || SubworldSystem.IsActive<ArenaRunicaSubworld>()),
				WareEffect.Identify => player.HasItem(TypeOf("ReliquiaSelada")),
				WareEffect.Repair => FindWornTool(player) != null,
				WareEffect.Blueprint => !player.GetModPlayer<EirikEquipmentPlayer>().KnowsBlueprint,
				WareEffect.ExplorerMap => Main.netMode == NetmodeID.Server || Main.mapEnabled,
				_ => true
			};
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer)
				return null;
			if (WearsOut)
				wear = Math.Min(wear + 1, MaximumWear);

			switch (Stock.Effect) {
				case WareEffect.Mead:
					player.GetModPlayer<FimbulwinterPlayer>().WarmUp(24f);
					return true;
				case WareEffect.ReturnToEirik:
					return true;
				case WareEffect.ReturnToCamp:
					TeleportToCamp(player);
					return true;
				case WareEffect.Ward:
					EirikAura.Place(player, Item, Duration);
					return true;
				case WareEffect.ExplorerMap:
					EirikEquipmentPlayer.RevealMap(player, Math.Clamp(Power, 1, 100));
					return true;
				case WareEffect.Blueprint:
					player.GetModPlayer<EirikEquipmentPlayer>().LearnBlueprint();
					return true;
				case WareEffect.RealmCompass:
					EirikProgressPlayer.ShowMessage(SubworldSystem.IsActive<NiflvarSubworld>() ? "CompassHere" : "CompassPortal");
					return true;
				case WareEffect.RealmKey:
					if (SubworldSystem.IsActive<ArenaRunicaSubworld>())
						SubworldSystem.Exit();
					else
						SubworldSystem.Enter<ArenaRunicaSubworld>();
					return true;
				case WareEffect.Identify:
					if (!player.ConsumeItem(TypeOf("ReliquiaSelada")))
						return false;
					player.QuickSpawnItem(player.GetSource_ItemUse(Item),
						TypeOf(Main.rand.NextBool() ? "EssenciaRunica" : "CristalAncestral"), Main.rand.Next(1, 4));
					return true;
				case WareEffect.Repair:
					var worn = FindWornTool(player);
					if (worn == null)
						return false;
					worn.wear = 0;
					return true;
				default:
					return null;
			}
		}

		public override void UseStyle(Player player, Rectangle heldItemFrame) {
			if (Stock.Effect != WareEffect.ReturnToEirik || Main.dedServ)
				return;
			if (player.itemAnimation > 1 && player.itemAnimation % 3 == 0) {
				float angle = player.itemAnimation * .16f;
				EirikEquipmentPlayer.Spark(player.Center + angle.ToRotationVector2() * 30f, DustID.BlueTorch);
			}
			if (player.whoAmI != Main.myPlayer || player.itemAnimation != 1 || Item.stack <= 0 ||
				!FindEirikLanding(player, out Vector2 position))
				return;
			Item.stack--;
			Teleport(player, position);
			if (Item.stack <= 0)
				Item.TurnToAir();
			if (Main.netMode == NetmodeID.MultiplayerClient)
				NetMessage.SendData(MessageID.SyncEquipment, number: player.whoAmI, number2: player.selectedItem);
		}

		private static EirikWare FindWornTool(Player player) {
			foreach (Item item in player.inventory) {
				if (item.ModItem is EirikWare ware && ware.WearsOut && ware.wear > 0)
					return ware;
			}
			return null;
		}

		private static bool FindEirikLanding(Player player, out Vector2 position) {
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.ModNPC is not EirikNpc)
					continue;
				foreach (int offset in new[] { 24, -24, 48, -48 }) {
					position = new Vector2(npc.Center.X + offset - player.width / 2f, npc.Bottom.Y - player.height);
					if (!Collision.SolidCollision(position, player.width, player.height) &&
						!Collision.LavaCollision(position, player.width, player.height) &&
						Collision.TileCollision(position, new Vector2(0f, 16f), player.width, player.height).Y < 16f)
						return true;
				}
			}
			position = default;
			return false;
		}

		private static void TeleportToCamp(Player player) {
			Vector2 position = new(Main.spawnTileX * 16f + 8f - player.width / 2f, Main.spawnTileY * 16f - player.height);
			Teleport(player, position);
		}

		private static void Teleport(Player player, Vector2 position) {
			player.Teleport(position, TeleportationStyleID.RecallPotion);
			if (Main.netMode == NetmodeID.MultiplayerClient)
				NetMessage.SendData(MessageID.TeleportEntity, number: 0, number2: player.whoAmI,
					number3: position.X, number4: position.Y, number5: TeleportationStyleID.RecallPotion);
		}

		public override bool CanRightClick() => IsBag || Stock.Effect == WareEffect.ExpandedBag;

		public override void RightClick(Player player) {
			if (Stock.Effect == WareEffect.ExpandedBag && player.whoAmI == Main.myPlayer)
				RunicBagInterface.Toggle();
		}

		public override bool ConsumeItem(Player player) =>
			Stock.Effect is not (WareEffect.ExpandedBag or WareEffect.ReturnToEirik);

		public override void ModifyItemLoot(ItemLoot loot) {
			if (Name == "ArmaduraDoGuardiao") {
				loot.Add(ItemDropRule.Common(ModContent.ItemType<CapaceteAmbarNordico>()));
				loot.Add(ItemDropRule.Common(ModContent.ItemType<PeitoralAmbarNordico>()));
				loot.Add(ItemDropRule.Common(ModContent.ItemType<CalcaAmbarNordico>()));
			}
			else if (Stock.Effect == WareEffect.HerbBag) {
				loot.Add(ItemDropRule.Common(ItemID.Daybloom, 1, 2, 4));
				loot.Add(ItemDropRule.Common(ItemID.Mushroom, 1, 2, 4));
				loot.Add(ItemDropRule.Common(ItemID.BottledWater, 1, 2, 4));
			}
			else if (Stock.Effect == WareEffect.Chest) {
				loot.Add(ItemDropRule.Common(TypeOf("CristalAncestral"), 1, 2, 4));
				loot.Add(ItemDropRule.Common(TypeOf("EssenciaDivina"), 2, 1, 2));
				loot.Add(ItemDropRule.Common(TypeOf("ReliquiaSelada"), 4));
			}
		}

		public override void ModifyTooltips(System.Collections.Generic.List<TooltipLine> tooltips) {
			if (WearsOut)
				tooltips.Add(new TooltipLine(Mod, "Wear",
					Terraria.Localization.Language.GetTextValue(EirikProgressPlayer.TextPrefix + "Wear", MaximumWear - wear, MaximumWear)));
		}

		public override void SaveData(TagCompound tag) {
			if (wear > 0)
				tag["wear"] = wear;
		}
		public override void LoadData(TagCompound tag) => wear = Math.Clamp(tag.GetInt("wear"), 0, MaximumWear);
		public override void NetSend(BinaryWriter writer) => writer.Write((byte)wear);
		public override void NetReceive(BinaryReader reader) => wear = Math.Min((int)reader.ReadByte(), MaximumWear);
	}
}
