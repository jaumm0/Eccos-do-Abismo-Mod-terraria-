using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Items.Eirik;
using EcosDoAbismo.Content.Items.Materials.Barras;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.Projectiles.Fimbulwinter;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Fimbulwinter
{
	public class ChifreDeNiflheim : ModItem
	{
		public override void SetDefaults() {
			Item.width = Item.height = 38;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = Item.useAnimation = 40;
			Item.UseSound = SoundID.Roar;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override bool CanUseItem(Player player) =>
			player.GetModPlayer<FimbulwinterPlayer>().EventQuestAccepted && FimbulwinterSystem.MaySummon(player);

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer)
				return null;
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				var packet = Mod.GetPacket();
				packet.Write((byte)EcosPacket.WinterSummon);
				packet.Send();
				return true;
			}
			return ModContent.GetInstance<FimbulwinterSystem>().Start(player);
		}

		public override bool ConsumeItem(Player player) => Main.netMode == NetmodeID.SinglePlayer;

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(EirikWare.TypeOf("EssenciaRunica"), 10)
				.AddIngredient(ItemID.FallenStar, 5)
				.AddIngredient(ItemID.IceBlock, 20)
				.AddIngredient<BarraDeMangnitaAzul>(3)
				.AddTile(TileID.Anvils)
				.AddCondition(new Condition(FimbulwinterSystem.TextPrefix + "RecipeCondition",
					() => FimbulwinterPlayer.HasCompletedRuneQuest(Main.LocalPlayer) &&
						Main.LocalPlayer.GetModPlayer<FimbulwinterPlayer>().EventQuestAccepted))
				.Register();
		}
	}

	public class FimbulwinterFenrirLoot : GlobalNPC
	{
		public override void ModifyNPCLoot(NPC npc, NPCLoot loot) {
			if (npc.type == ModContent.NPCType<Fenrir>())
				loot.Add(ItemDropRule.Common(ModContent.ItemType<PresasDeFenrir>(), 1, 5, 7));
		}
	}

	public abstract class FimbulwinterMaterial : ModItem
	{
		public override void SetDefaults() {
			Item.width = Item.height = 32;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(silver: 25);
		}
	}

	public class PresasDeFenrir : FimbulwinterMaterial { }
	public class SeloDoInverno : FimbulwinterMaterial { }

	public class LaminaDoInverno : ModItem
	{
		public override void SetDefaults() {
			Item.width = Item.height = 42;
			Item.DamageType = DamageClass.Melee;
			Item.damage = 43;
			Item.knockBack = 6.5f;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = Item.useAnimation = 22;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 4);
		}
		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 160);
	}

	public class ArcoDaNevasca : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToRangedWeapon(ProjectileID.WoodenArrowFriendly, AmmoID.Arrow, 24, 9.8f, true);
			Item.width = 32;
			Item.height = 42;
			Item.damage = 35;
			Item.knockBack = 3.4f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 4);
		}
		public override void ModifyShootStats(Player player, ref Microsoft.Xna.Framework.Vector2 position,
			ref Microsoft.Xna.Framework.Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.WoodenArrowFriendly)
				type = ProjectileID.FrostburnArrow;
		}
	}

	public class CajadoDeNiflheim : ModItem
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;
		public override void SetDefaults() {
			Item.DefaultToStaff(ModContent.ProjectileType<EstilhacoDeNiflheim>(), 8.5f, 27, 11);
			Item.width = Item.height = 42;
			Item.damage = 39;
			Item.knockBack = 3f;
			Item.UseSound = SoundID.Item28;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 4);
		}
	}

	public class CoracaoCongelado : ModItem
	{
		public override void SetDefaults() {
			Item.width = Item.height = 32;
			Item.accessory = true;
			Item.defense = 4;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 3);
		}
		public override void UpdateAccessory(Player player, bool hideVisual) =>
			player.GetModPlayer<FimbulwinterPlayer>().Insulate();
	}

	public abstract class ArmaduraDoInverno : ModItem
	{
		protected abstract int Defense { get; }
		public override void SetDefaults() {
			Item.width = Item.height = 32;
			Item.defense = Defense;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 3);
		}
	}

	[AutoloadEquip(EquipType.Head)]
	public class ElmoDoInverno : ArmaduraDoInverno
	{
		protected override int Defense => 7;
		public override bool IsArmorSet(Item head, Item body, Item legs) =>
			body.ModItem is PeitoralDoInverno && legs.ModItem is GrevasDoInverno;
		public override void UpdateArmorSet(Player player) {
			player.setBonus = FimbulwinterSystem.Text("ArmorSet");
			player.endurance += .06f;
			player.GetModPlayer<FimbulwinterPlayer>().Insulate();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class PeitoralDoInverno : ArmaduraDoInverno
	{
		protected override int Defense => 9;
	}
	[AutoloadEquip(EquipType.Legs)]
	public class GrevasDoInverno : ArmaduraDoInverno
	{
		protected override int Defense => 7;
	}

	public class FilhoteDeNiflheim : ModItem
	{
		public override void SetDefaults() {
			Item.width = Item.height = 36;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = Item.useAnimation = 20;
			Item.noMelee = true;
			Item.buffType = ModContent.BuffType<FilhoteDoInvernoBuff>();
			Item.buffTime = 3600;
			Item.UseSound = SoundID.Item2;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 3);
		}
	}

	public class NiflheimCurrency : CustomCurrencySingleCoin
	{
		internal static int CurrencyId { get; private set; }

		public NiflheimCurrency() : base(ModContent.ItemType<SeloDoInverno>(), 999) { }

		internal static void Register() {
			var currency = new NiflheimCurrency();
			currency.CurrencyTextKey = FimbulwinterSystem.TextPrefix + "Currency";
			CurrencyId = CustomCurrencyManager.RegisterCurrency(currency);
		}
	}
}
