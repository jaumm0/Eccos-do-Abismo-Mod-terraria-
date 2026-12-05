using EcosDoAbismo.Content.Buffs.Elementais;
using EcosDoAbismo.Content.Items.Materials.Barras;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Elementais
{
	// Armas, acessórios e poções dos três elementos, a partir dos desenhos do João:
	// Fogo (Rubi de Brasa), Gelo (Prata Glacial) e Natureza (Esmeralda Nórdica).

	public enum Elemento { Fogo, Gelo, Natureza }

	public static class Elem
	{
		public static int Barra(Elemento e) => e switch {
			Elemento.Fogo => ModContent.ItemType<BarraDeRubiDeBrasa>(),
			Elemento.Gelo => ModContent.ItemType<BarraDePrataGlacial>(),
			_ => ModContent.ItemType<BarraDeEsmeraldaNordica>(),
		};
		public static int Debuff(Elemento e) => e switch { Elemento.Fogo => BuffID.OnFire3, Elemento.Gelo => BuffID.Frostburn2, _ => BuffID.Poisoned };
		public static int Poeira(Elemento e) => e switch { Elemento.Fogo => DustID.SolarFlare, Elemento.Gelo => DustID.IceTorch, _ => DustID.GreenFairy };
	}

	// ================================================================== espadas (corpo a corpo)
	public abstract class EspadaElemental : ModItem
	{
		protected abstract Elemento El { get; }
		public override void SetDefaults() {
			Item.DamageType = DamageClass.Melee;
			Item.damage = 46; Item.knockBack = 6f; Item.crit = 6;
			Item.useStyle = ItemUseStyleID.Swing; Item.useTime = Item.useAnimation = 22;
			Item.autoReuse = true; Item.useTurn = false;
			Item.shoot = ModContent.ProjectileType<CorteElemental>(); Item.shootSpeed = 9f;
			Item.UseSound = SoundID.Item1;
			Item.width = 58; Item.height = 60; Item.scale = 1.1f;
			Item.rare = ItemRarityID.LightRed; Item.value = Item.sellPrice(gold: 3);
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.7f), knockback, player.whoAmI, (int)El);
			return false;
		}
		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(2)) Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, Elem.Poeira(El), 0, 0, 100, default, 1.4f).noGravity = true;
		}
		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(Elem.Debuff(El), 240);
		public override void AddRecipes() => CreateRecipe().AddIngredient(Elem.Barra(El), 14).AddTile(TileID.Anvils).Register();
	}
	public class EspadaFlamejante : EspadaElemental { protected override Elemento El => Elemento.Fogo; }
	public class EspadaCongelante : EspadaElemental { protected override Elemento El => Elemento.Gelo; }
	public class EspadaSilvestre : EspadaElemental { protected override Elemento El => Elemento.Natureza; }

	// ================================================================== arcos (à distância): toda flecha vira uma flecha do elemento
	public abstract class ArcoElemental : ModItem
	{
		protected abstract Elemento El { get; }
		public override void SetDefaults() {
			Item.DefaultToBow(20, 10f, true);
			Item.SetWeaponValues(38, 2f, 4);
			Item.width = 24; Item.height = 44;
			Item.rare = ItemRarityID.LightRed; Item.value = Item.sellPrice(gold: 3);
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<FlechaElemental>(), damage, knockback, player.whoAmI, (int)El);
			return false;
		}
		public override Vector2? HoldoutOffset() => new Vector2(-2f, 0f);
		public override void AddRecipes() => CreateRecipe().AddIngredient(Elem.Barra(El), 12).AddTile(TileID.Anvils).Register();
	}
	public class ArcoFlamejante : ArcoElemental { protected override Elemento El => Elemento.Fogo; }
	public class ArcoCongelante : ArcoElemental { protected override Elemento El => Elemento.Gelo; }
	public class ArcoSilvestre : ArcoElemental { protected override Elemento El => Elemento.Natureza; }

	// ================================================================== cajados (mágico)
	public abstract class CajadoElemental : ModItem
	{
		protected abstract Elemento El { get; }
		public override void SetStaticDefaults() => Item.staff[Type] = true;
		public override void SetDefaults() {
			Item.DefaultToStaff(ModContent.ProjectileType<OrbeElemental>(), 11f, 24, 9);
			Item.SetWeaponValues(42, 4f, 4);
			Item.UseSound = SoundID.Item20;
			Item.width = Item.height = 56;
			Item.rare = ItemRarityID.LightRed; Item.value = Item.sellPrice(gold: 3);
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position + Vector2.Normalize(velocity) * 40f, velocity, type, damage, knockback, player.whoAmI, (int)El);
			return false;
		}
		public override void AddRecipes() => CreateRecipe().AddIngredient(Elem.Barra(El), 12).AddTile(TileID.Anvils).Register();
	}
	public class CajadoFlamejante : CajadoElemental { protected override Elemento El => Elemento.Fogo; }
	public class CajadoCongelante : CajadoElemental { protected override Elemento El => Elemento.Gelo; }
	public class CajadoSilvestre : CajadoElemental { protected override Elemento El => Elemento.Natureza; }

	// ================================================================== acessórios
	public abstract class AcessorioElemental : ModItem
	{
		protected abstract Elemento El { get; }
		protected virtual int Barras => 6;
		protected virtual int Defesa => 0;
		public override void SetDefaults() {
			Item.accessory = true; Item.defense = Defesa;
			Item.rare = ItemRarityID.LightRed; Item.value = Item.sellPrice(gold: 2);
			Item.width = Item.height = 24;
		}
		public override void AddRecipes() => CreateRecipe().AddIngredient(Elem.Barra(El), Barras).AddTile(TileID.Anvils).Register();
		// aura do anel no chão (some se o acessório estiver oculto)
		protected void Aura(Player p, bool oculto) { if (!oculto) p.GetModPlayer<EfeitosElementaisPlayer>().anel = (int)El; }
	}

	// escudos: defesa e proteção contra o próprio elemento
	public class EscudoFlamejante : AcessorioElemental
	{
		protected override Elemento El => Elemento.Fogo; protected override int Barras => 10; protected override int Defesa => 5;
		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.buffImmune[BuffID.OnFire] = player.buffImmune[BuffID.OnFire3] = player.buffImmune[BuffID.Burning] = true;
			player.noKnockback = true; player.thorns += 0.25f;
			player.GetModPlayer<EfeitosElementaisPlayer>().escudo = (int)El;
		}
	}
	public class EscudoCongelante : AcessorioElemental
	{
		protected override Elemento El => Elemento.Gelo; protected override int Barras => 10; protected override int Defesa => 6;
		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.buffImmune[BuffID.Chilled] = player.buffImmune[BuffID.Frozen] = player.buffImmune[BuffID.Frostburn] = true;
			player.noKnockback = true; player.endurance += 0.05f;
			player.GetModPlayer<EfeitosElementaisPlayer>().escudo = (int)El;
		}
	}
	public class EscudoSilvestre : AcessorioElemental
	{
		protected override Elemento El => Elemento.Natureza; protected override int Barras => 10; protected override int Defesa => 5;
		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.buffImmune[BuffID.Poisoned] = player.buffImmune[BuffID.Venom] = true;
			player.noKnockback = true; player.lifeRegen += 3;
			player.GetModPlayer<EfeitosElementaisPlayer>().escudo = (int)El;
		}
	}

	// anéis: dano da classe do elemento
	public class AnelFlamejante : AcessorioElemental { protected override Elemento El => Elemento.Fogo; public override void UpdateAccessory(Player p, bool h) { p.GetDamage(DamageClass.Melee) += 0.08f; p.GetAttackSpeed(DamageClass.Melee) += 0.05f; Aura(p, h); } }
	public class AnelCongelante : AcessorioElemental { protected override Elemento El => Elemento.Gelo; public override void UpdateAccessory(Player p, bool h) { p.GetDamage(DamageClass.Magic) += 0.08f; p.statManaMax2 += 20; Aura(p, h); } }
	public class AnelSilvestre : AcessorioElemental { protected override Elemento El => Elemento.Natureza; public override void UpdateAccessory(Player p, bool h) { p.maxMinions += 1; p.GetDamage(DamageClass.Summon) += 0.05f; Aura(p, h); } }

	// colares: crítico, mana e lacaios
	public class ColarFlamejante : AcessorioElemental { protected override Elemento El => Elemento.Fogo; public override void UpdateAccessory(Player p, bool h) { p.GetCritChance(DamageClass.Generic) += 5f; p.GetDamage(DamageClass.Ranged) += 0.06f; } }
	public class ColarCongelante : AcessorioElemental { protected override Elemento El => Elemento.Gelo; public override void UpdateAccessory(Player p, bool h) { p.manaRegenBonus += 30; p.manaCost -= 0.06f; } }
	public class ColarSilvestre : AcessorioElemental { protected override Elemento El => Elemento.Natureza; public override void UpdateAccessory(Player p, bool h) { p.GetDamage(DamageClass.Summon) += 0.08f; p.maxTurrets += 1; } }

	// botas: velocidade e um poder de terreno de cada elemento
	public class BotasFlamejantes : AcessorioElemental
	{
		protected override Elemento El => Elemento.Fogo; protected override int Barras => 8;
		public override void UpdateAccessory(Player p, bool h) { p.accRunSpeed = 6f; p.moveSpeed += 0.08f; p.fireWalk = true; p.lavaMax += 240; }
	}
	public class BotasCongelantes : AcessorioElemental
	{
		protected override Elemento El => Elemento.Gelo; protected override int Barras => 8;
		public override void UpdateAccessory(Player p, bool h) { p.accRunSpeed = 6f; p.moveSpeed += 0.08f; p.iceSkate = true; p.buffImmune[BuffID.Chilled] = true; }
	}
	public class BotasSilvestres : AcessorioElemental
	{
		protected override Elemento El => Elemento.Natureza; protected override int Barras => 8;
		public override void UpdateAccessory(Player p, bool h) { p.accRunSpeed = 6f; p.moveSpeed += 0.08f; p.jumpBoost = true; p.noFallDmg = true; }
	}

	// ================================================================== poções
	public abstract class PocaoElemental : ModItem
	{
		protected abstract Elemento El { get; }
		protected abstract int Buff { get; }
		protected abstract int Erva { get; }
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;
		public override void SetDefaults() {
			Item.width = 12; Item.height = 18;
			Item.useStyle = ItemUseStyleID.DrinkLiquid; Item.useAnimation = Item.useTime = 17;
			Item.useTurn = true; Item.UseSound = SoundID.Item3;
			Item.maxStack = Item.CommonMaxStack; Item.consumable = true;
			Item.rare = ItemRarityID.Orange; Item.value = Item.buyPrice(silver: 20);
			Item.buffType = Buff; Item.buffTime = 60 * 60 * 6;
		}
		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer)
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<PocaoAura>(), 0, 0, player.whoAmI, (int)El);
			return null;
		}
		public override void AddRecipes() =>
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(Erva).AddIngredient(Elem.Barra(El)).AddTile(TileID.Bottles).Register();
	}
	public class PocaoFlamejante : PocaoElemental { protected override Elemento El => Elemento.Fogo; protected override int Buff => ModContent.BuffType<FuriaDeBrasa>(); protected override int Erva => ItemID.Fireblossom; }
	public class PocaoCongelante : PocaoElemental { protected override Elemento El => Elemento.Gelo; protected override int Buff => ModContent.BuffType<MenteGlacial>(); protected override int Erva => ItemID.Shiverthorn; }
	public class PocaoSilvestre : PocaoElemental { protected override Elemento El => Elemento.Natureza; protected override int Buff => ModContent.BuffType<SeivaViva>(); protected override int Erva => ItemID.Daybloom; }
}

namespace EcosDoAbismo.Content.Buffs.Elementais
{
	public class FuriaDeBrasa : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			player.GetDamage(DamageClass.Melee) += 0.10f; player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
			if (Main.rand.NextBool(6)) Dust.NewDustDirect(player.position, player.width, player.height, DustID.Torch, 0, -1f, 100, default, 1.1f).noGravity = true;
		}
	}
	public class MenteGlacial : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) { player.GetDamage(DamageClass.Magic) += 0.10f; player.manaCost -= 0.10f; }
	}
	public class SeivaViva : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) { player.maxMinions += 1; player.lifeRegen += 2; }
	}
}
