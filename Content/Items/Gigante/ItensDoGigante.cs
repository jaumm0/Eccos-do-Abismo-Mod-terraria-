using EcosDoAbismo.Content.Items.Materials.Barras;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.Projectiles.Gigante;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Gigante
{
	// Itens do Gigante Nórdico. Sprites desenhados no pixelfx (src/fx/gigante/itens.js).

	/// <summary>Chifre do Gigante: tocado na neve, chama o Gigante Nórdico. Não é consumido.</summary>
	public class ChifreDoGigante : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
			ItemID.Sets.SortingPriorityBossSpawns[Type] = 13;
		}
		public override void SetDefaults() {
			Item.width = 38; Item.height = 32;
			Item.maxStack = 1;
			Item.useTime = Item.useAnimation = 45;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item113 with { Pitch = -0.8f };
		}
		public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<GiganteNordico>());
		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer) {
				int type = ModContent.NPCType<GiganteNordico>();
				if (Main.netMode == NetmodeID.SinglePlayer) NPC.SpawnOnPlayer(player.whoAmI, type);
				else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
			}
			return true;
		}
		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ModContent.ItemType<BarraDePrataGlacial>(), 8).AddIngredient(ItemID.IceBlock, 30).AddIngredient(ItemID.SoulofNight, 3)
			.AddTile(TileID.Anvils).Register();
	}

	/// <summary>Machado do Gelo Eterno: o machado do Gigante. Cada golpe solta uma meia-lua de gelo que atravessa.</summary>
	public class MachadoDoGeloEterno : ModItem
	{
		public override void SetDefaults() {
			Item.DamageType = DamageClass.Melee;
			Item.damage = 82; Item.knockBack = 7f; Item.crit = 6;
			Item.useStyle = ItemUseStyleID.Swing; Item.useTime = Item.useAnimation = 28;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<CorteDoMachado>(); Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item71 with { Pitch = -0.4f };
			Item.width = Item.height = 68;
			Item.rare = ItemRarityID.Pink; Item.value = Item.sellPrice(gold: 6);
			Item.axe = 30;
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position + Vector2.Normalize(velocity) * 30f, velocity, type, (int)(damage * 0.75f), knockback, player.whoAmI);
			return false;
		}
		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(2)) Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.IceTorch, 0, 0, 100, default, 1.4f).noGravity = true;
		}
		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn2, 300);
	}

	/// <summary>Coração Glacial: defesa, imunidade ao frio e estilhaços de gelo quando o portador é ferido.</summary>
	public class CoracaoGlacial : ModItem
	{
		public override void SetDefaults() {
			Item.width = 32; Item.height = 24;
			Item.accessory = true; Item.defense = 6;
			Item.rare = ItemRarityID.Pink; Item.value = Item.sellPrice(gold: 5);
		}
		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.buffImmune[BuffID.Chilled] = player.buffImmune[BuffID.Frozen] = player.buffImmune[BuffID.Frostburn] = player.buffImmune[BuffID.Frostburn2] = true;
			player.GetModPlayer<CoracaoGlacialPlayer>().ativo = true;
		}
	}

	public class CoracaoGlacialPlayer : ModPlayer
	{
		public bool ativo;
		private int recarga;
		public override void ResetEffects() => ativo = false;
		public override void PostUpdate() { if (recarga > 0) recarga--; }
		public override void OnHurt(Player.HurtInfo info) {
			if (!ativo || recarga > 0 || Player.whoAmI != Main.myPlayer) return;
			recarga = 60;
			int dano = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(45);
			for (int i = 0; i < 8; i++) {
				Vector2 v = Vector2.UnitX.RotatedBy(i * MathHelper.TwoPi / 8) * 9f;
				Projectile.NewProjectile(Player.GetSource_Misc("CoracaoGlacial"), Player.Center, v, ModContent.ProjectileType<EstilhacoAmigo>(), dano, 3f, Player.whoAmI);
			}
		}
	}
}
