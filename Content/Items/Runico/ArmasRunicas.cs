using EcosDoAbismo.Content.DamageClasses;
using EcosDoAbismo.Content.Items.Armor.Nordicas;
using EcosDoAbismo.Content.Items.Materials.Barras;
using EcosDoAbismo.Content.Items.Placeable.BiomaNordico;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Runico
{
	// Armas da classe Rúnica. Toda a arte é do pixelfx (tools/armaduras-nordicas).

	/// <summary>Runa Riscada: pedra com uma runa riscada; arremessada, explode depois de um instante.</summary>
	public class RunaRiscada : ModItem
	{
		public override void SetDefaults() {
			Item.DamageType = ModContent.GetInstance<DanoRunico>();
			Item.damage = 16; Item.knockBack = 3f; Item.crit = 4;
			Item.useStyle = ItemUseStyleID.Swing; Item.useTime = Item.useAnimation = 26;
			Item.noMelee = true; Item.noUseGraphic = true; Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<PedraRunicaLancada>(); Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item1;
			Item.width = 18; Item.height = 22;
			Item.rare = ItemRarityID.Blue; Item.value = Item.sellPrice(silver: 30);
		}

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient(ModContent.ItemType<PedraNordica>(), 20).AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.WorkBenches).Register();
	}

	/// <summary>Tomo de Ametista: grava um círculo rúnico no cursor, que arma e explode.</summary>
	public class TomoDeAmetista : ModItem
	{
		public override void SetDefaults() {
			Item.DamageType = ModContent.GetInstance<DanoRunico>();
			Item.damage = 40; Item.knockBack = 5f; Item.crit = 6;
			Item.useStyle = ItemUseStyleID.HoldUp; Item.useTime = Item.useAnimation = 30;
			Item.noMelee = true; Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<CirculoRunico>(); Item.shootSpeed = 1f;
			Item.UseSound = SoundID.Item8;
			Item.width = 22; Item.height = 28;
			Item.rare = ItemRarityID.Orange; Item.value = Item.sellPrice(gold: 2);
		}

		public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 alvo = Main.MouseWorld;
			Vector2 d = alvo - player.Center;
			if (d.Length() > 640f) alvo = player.Center + Vector2.Normalize(d) * 640f;
			Projectile.NewProjectile(source, alvo, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient(ModContent.ItemType<BarraDeAmetistaRunica>(), 14).AddIngredient(ItemID.Book).AddTile(TileID.Anvils).Register();
	}

	/// <summary>Uma folha animada simples desenhada no centro (frames na vertical).</summary>
	public abstract class FolhaRunica : ModProjectile
	{
		protected abstract int Frames { get; }
		protected virtual int Fps => 20;
		protected float Age => Projectile.localAI[0];

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			int fh = tex.Height / Frames, f = (int)(Age * Fps / 60f) % Frames;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, new Rectangle(0, f * fh, tex.Width, fh), Color.White * Projectile.Opacity,
				Projectile.rotation, new Vector2(tex.Width / 2f, fh / 2f), Projectile.scale, SpriteEffects.None);
			return false;
		}
	}

	public class PedraRunicaLancada : FolhaRunica
	{
		protected override int Frames => 1;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = ModContent.GetInstance<DanoRunico>();
			Projectile.penetrate = 1;
			Projectile.timeLeft = 50;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Projectile.velocity.Y += 0.25f;
			Projectile.rotation += Projectile.velocity.X * 0.05f;
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Vector2.Zero, 0, default, 1f).noGravity = true;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer)
				Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ExplosaoRunicaVioleta>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0.55f);
		}
	}

	/// <summary>Círculo rúnico: arma por 40 ticks e então detona.</summary>
	public class CirculoRunico : FolhaRunica
	{
		protected override int Frames => 12;
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 40;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 40;
			Projectile.DamageType = ModContent.GetInstance<DanoRunico>();
		}
		public override void AI() {
			Projectile.localAI[0]++;
			Projectile.scale = 0.6f + 0.4f * System.Math.Min(1f, Age / 10f);
			Lighting.AddLight(Projectile.Center, 0.4f, 0.15f, 0.6f);
		}
		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer)
				Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ExplosaoRunicaVioleta>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 1f);
		}
	}

	/// <summary>
	/// Explosão rúnica: dano em área nos primeiros quadros. ai[0] = escala. Com o conjunto Rúnico completo,
	/// cada explosão deixa um eco menor (ai[1] = 1 marca o eco, que não ecoa de novo).
	/// </summary>
	public class ExplosaoRunicaVioleta : FolhaRunica
	{
		protected override int Frames => 12;
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 80;
			Projectile.friendly = true;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.timeLeft = 36;
			Projectile.DamageType = ModContent.GetInstance<DanoRunico>();
		}
		public override void AI() {
			if (Projectile.localAI[0] == 0) {
				float s = Projectile.ai[0] <= 0 ? 1f : Projectile.ai[0];
				Projectile.scale = s;
				Projectile.Resize((int)(90 * s), (int)(90 * s));
				SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.3f, Volume = 0.6f * s }, Projectile.Center);
			}
			Projectile.localAI[0]++;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.9f);
			if (Projectile.localAI[0] == 18 && Projectile.ai[1] == 0 && Projectile.owner == Main.myPlayer
				&& Main.player[Projectile.owner].GetModPlayer<ArmadurasNordicasPlayer>().runico) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Main.rand.NextVector2Circular(30, 30), Vector2.Zero, Type, Projectile.damage / 2, 2f, Projectile.owner, Projectile.scale * 0.6f, 1);
			}
		}
		public override bool? CanDamage() => Projectile.localAI[0] < 10;
	}
}
