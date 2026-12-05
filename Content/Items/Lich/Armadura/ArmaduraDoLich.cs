using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Lich.Armadura
{
	// Armadura do Lich Arcano: conjunto de mago feito com o que sobra do Lich. Arte desenhada no pixelfx
	// (tools/armadura-lich). Bônus do conjunto: Filactério, uma vez a cada 2 minutos você não morre.

	[AutoloadEquip(EquipType.Head)]
	public class CapuzDoLich : ModItem
	{
		public static LocalizedText SetBonusText { get; private set; }

		public override void SetStaticDefaults() {
			// o capuz esconde o rosto inteiro: só os olhos brilham no escuro
			ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
			SetBonusText = this.GetLocalization("SetBonus");
		}

		public override void SetDefaults() {
			Item.width = 30; Item.height = 26;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.defense = 6;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) =>
			body.type == ModContent.ItemType<MantoDoLich>() && legs.type == ModContent.ItemType<CalcasDoLich>();

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.statManaMax2 += 40;
		}

		public override void UpdateArmorSet(Player player) {
			player.setBonus = SetBonusText.Value;
			player.GetModPlayer<FilacterioPlayer>().ativo = true;
		}

		public override void ArmorSetShadows(Player player) => player.armorEffectDrawShadowSubtle = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.Sapphire, 6).AddIngredient(ItemID.Silk, 8)
				.AddTile(TileID.Anvils).AddCondition(ArmaduraDoLich.LichDerrotado).Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class MantoDoLich : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30; Item.height = 24;
			Item.value = Item.sellPrice(gold: 4);
			Item.rare = ItemRarityID.LightRed;
			Item.defense = 9;
		}

		public override void UpdateEquip(Player player) {
			player.GetCritChance(DamageClass.Magic) += 8f;
			player.manaCost -= 0.10f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 45).AddIngredient(ItemID.Sapphire, 10).AddIngredient(ItemID.Silk, 14)
				.AddTile(TileID.Anvils).AddCondition(ArmaduraDoLich.LichDerrotado).Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class CalcasDoLich : ModItem
	{
		public override void SetDefaults() {
			Item.width = 24; Item.height = 20;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.defense = 7;
		}

		public override void UpdateEquip(Player player) {
			player.GetDamage(DamageClass.Magic) += 0.06f;
			player.moveSpeed += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 35).AddIngredient(ItemID.Sapphire, 8).AddIngredient(ItemID.Silk, 10)
				.AddTile(TileID.Anvils).AddCondition(ArmaduraDoLich.LichDerrotado).Register();
		}
	}

	public static class ArmaduraDoLich
	{
		public static readonly Condition LichDerrotado = new Condition(
			Language.GetOrRegister("Mods.EcosDoAbismo.Conditions.LichDerrotado"), () => DownedBossSystem.downedLichArcano);
	}

	/// <summary>
	/// Filactério: com o conjunto completo, um golpe fatal não mata. Você volta com 30% da vida e toda a mana,
	/// fica invulnerável por 2 segundos, e o filactério leva 2 minutos para se recompor.
	/// </summary>
	public class FilacterioPlayer : ModPlayer
	{
		public bool ativo;
		public int recarga;
		private const int Recarga = 60 * 120;

		public override void ResetEffects() => ativo = false;

		public override void PostUpdate() {
			if (recarga > 0) recarga--;
			if (ativo && recarga == 1 && Player.whoAmI == Main.myPlayer)
				CombatText.NewText(Player.Hitbox, new Color(120, 220, 255), Language.GetTextValue("Mods.EcosDoAbismo.Misc.FilacterioPronto"));
			if (ativo && recarga == 0 && Main.rand.NextBool(12)) {
				Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.BlueTorch, 0, -1.5f, 100, default, 1.1f);
				d.noGravity = true;
			}
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			if (!ativo || recarga > 0) return true;
			recarga = Recarga;
			Player.statLife = Player.statLifeMax2 * 3 / 10;
			Player.statMana = Player.statManaMax2;
			Player.SetImmuneTimeForAllTypes(120);
			Player.immuneNoBlink = false;
			if (Player.whoAmI == Main.myPlayer) {
				CombatText.NewText(Player.Hitbox, new Color(120, 220, 255), Language.GetTextValue("Mods.EcosDoAbismo.Misc.FilacterioUsado"), true);
			}
			SoundEngine.PlaySound(SoundID.Item119 with { Pitch = -0.4f }, Player.Center);
			for (int i = 0; i < 40; i++) {
				Dust d = Dust.NewDustPerfect(Player.Center, DustID.BlueTorch, Main.rand.NextVector2Circular(7, 7), 0, default, 2f);
				d.noGravity = true;
			}
			return false;
		}
	}
}
