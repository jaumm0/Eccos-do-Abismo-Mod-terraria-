using EcosDoAbismo.Content.DamageClasses;
using EcosDoAbismo.Content.Items.Materials.Barras;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.Nordicas
{
	// Armaduras de classe do Niflvar, uma por minério, todas desenhadas no pixelfx (tools/armaduras-nordicas):
	//   Melee     - Rubi de Brasa      (Elmo / Peitoral / Grevas de Rubi)
	//   Mago      - Prata Glacial      (Diadema / Veste / Botas Glaciais)
	//   Invocador - Esmeralda Nórdica  (Elmo / Couraça / Perneiras de Esmeralda)
	//   Rúnico    - Ametista Rúnica    (Elmo / Peitoral / Grevas Rúnicas)
	// Cada peitoral traz a sua própria capa (desenhada nas costas pelo ArmadurasNordicasPlayer).

	public abstract class PecaNordica : ModItem
	{
		protected abstract int Defesa { get; }
		protected abstract int Barra { get; }
		protected abstract int Barras { get; }
		public override void SetDefaults() {
			Item.width = 28; Item.height = 24;
			Item.defense = Defesa;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
		}
		public override void AddRecipes() => CreateRecipe().AddIngredient(Barra, Barras).AddTile(TileID.Anvils).Register();
	}

	public abstract class CapaceteNordico : PecaNordica
	{
		protected abstract int Peito { get; }
		protected abstract int Pernas { get; }
		protected abstract string Conjunto { get; }
		protected override int Barras => 12;
		public override void SetStaticDefaults() => ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
		public override bool IsArmorSet(Item head, Item body, Item legs) => body.type == Peito && legs.type == Pernas;
		public override void ArmorSetShadows(Player player) => player.armorEffectDrawShadowSubtle = true;
		public override void UpdateArmorSet(Player player) {
			player.setBonus = Language.GetTextValue("Mods.EcosDoAbismo.ArmorSetBonuses." + Conjunto);
			Bonus(player);
		}
		protected abstract void Bonus(Player player);
	}
	public abstract class PeitoNordico : PecaNordica { protected override int Barras => 20; }
	public abstract class PernasNordicas : PecaNordica { protected override int Barras => 16; }

	// ------------------------------------------------------------------ Melee: Rubi de Brasa
	[AutoloadEquip(EquipType.Head)]
	public class ElmoDeRubi : CapaceteNordico
	{
		protected override int Defesa => 8; protected override int Barra => ModContent.ItemType<BarraDeRubiDeBrasa>();
		protected override int Peito => ModContent.ItemType<PeitoralDeRubi>(); protected override int Pernas => ModContent.ItemType<GrevasDeRubi>();
		protected override string Conjunto => "Rubi";
		public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Melee) += 0.08f;
		protected override void Bonus(Player player) {
			var mp = player.GetModPlayer<ArmadurasNordicasPlayer>();
			mp.melee = true;
			if (player.statLife < player.statLifeMax2 / 2) { player.GetDamage(DamageClass.Melee) += 0.15f; player.GetAttackSpeed(DamageClass.Melee) += 0.10f; }
		}
	}
	[AutoloadEquip(EquipType.Body)]
	public class PeitoralDeRubi : PeitoNordico
	{
		protected override int Defesa => 10; protected override int Barra => ModContent.ItemType<BarraDeRubiDeBrasa>();
		public override void UpdateEquip(Player player) { player.GetAttackSpeed(DamageClass.Melee) += 0.08f; player.endurance += 0.04f; }
	}
	[AutoloadEquip(EquipType.Legs)]
	public class GrevasDeRubi : PernasNordicas
	{
		protected override int Defesa => 8; protected override int Barra => ModContent.ItemType<BarraDeRubiDeBrasa>();
		public override void UpdateEquip(Player player) { player.GetCritChance(DamageClass.Melee) += 6f; player.moveSpeed += 0.06f; }
	}

	// ------------------------------------------------------------------ Mago: Prata Glacial
	[AutoloadEquip(EquipType.Head)]
	public class DiademaGlacial : CapaceteNordico
	{
		protected override int Defesa => 4; protected override int Barra => ModContent.ItemType<BarraDePrataGlacial>();
		protected override int Peito => ModContent.ItemType<VesteGlacial>(); protected override int Pernas => ModContent.ItemType<BotasGlaciais>();
		protected override string Conjunto => "Glacial";
		public override void UpdateEquip(Player player) { player.GetDamage(DamageClass.Magic) += 0.10f; player.statManaMax2 += 60; }
		protected override void Bonus(Player player) { player.GetModPlayer<ArmadurasNordicasPlayer>().mago = true; player.manaCost -= 0.15f; }
	}
	[AutoloadEquip(EquipType.Body)]
	public class VesteGlacial : PeitoNordico
	{
		protected override int Defesa => 6; protected override int Barra => ModContent.ItemType<BarraDePrataGlacial>();
		public override void UpdateEquip(Player player) { player.GetCritChance(DamageClass.Magic) += 8f; player.manaRegenBonus += 25; }
	}
	[AutoloadEquip(EquipType.Legs)]
	public class BotasGlaciais : PernasNordicas
	{
		protected override int Defesa => 5; protected override int Barra => ModContent.ItemType<BarraDePrataGlacial>();
		public override void UpdateEquip(Player player) { player.GetDamage(DamageClass.Magic) += 0.08f; player.moveSpeed += 0.08f; }
	}

	// ------------------------------------------------------------------ Invocador: Esmeralda Nórdica
	[AutoloadEquip(EquipType.Head)]
	public class ElmoDeEsmeralda : CapaceteNordico
	{
		protected override int Defesa => 3; protected override int Barra => ModContent.ItemType<BarraDeEsmeraldaNordica>();
		protected override int Peito => ModContent.ItemType<CouracaDeEsmeralda>(); protected override int Pernas => ModContent.ItemType<PerneirasDeEsmeralda>();
		protected override string Conjunto => "Esmeralda";
		public override void UpdateEquip(Player player) { player.maxMinions += 1; player.GetDamage(DamageClass.Summon) += 0.08f; }
		protected override void Bonus(Player player) { player.GetModPlayer<ArmadurasNordicasPlayer>().invocador = true; player.maxMinions += 1; player.maxTurrets += 1; }
	}
	[AutoloadEquip(EquipType.Body)]
	public class CouracaDeEsmeralda : PeitoNordico
	{
		protected override int Defesa => 6; protected override int Barra => ModContent.ItemType<BarraDeEsmeraldaNordica>();
		public override void UpdateEquip(Player player) { player.maxMinions += 1; player.GetDamage(DamageClass.Summon) += 0.08f; }
	}
	[AutoloadEquip(EquipType.Legs)]
	public class PerneirasDeEsmeralda : PernasNordicas
	{
		protected override int Defesa => 4; protected override int Barra => ModContent.ItemType<BarraDeEsmeraldaNordica>();
		public override void UpdateEquip(Player player) { player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.12f; player.moveSpeed += 0.08f; }
	}

	// ------------------------------------------------------------------ Rúnico: Ametista Rúnica
	[AutoloadEquip(EquipType.Head)]
	public class ElmoRunico : CapaceteNordico
	{
		protected override int Defesa => 5; protected override int Barra => ModContent.ItemType<BarraDeAmetistaRunica>();
		protected override int Peito => ModContent.ItemType<PeitoralRunico>(); protected override int Pernas => ModContent.ItemType<GrevasRunicas>();
		protected override string Conjunto => "Runico";
		public override void UpdateEquip(Player player) => player.GetDamage<DanoRunico>() += 0.10f;
		protected override void Bonus(Player player) { player.GetModPlayer<ArmadurasNordicasPlayer>().runico = true; player.GetDamage<DanoRunico>() += 0.15f; }
	}
	[AutoloadEquip(EquipType.Body)]
	public class PeitoralRunico : PeitoNordico
	{
		protected override int Defesa => 7; protected override int Barra => ModContent.ItemType<BarraDeAmetistaRunica>();
		public override void UpdateEquip(Player player) { player.GetCritChance<DanoRunico>() += 8f; player.GetAttackSpeed<DanoRunico>() += 0.06f; }
	}
	[AutoloadEquip(EquipType.Legs)]
	public class GrevasRunicas : PernasNordicas
	{
		protected override int Defesa => 5; protected override int Barra => ModContent.ItemType<BarraDeAmetistaRunica>();
		public override void UpdateEquip(Player player) { player.GetDamage<DanoRunico>() += 0.08f; player.moveSpeed += 0.06f; }
	}

	// ------------------------------------------------------------------ bônus e capas
	public class ArmadurasNordicasPlayer : ModPlayer
	{
		public bool melee, mago, invocador, runico;

		public override void ResetEffects() => melee = mago = invocador = runico = false;

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			if (melee && item.DamageType.CountsAsClass(DamageClass.Melee)) target.AddBuff(BuffID.OnFire3, 180);
			if (mago && item.DamageType.CountsAsClass(DamageClass.Magic)) target.AddBuff(BuffID.Frostburn2, 180);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (melee && proj.DamageType.CountsAsClass(DamageClass.Melee)) target.AddBuff(BuffID.OnFire3, 180);
			if (mago && proj.DamageType.CountsAsClass(DamageClass.Magic)) target.AddBuff(BuffID.Frostburn2, 180);
			if (invocador && (proj.minion || proj.sentry || ProjectileID.Sets.MinionShot[proj.type] || ProjectileID.Sets.IsAWhip[proj.type])) target.AddBuff(BuffID.Poisoned, 240);
		}

		/// <summary>Põe a capa do peitoral equipado (ou do vanity) nas costas, se nada mais estiver lá.</summary>
		public override void FrameEffects() {
			Item peito = !Player.armor[11].IsAir ? Player.armor[11] : Player.armor[1];
			if (peito.IsAir || Player.back > 0) return;
			if (Capas.Slot.TryGetValue(peito.type, out int slot)) Player.back = slot;
		}
	}

	/// <summary>Registra a textura "_Capa" de cada peitoral como um item de costas.</summary>
	public class Capas : ModSystem
	{
		public static readonly Dictionary<int, int> Slot = new();
		private static readonly (string pasta, string item)[] Lista = {
			("Armor/Nordicas", "PeitoralDeRubi"), ("Armor/Nordicas", "VesteGlacial"), ("Armor/Nordicas", "CouracaDeEsmeralda"),
			("Armor/Nordicas", "PeitoralRunico"), ("Lich/Armadura", "MantoDoLich"),
		};

		public override void Load() {
			if (Main.dedServ) return;
			foreach (var (pasta, item) in Lista)
				EquipLoader.AddEquipTexture(Mod, $"EcosDoAbismo/Content/Items/{pasta}/{item}_Capa", EquipType.Back, name: item + "_Capa");
		}

		public override void PostSetupContent() {
			if (Main.dedServ) return;
			foreach (var (_, item) in Lista)
				Slot[ModContent.Find<ModItem>("EcosDoAbismo/" + item).Type] = EquipLoader.GetEquipSlot(Mod, item + "_Capa", EquipType.Back);
		}

		public override void Unload() => Slot.Clear();
	}
}
