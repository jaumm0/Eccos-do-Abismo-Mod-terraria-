using System;
using System.IO;
using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Items.Armor.AmbarNordico;
using EirikNpc = EcosDoAbismo.Content.NPCs.TownNPCs.Eirik;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Subworlds;
using EcosDoAbismo.Content.Systems;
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
		private int Configured(System.Collections.Generic.Dictionary<string, int> values, int fallback, int limit) =>
			values != null && values.TryGetValue(Name, out int value) ? Math.Clamp(value, 0, limit) : fallback;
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

			switch (Stock.Effect) {
				case WareEffect.Weapon:
					Item.damage = Power;
					break;
				case WareEffect.Tool:
					if (Item.axe > 0)
						Item.axe = Power / 5;
					else
						Item.pick = Power;
					break;
				case WareEffect.Fishing:
					Item.fishingPole = Power;
					break;
				case WareEffect.Campfire:
					break;
				case WareEffect.Defense:
				case WareEffect.Light:
				case WareEffect.MoveSpeed:
				case WareEffect.Life:
				case WareEffect.Feather:
				case WareEffect.Luck:
				case WareEffect.MeleeDamage:
				case WareEffect.Damage:
				case WareEffect.Critical:
					Item.accessory = !IsBag;
					if (!IsBag && Stock.Effect == WareEffect.Defense)
						Item.defense = Power;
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
				case WareEffect.ExplorerMap: Item.buffType = BuffID.Spelunker; break;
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
			if (Stock.Effect == WareEffect.RealmCompass) {
				Item.consumable = false;
				Item.maxStack = 1;
			}
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			switch (Stock.Effect) {
				case WareEffect.Light:
					Lighting.AddLight(player.Center, .9f, .73f, .46f);
					break;
				case WareEffect.MoveSpeed: player.moveSpeed += Power / 100f; break;
				case WareEffect.Life: player.statLifeMax2 += Power; break;
				case WareEffect.Feather:
					player.jumpSpeedBoost += Power / 4f;
					player.moveSpeed += Power / 100f;
					break;
				case WareEffect.MeleeDamage: player.GetDamage(DamageClass.Melee) += Power / 100f; break;
				case WareEffect.Damage: player.GetDamage(DamageClass.Generic) += Power / 100f; break;
				case WareEffect.Critical: player.GetCritChance(DamageClass.Generic) += Power; break;
				case WareEffect.Luck: player.GetModPlayer<EirikProgressPlayer>().EquipmentLuck += Power / 100f; break;
			}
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
				_ => true
			};
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer)
				return null;
			if (WearsOut)
				wear = Math.Min(wear + 1, MaximumWear);

			switch (Stock.Effect) {
				case WareEffect.ReturnToEirik:
					if (!FindEirikLanding(player, out Vector2 position))
						return false;
					player.Teleport(position, TeleportationStyleID.RecallPotion);
					if (Main.netMode == NetmodeID.MultiplayerClient)
						NetMessage.SendData(MessageID.TeleportEntity, number: 0, number2: player.whoAmI,
							number3: position.X, number4: position.Y, number5: TeleportationStyleID.RecallPotion);
					return true;
				case WareEffect.ReturnToCamp:
					TeleportToCamp(player);
					return true;
				case WareEffect.Ward:
				case WareEffect.Banner:
					EirikAura.Place(player, Item, Stock.Effect == WareEffect.Ward, Duration);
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
					if (!Collision.SolidCollision(position, player.width, player.height))
						return true;
				}
			}
			position = default;
			return false;
		}

		private static void TeleportToCamp(Player player) {
			Vector2 position = new(Main.spawnTileX * 16f + 8f - player.width / 2f, Main.spawnTileY * 16f - player.height);
			player.Teleport(position, TeleportationStyleID.RecallPotion);
			if (Main.netMode == NetmodeID.MultiplayerClient)
				NetMessage.SendData(MessageID.TeleportEntity, number: 0, number2: player.whoAmI,
					number3: position.X, number4: position.Y, number5: TeleportationStyleID.RecallPotion);
		}

		public override bool CanRightClick() => IsBag;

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
