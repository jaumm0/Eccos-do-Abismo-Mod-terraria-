using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Systems;
using EcosDoAbismo.Content.Items.Materials.Barras;
using EcosDoAbismo.Content.NPCs.Bosses.Odin;
using EcosDoAbismo.Content.Projectiles.Odin;
using EcosDoAbismo.Content.Subworlds;
using EcosDoAbismo.Content.Tiles.Forjas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Odin
{
	// Itens de Odin, o Pai de Todos. Sprites tirados das folhas do João: a Gungnir (lança da pose de morte), o anel de
	// runas (Runa de Bifröst), o orbe rúnico (Olho de Mímir) e os corvos.

	/// <summary>Runa de Bifröst: abre a ponte para a Arena Rúnica e traz de volta. Não é consumida.</summary>
	public class RunaDeBifrost : ModItem
	{
		public override void SetStaticDefaults() { Item.ResearchUnlockCount = 1; }
		public override void SetDefaults() {
			Item.width = 34; Item.height = 35; Item.maxStack = 1;
			Item.useStyle = ItemUseStyleID.HoldUp; Item.useTime = Item.useAnimation = 60;
			Item.rare = ItemRarityID.Yellow; Item.value = Item.buyPrice(gold: 10);
			Item.UseSound = SoundID.Item8 with { Pitch = -0.4f };
		}
		public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<OdinPaiDeTodos>());
		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer) return true;
			Fx.Burst(player.Center, 50f, 30, DustID.IceTorch, 4f);
			Fx.Shake(4f);
			Color voz = new(120, 200, 255);
			if (SubworldSystem.IsActive<ArenaRunicaSubworld>()) {
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.ArenaRunicaVolta"), voz);
				SubworldSystem.Exit();
			}
			else {
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.ArenaRunicaVai"), voz);
				SubworldSystem.Enter<ArenaRunicaSubworld>();
			}
			return true;
		}
		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ModContent.ItemType<BarraDePrataGlacial>(), 5).AddIngredient(ModContent.ItemType<BarraDeRubiDeBrasa>(), 5)
			.AddIngredient(ModContent.ItemType<BarraDeAmetistaRunica>(), 5).AddIngredient(ModContent.ItemType<BarraDeEsmeraldaNordica>(), 5)
			.AddIngredient(ItemID.Ectoplasm, 10)
			.AddTile(ModContent.TileType<ForjaDeOdinTile>()).Register();
	}

	/// <summary>Olho de Mímir: oferecido na Arena Rúnica, chama Odin, o Pai de Todos. Só depois do Golem.</summary>
	public class OlhoDeMimir : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
			ItemID.Sets.SortingPriorityBossSpawns[Type] = 14;
		}
		public override void SetDefaults() {
			Item.width = 36; Item.height = 40; Item.maxStack = 20; Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp; Item.useTime = Item.useAnimation = 45;
			Item.rare = ItemRarityID.Yellow; Item.value = Item.buyPrice(gold: 5);
			Item.UseSound = SoundID.Item119 with { Pitch = -0.5f };
		}
		public override bool CanUseItem(Player player) {
			if (NPC.AnyNPCs(ModContent.NPCType<OdinPaiDeTodos>())) return false;
			if (!ArenaRunicaSystem.Ativa) {
				if (player.whoAmI == Main.myPlayer) Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.OdinSoNaArena"), new Color(120, 200, 255));
				return false;
			}
			if (!NPC.downedGolemBoss) {
				if (player.whoAmI == Main.myPlayer) Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.OdinAindaNao"), new Color(120, 200, 255));
				return false;
			}
			return true;
		}
		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer) {
				int type = ModContent.NPCType<OdinPaiDeTodos>();
				if (Main.netMode == NetmodeID.SinglePlayer) NPC.SpawnOnPlayer(player.whoAmI, type);
				else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
			}
			return true;
		}
		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ItemID.LihzahrdPowerCell).AddIngredient(ItemID.Ectoplasm, 8)
			.AddIngredient(ItemID.SoulofSight, 3).AddIngredient(ItemID.SoulofMight, 3).AddIngredient(ItemID.SoulofFright, 3)
			.AddTile(ModContent.TileType<ForjaDeOdinTile>()).Register();
	}

	/// <summary>Gungnir: a lança de Odin. Arremessada, atravessa e faz cair estilhaços de gelo sobre quem acerta.</summary>
	public class Gungnir : ModItem
	{
		public override void SetDefaults() {
			Item.DamageType = DamageClass.Melee;
			Item.damage = 165; Item.knockBack = 6f; Item.crit = 10;
			Item.useStyle = ItemUseStyleID.Swing; Item.useTime = Item.useAnimation = 22;
			Item.autoReuse = true; Item.noMelee = true; Item.noUseGraphic = true;
			Item.shoot = ModContent.ProjectileType<GungnirAmiga>(); Item.shootSpeed = 22f;
			Item.UseSound = SoundID.Item1 with { Pitch = -0.4f };
			Item.width = 71; Item.height = 72;
			Item.rare = ItemRarityID.Red; Item.value = Item.sellPrice(gold: 20);
		}
	}

	/// <summary>Gungnir arremessada pelo jogador.</summary>
	public class GungnirAmiga : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinGungnir";
		public override void SetStaticDefaults() { ProjectileID.Sets.TrailCacheLength[Type] = 6; ProjectileID.Sets.TrailingMode[Type] = 2; }
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 26; Projectile.friendly = true; Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 4; Projectile.timeLeft = 90; Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = 12;
			Projectile.extraUpdates = 1; Projectile.scale = 0.7f;
		}
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 1.2f);
			if (Main.rand.NextBool(3)) { Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, -Projectile.velocity * 0.1f, 0, default, 1.2f); d.noGravity = true; }
		}
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Frostburn2, 240);
			if (Projectile.owner != Main.myPlayer) return;
			for (int i = 0; i < 3; i++) {
				Vector2 de = target.Center + new Vector2(Main.rand.NextFloat(-80, 80), -420f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), de, Vector2.Normalize(target.Center - de) * 18f, ModContent.ProjectileType<EstilhacoDeGungnir>(), Projectile.damage / 3, 2f, Projectile.owner, i);
			}
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			Vector2 o = new(t.Width - 8, t.Height / 2f);
			for (int i = Projectile.oldPos.Length - 1; i > 0; i--)
				Main.EntitySpriteDraw(t, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, new Color(80, 170, 255, 0) * (0.3f * (1f - i / 6f)), Projectile.oldRot[i], o, Projectile.scale, SpriteEffects.None);
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, o, Projectile.scale, SpriteEffects.None);
			return false;
		}
	}

	/// <summary>Estilhaço que cai sobre o alvo da Gungnir.</summary>
	public class EstilhacoDeGungnir : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinEstilhaco0";
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 18; Projectile.friendly = true; Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1; Projectile.timeLeft = 60; Projectile.tileCollide = false;
		}
		public override void AI() { Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2; }
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = OdinArte.Tex("OdinEstilhaco" + ((int)Projectile.ai[0] % 5));
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, new Vector2(t.Width / 2f, t.Height * 0.8f), 0.8f, SpriteEffects.None);
			return false;
		}
		public override void OnKill(int timeLeft) { for (int i = 0; i < 4; i++) Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Ice); }
	}

	/// <summary>Cajado dos Corvos: chama Hugin e Munin, corvos de Odin que mergulham nos inimigos.</summary>
	public class CajadoDosCorvos : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}
		public override void SetDefaults() {
			Item.damage = 95; Item.DamageType = DamageClass.Summon; Item.mana = 12; Item.knockBack = 3f;
			Item.width = 74; Item.height = 80;
			Item.useStyle = ItemUseStyleID.Swing; Item.useTime = Item.useAnimation = 30;
			Item.noMelee = true; Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Red; Item.value = Item.sellPrice(gold: 20);
			Item.buffType = ModContent.BuffType<CorvosDeOdinBuff>();
			Item.shoot = ModContent.ProjectileType<CorvoDeOdinMinion>();
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}
	}

	public class CorvosDeOdinBuff : ModBuff
	{
		public override void SetStaticDefaults() { Main.buffNoSave[Type] = true; Main.buffNoTimeDisplay[Type] = true; }
		public override void Update(Player player, ref int buffIndex) {
			if (player.ownedProjectileCounts[ModContent.ProjectileType<CorvoDeOdinMinion>()] > 0) player.buffTime[buffIndex] = 18000;
			else { player.DelBuff(buffIndex); buffIndex--; }
		}
	}

	/// <summary>Corvo de Odin (minion): voa em volta do dono e mergulha no inimigo mais próximo.</summary>
	public class CorvoDeOdinMinion : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinCorvo";
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 4; Main.projPet[Type] = true;
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 30; Projectile.friendly = true; Projectile.minion = true;
			Projectile.DamageType = DamageClass.Summon; Projectile.minionSlots = 1f; Projectile.penetrate = -1;
			Projectile.tileCollide = false; Projectile.ignoreWater = true; Projectile.timeLeft = 2;
			Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = 14;
		}
		public override bool? CanCutTiles() => false;
		public override bool MinionContactDamage() => true;
		public override void AI() {
			Player dono = Main.player[Projectile.owner];
			if (!dono.active || dono.dead) { dono.ClearBuff(ModContent.BuffType<CorvosDeOdinBuff>()); return; }
			if (dono.HasBuff(ModContent.BuffType<CorvosDeOdinBuff>())) Projectile.timeLeft = 2;

			NPC alvo = null; float melhor = 1000f;
			if (dono.HasMinionAttackTargetNPC) { NPC n = Main.npc[dono.MinionAttackTargetNPC]; if (n.CanBeChasedBy()) alvo = n; }
			if (alvo == null) foreach (NPC n in Main.ActiveNPCs) {
				if (!n.CanBeChasedBy()) continue;
				float d = Vector2.Distance(n.Center, Projectile.Center);
				if (d < melhor && Vector2.Distance(n.Center, dono.Center) < 1100f) { melhor = d; alvo = n; }
			}
			if (alvo != null) {
				Vector2 quer = Vector2.Normalize(alvo.Center - Projectile.Center) * 16f;
				Projectile.velocity = (Projectile.velocity * 14f + quer) / 15f;
			}
			else {
				int i = 0; foreach (Projectile p in Main.ActiveProjectiles) { if (p.owner == Projectile.owner && p.type == Type && p.whoAmI < Projectile.whoAmI) i++; }
				Vector2 ponto = dono.Center + new Vector2((float)Math.Cos(Main.GameUpdateCount * 0.03f + i * 1.3f) * (60 + i * 18), -70 - (float)Math.Sin(Main.GameUpdateCount * 0.05f + i) * 20);
				Vector2 d = ponto - Projectile.Center;
				if (d.Length() > 2000f) Projectile.Center = dono.Center;
				Projectile.velocity = (Projectile.velocity * 20f + (d.Length() > 10 ? Vector2.Normalize(d) * Math.Min(12f, d.Length() / 10f) : Vector2.Zero)) / 21f;
			}
			if (++Projectile.frameCounter >= 5) { Projectile.frameCounter = 0; Projectile.frame = (Projectile.frame + 1) % 4; }
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? -1 : 1;
			Projectile.rotation = MathHelper.Clamp(Projectile.velocity.Y * 0.04f * -Projectile.spriteDirection, -0.5f, 0.5f);
			Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.45f);
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			int ch = t.Height / 4; Rectangle q = new(0, Projectile.frame * ch, t.Width, ch);
			SpriteEffects fx = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, q, Color.Lerp(lightColor, Color.White, 0.4f), Projectile.rotation, q.Size() / 2f, 1f, fx);
			return false;
		}
	}
}
