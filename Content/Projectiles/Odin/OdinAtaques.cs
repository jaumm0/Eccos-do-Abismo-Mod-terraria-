using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.NPCs.Bosses.Odin;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Odin
{
	// Golpes de Odin, o Pai de Todos. Toda a arte vem das duas folhas do João (convertidas): a lança Gungnir, o raio de
	// gelo com runas, o orbe rúnico, o anel de runas, a meia-lua, os relâmpagos, os estilhaços, os espinhos e os corvos.

	public static class OdinArte
	{
		public static Texture2D Tex(string nome) => ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/Odin/" + nome).Value;
		public static Color Aditivo(float a) => new Color(a, a, a, 0f);

		/// <summary>Linha fina (aviso) de a até b.</summary>
		public static void Linha(SpriteBatch sb, Vector2 a, Vector2 b, Color cor, float grossura) {
			Texture2D px = TextureAssets.MagicPixel.Value;
			Vector2 d = b - a;
			sb.Draw(px, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), cor, d.ToRotation(), new Vector2(0, 0.5f), new Vector2(d.Length(), grossura), SpriteEffects.None, 0f);
		}

		/// <summary>Chão sólido (ou plataforma) abaixo de um ponto.</summary>
		public static Vector2 Chao(float x, float y) {
			int tx = Utils.Clamp((int)(x / 16), 10, Main.maxTilesX - 11);
			int ty = Utils.Clamp((int)(y / 16), 10, Main.maxTilesY - 11);
			for (int s = 0; s < 80; s++) {
				Tile t = Main.tile[tx, ty + s];
				if (t.HasTile && (Main.tileSolid[t.TileType] || Main.tileSolidTop[t.TileType])) return new Vector2(x, (ty + s) * 16);
			}
			return new Vector2(x, y + 400);
		}
	}

	/// <summary>Base dos golpes: hostil, sem colidir com blocos, desenho próprio.</summary>
	public abstract class OdinGolpe : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.hostile = true; Projectile.friendly = false;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
		}
		public override bool? CanCutTiles() => false;
	}

	// ------------------------------------------------------------------------------------------------ Gungnir arremessada

	/// <summary>Gungnir arremessada: voa reto e, ao cravar no chão (ou no fim do voo), faz os espinhos de gelo brotarem.</summary>
	public class OdinLancaArremessada : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinGungnir";
		public override void SetStaticDefaults() { ProjectileID.Sets.TrailCacheLength[Type] = 8; ProjectileID.Sets.TrailingMode[Type] = 2; }
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 34; Projectile.timeLeft = 150; Projectile.tileCollide = true; }
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 1.2f);
			if (Main.rand.NextBool(2)) { Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, -Projectile.velocity * 0.15f, 0, default, 1.5f); d.noGravity = true; }
		}
		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item89 with { Pitch = -0.3f }, Projectile.Center);
			if (!Main.dedServ) Fx.Shake(6f);
			if (Main.myPlayer != Projectile.owner) return;
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<OdinImpactoVisual>(), 0, 0, Projectile.owner);
			for (int s = -1; s <= 1; s++) {
				Vector2 c = OdinArte.Chao(Projectile.Center.X + s * 90f, Projectile.Center.Y - 60f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), c, Vector2.Zero, ModContent.ProjectileType<OdinErupcaoGelo>(), Projectile.damage, 0, Projectile.owner, Math.Abs(s) * 6);
			}
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			Vector2 origem = new(t.Width - 8, t.Height / 2f); // a ponta fica no centro do projétil
			for (int i = Projectile.oldPos.Length - 1; i > 0; i--) {
				float a = (1f - i / (float)Projectile.oldPos.Length) * 0.35f;
				Main.EntitySpriteDraw(t, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, new Color(80, 170, 255, 0) * a, Projectile.oldRot[i], origem, 1f, SpriteEffects.None);
			}
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, origem, 1f, SpriteEffects.None);
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ espinhos de gelo

	/// <summary>Erupção de espinhos de gelo a partir do chão. ai0 = espera (aviso) em ticks; ai1 = 1 para meio tamanho.</summary>
	public class OdinErupcaoGelo : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinErupcao";
		private const int Sobe = 7, Fica = 22, Some = 14;
		private int T => (int)Projectile.localAI[0];
		private float Esc => Projectile.ai[1] == 1 ? 0.65f : 1f;
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = 100; Projectile.height = 100; Projectile.timeLeft = 200; }
		public override void AI() {
			if (T == 0) { Projectile.Bottom = Projectile.Center; Projectile.localAI[1] = Projectile.Bottom.Y; Projectile.timeLeft = (int)Projectile.ai[0] + 25 + Sobe + Fica + Some; }
			Projectile.localAI[0]++;
			int depois = T - (int)Projectile.ai[0] - 25;
			Projectile.width = (int)(100 * Esc); Projectile.height = (int)(100 * Esc);
			Projectile.Bottom = new Vector2(Projectile.Center.X, Projectile.localAI[1]);
			if (depois < 0) {
				if (Main.rand.NextBool(2)) { Dust d = Dust.NewDustDirect(Projectile.Bottom + new Vector2(-50 * Esc, -6), (int)(100 * Esc), 6, DustID.IceTorch, 0, -1.5f, 0, default, 1.1f); d.noGravity = true; }
				return;
			}
			if (depois == 0) {
				SoundEngine.PlaySound(SoundID.Item28 with { Pitch = -0.2f, Volume = 0.7f }, Projectile.Bottom);
				for (int i = 0; i < 14; i++) Dust.NewDustDirect(Projectile.Bottom + new Vector2(-50 * Esc, -20), (int)(100 * Esc), 20, DustID.Ice, Main.rand.NextFloat(-3, 3), -5, 0, default, 1.2f);
			}
			Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 1f);
		}
		public override bool CanHitPlayer(Player target) { int d = T - (int)Projectile.ai[0] - 25; return d >= 0 && d < Sobe + Fica; }
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			int depois = T - (int)Projectile.ai[0] - 25;
			Vector2 base_ = new(Projectile.Center.X, Projectile.localAI[1]);
			if (depois < 0) {
				float a = 0.25f + 0.25f * (float)Math.Sin(T * 0.5f);
				OdinArte.Linha(Main.spriteBatch, base_ + new Vector2(-55 * Esc, -2), base_ + new Vector2(55 * Esc, -2), new Color(120, 200, 255, 0) * a, 4f);
				return false;
			}
			float sy = depois < Sobe ? depois / (float)Sobe * 1.15f : depois < Sobe + 4 ? 1.15f - (depois - Sobe) * 0.0375f : 1f;
			float alfa = depois > Sobe + Fica ? 1f - (depois - Sobe - Fica) / (float)Some : 1f;
			Vector2 origem = new(t.Width / 2f, t.Height);
			Main.EntitySpriteDraw(t, base_ - Main.screenPosition + new Vector2(0, 4), null, Color.White * alfa, 0f, origem, new Vector2(Esc, sy * Esc), SpriteEffects.None);
			Main.EntitySpriteDraw(t, base_ - Main.screenPosition + new Vector2(0, 4), null, OdinArte.Aditivo(0.35f * alfa), 0f, origem, new Vector2(Esc, sy * Esc), SpriteEffects.None);
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ corvos

	/// <summary>Corvo de Odin (Hugin e Munin): sai da mão dele, persegue o alvo com curva limitada e some em penas.</summary>
	public class OdinCorvoHostil : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinCorvo";
		public override void SetStaticDefaults() { Main.projFrames[Type] = 4; ProjectileID.Sets.TrailCacheLength[Type] = 5; ProjectileID.Sets.TrailingMode[Type] = 0; }
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 40; Projectile.timeLeft = 260; }
		public override void AI() {
			Player alvo = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] > 18 && Projectile.localAI[0] < 170 && alvo.active && !alvo.dead) {
				float vel = Projectile.velocity.Length();
				float alvoAng = (alvo.Center - Projectile.Center).ToRotation();
				float ang = Projectile.velocity.ToRotation().AngleTowards(alvoAng, 0.045f);
				Projectile.velocity = ang.ToRotationVector2() * Math.Min(vel + 0.08f, 13f);
			}
			if (++Projectile.frameCounter >= 5) { Projectile.frameCounter = 0; Projectile.frame = (Projectile.frame + 1) % 4; }
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? -1 : 1; // a arte olha para a esquerda
			Projectile.rotation = Projectile.velocity.X > 0 ? Projectile.velocity.ToRotation() : Projectile.velocity.ToRotation() + MathHelper.Pi;
			Projectile.rotation = MathHelper.Clamp(MathHelper.WrapAngle(Projectile.rotation), -0.6f, 0.6f);
			if (Main.rand.NextBool(12)) Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, 120, new Color(40, 50, 90), 0.8f).noGravity = true;
		}
		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) { Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Wraith, Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-2, 1), 0, new Color(30, 34, 60), 1.2f); d.noGravity = true; }
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			int ch = t.Height / 4; Rectangle q = new(0, Projectile.frame * ch, t.Width, ch);
			SpriteEffects fx = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			for (int i = Projectile.oldPos.Length - 1; i > 0; i--)
				Main.EntitySpriteDraw(t, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, q, new Color(60, 90, 180, 0) * (0.25f * (1f - i / 5f)), Projectile.rotation, q.Size() / 2f, 1.4f, fx);
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, q, Color.Lerp(lightColor, Color.White, 0.5f), Projectile.rotation, q.Size() / 2f, 1.4f, fx);
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ estilhaços

	/// <summary>
	/// Estilhaço de gelo. ai0 = ticks de aviso antes de cair (0 = já sai voando); ai1 = qual das 5 pedras de gelo.
	/// Com aviso, nasce parado no alto, mostra a linha de queda e despenca.
	/// </summary>
	public class OdinEstilhacoQueda : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinEstilhaco0";
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 22; Projectile.timeLeft = 240; }
		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] <= Projectile.ai[0]) {
				if (Projectile.localAI[0] == 1) Projectile.localAI[1] = Projectile.velocity.Length();
				Projectile.velocity = Vector2.Normalize(Projectile.velocity + new Vector2(0, 0.001f)) * 0.01f;
				return;
			}
			if (Projectile.localAI[0] == Projectile.ai[0] + 1 && Projectile.ai[0] > 0) {
				Projectile.velocity = Vector2.Normalize(Projectile.velocity) * Math.Max(14f, Projectile.localAI[1]);
				SoundEngine.PlaySound(SoundID.Item30 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
			if (Main.rand.NextBool(3)) { Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, -Projectile.velocity * 0.1f, 0, default, 1f); d.noGravity = true; }
			Lighting.AddLight(Projectile.Center, 0.15f, 0.35f, 0.7f);
		}
		public override bool CanHitPlayer(Player target) => Projectile.localAI[0] > Projectile.ai[0];
		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 5; i++) Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Ice, 0, 0, 0, default, 1f);
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = OdinArte.Tex("OdinEstilhaco" + Utils.Clamp((int)Projectile.ai[1], 0, 4));
			if (Projectile.localAI[0] <= Projectile.ai[0]) {
				Vector2 dir = Vector2.Normalize(Projectile.velocity + new Vector2(0, 0.001f));
				float a = 0.15f + 0.25f * (Projectile.localAI[0] / Math.Max(1f, Projectile.ai[0]));
				OdinArte.Linha(Main.spriteBatch, Projectile.Center, Projectile.Center + dir * 1400f, new Color(110, 190, 255, 0) * a, 2f);
				Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, OdinArte.Aditivo(a * 2f), dir.ToRotation() - MathHelper.PiOver2, new Vector2(t.Width / 2f, t.Height * 0.8f), 1f, SpriteEffects.None);
				return false;
			}
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, new Vector2(t.Width / 2f, t.Height * 0.8f), 1f, SpriteEffects.None);
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, OdinArte.Aditivo(0.4f), Projectile.rotation, new Vector2(t.Width / 2f, t.Height * 0.8f), 1f, SpriteEffects.None);
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ meia-lua

	/// <summary>Meia-lua de gelo cortada pela Gungnir: voa reta, acelerando, e atravessa tudo.</summary>
	public class OdinMeiaLuaOnda : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinMeiaLua";
		public override void SetStaticDefaults() { ProjectileID.Sets.TrailCacheLength[Type] = 6; ProjectileID.Sets.TrailingMode[Type] = 2; }
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 70; Projectile.timeLeft = 150; Projectile.alpha = 255; }
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver4;
			if (Projectile.alpha > 0) Projectile.alpha = Math.Max(0, Projectile.alpha - 30);
			if (Projectile.velocity.Length() < 20f) Projectile.velocity *= 1.025f;
			if (Projectile.timeLeft < 20) Projectile.alpha = (int)(255 * (1f - Projectile.timeLeft / 20f));
			Lighting.AddLight(Projectile.Center, 0.25f, 0.5f, 0.9f);
			if (Main.rand.NextBool(2)) { Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, 0, 0, 0, default, 1.2f); d.noGravity = true; d.velocity *= 0.3f; }
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			float op = 1f - Projectile.alpha / 255f;
			Vector2 o = t.Size() / 2f;
			float esc = 0.72f;
			for (int i = Projectile.oldPos.Length - 1; i > 0; i--)
				Main.EntitySpriteDraw(t, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, OdinArte.Aditivo(0.18f * op * (1f - i / 6f)), Projectile.oldRot[i], o, esc, SpriteEffects.None);
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Color.White * op, Projectile.rotation, o, esc, SpriteEffects.None);
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, OdinArte.Aditivo(0.45f * op), Projectile.rotation, o, esc, SpriteEffects.None);
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ relâmpagos

	/// <summary>Relâmpago que desce do céu num ponto do chão (Center = ponto do chão). ai0 = aviso em ticks.</summary>
	public class OdinRelampagoQueda : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinRelampago1";
		private const int Golpe = 20, Altura = 720;
		private int T => (int)Projectile.localAI[0];
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = 64; Projectile.height = Altura; Projectile.timeLeft = 300; }
		public override void AI() {
			if (T == 0) { Projectile.localAI[1] = Projectile.Center.Y; Projectile.timeLeft = (int)Projectile.ai[0] + Golpe + 2; }
			Projectile.localAI[0]++;
			Projectile.position = new Vector2(Projectile.Center.X - Projectile.width / 2f, Projectile.localAI[1] - Altura);
			int d = T - (int)Projectile.ai[0];
			Vector2 chao = new(Projectile.Center.X, Projectile.localAI[1]);
			if (d < 0) {
				if (Main.rand.NextBool(2)) { Dust p = Dust.NewDustDirect(chao + new Vector2(-30, -8), 60, 8, DustID.Electric, 0, -1, 0, default, 0.8f); p.noGravity = true; }
				return;
			}
			if (d == 0) {
				SoundEngine.PlaySound(SoundID.Item122 with { Pitch = 0.2f }, chao);
				if (!Main.dedServ) Fx.Shake(5f);
				for (int i = 0; i < 18; i++) { Dust p = Dust.NewDustDirect(chao + new Vector2(-40, -20), 80, 20, DustID.Electric, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-6, -1), 0, default, 1.3f); p.noGravity = true; }
			}
			Lighting.AddLight(chao, 0.6f, 0.9f, 1.6f);
		}
		public override bool CanHitPlayer(Player target) { int d = T - (int)Projectile.ai[0]; return d >= 0 && d < Golpe - 4; }
		public override bool PreDraw(ref Color lightColor) {
			int d = T - (int)Projectile.ai[0];
			Vector2 chao = new(Projectile.Center.X, Projectile.localAI[1]);
			if (d < 0) {
				float a = 0.15f + 0.35f * (T / Math.Max(1f, Projectile.ai[0]));
				OdinArte.Linha(Main.spriteBatch, chao, chao - new Vector2(0, Altura), new Color(140, 210, 255, 0) * a * 0.6f, 3f + 10f * (T / Math.Max(1f, Projectile.ai[0])));
				Texture2D anel = OdinArte.Tex("OdinAnel");
				Main.EntitySpriteDraw(anel, chao - Main.screenPosition, null, OdinArte.Aditivo(a), T * 0.05f, anel.Size() / 2f, new Vector2(0.55f, 0.18f), SpriteEffects.None);
				return false;
			}
			Texture2D t = OdinArte.Tex((d / 3) % 2 == 0 ? "OdinRelampago1" : "OdinRelampago2");
			float alfa = d < Golpe - 6 ? 1f : (Golpe - d) / 6f;
			SpriteEffects fx = ((d / 3) % 4 >= 2) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Vector2 escala = new(0.9f, Altura / (float)t.Height);
			Main.EntitySpriteDraw(t, chao - Main.screenPosition, null, OdinArte.Aditivo(alfa), 0f, new Vector2(t.Width / 2f, t.Height), escala, fx);
			Main.EntitySpriteDraw(t, chao - Main.screenPosition, null, OdinArte.Aditivo(alfa * 0.6f), 0f, new Vector2(t.Width / 2f, t.Height), escala * new Vector2(1.6f, 1f), fx);
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ selo rúnico

	/// <summary>Selo rúnico: o anel de runas fecha sobre o ponto e explode em estilhaços. ai0 = tempo para armar.</summary>
	public class OdinSeloRunico : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinAnel";
		private int T => (int)Projectile.localAI[0];
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 190; Projectile.timeLeft = 300; }
		public override void AI() {
			if (T == 0) Projectile.timeLeft = (int)Projectile.ai[0] + 16;
			Projectile.localAI[0]++;
			Projectile.velocity = Vector2.Zero;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.9f);
			if (T == (int)Projectile.ai[0]) {
				SoundEngine.PlaySound(SoundID.Item62 with { Pitch = 0.3f }, Projectile.Center);
				if (!Main.dedServ) Fx.Shake(5f);
				for (int i = 0; i < 26; i++) { Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, Main.rand.NextVector2Circular(9, 9), 0, default, 1.6f); d.noGravity = true; }
				if (Main.myPlayer == Projectile.owner) {
					for (int i = 0; i < 8; i++)
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / 8f + Projectile.ai[1]).ToRotationVector2() * 8f, ModContent.ProjectileType<OdinEstilhacoQueda>(), Projectile.damage * 3 / 4, 0, Projectile.owner, 0, i % 5);
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<OdinImpactoVisual>(), 0, 0, Projectile.owner, 0.8f);
				}
			}
		}
		public override bool CanHitPlayer(Player target) => T >= Projectile.ai[0] && T < Projectile.ai[0] + 8 && Vector2.Distance(target.Center, Projectile.Center) < 95f;
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			float arma = Math.Min(1f, T / Math.Max(1f, Projectile.ai[0]));
			if (T < Projectile.ai[0]) {
				float esc = MathHelper.Lerp(2.2f, 1.25f, arma * arma);
				Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Color.White * (0.4f + 0.6f * arma), T * 0.04f, t.Size() / 2f, esc, SpriteEffects.None);
				Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, OdinArte.Aditivo(0.3f + 0.4f * arma), -T * 0.03f, t.Size() / 2f, esc * 0.7f, SpriteEffects.None);
			}
			else {
				float f = (T - Projectile.ai[0]) / 16f;
				Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, OdinArte.Aditivo(1f - f), T * 0.04f, t.Size() / 2f, 1.25f + f * 0.8f, SpriteEffects.None);
			}
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ orbe rúnico

	/// <summary>
	/// Orbe rúnico. ai1 = 0: orbe de ataque, persegue devagar e estoura em estilhaços. ai1 = 1: o orbe que carrega na
	/// ponta da Gungnir antes do raio (preso ao Odin de índice ai0, sem dano; cresce e some quando o raio sai).
	/// </summary>
	public class OdinOrbeRunico : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinOrbe";
		private bool Carga => Projectile.ai[1] == 1;
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 60; Projectile.timeLeft = 170; }
		public override void AI() {
			Projectile.localAI[0]++;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 1.3f);
			if (Carga) {
				NPC odin = Main.npc[(int)Projectile.ai[0]];
				if (!odin.active || odin.ModNPC is not OdinPaiDeTodos o || !o.Carregando) { Projectile.Kill(); return; }
				Projectile.Center = o.PontaDaLanca();
				Projectile.timeLeft = 10;
				if (Main.rand.NextBool(2)) {
					Vector2 off = Main.rand.NextVector2CircularEdge(90, 90);
					Dust d = Dust.NewDustPerfect(Projectile.Center + off, DustID.IceTorch, -off * 0.08f, 0, default, 1.3f); d.noGravity = true;
				}
				return;
			}
			Player alvo = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
			if (Projectile.localAI[0] > 20 && alvo.active) {
				Vector2 quer = Vector2.Normalize(alvo.Center - Projectile.Center) * 6.5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, quer, 0.03f);
			}
			Projectile.rotation += 0.04f;
		}
		public override bool CanHitPlayer(Player target) => !Carga;
		public override void OnKill(int timeLeft) {
			if (Carga) return;
			SoundEngine.PlaySound(SoundID.Item27 with { Pitch = -0.2f }, Projectile.Center);
			if (Main.myPlayer != Projectile.owner) return;
			for (int i = 0; i < 8; i++)
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 7f, ModContent.ProjectileType<OdinEstilhacoQueda>(), Projectile.damage * 3 / 4, 0, Projectile.owner, 0, i % 5);
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<OdinImpactoVisual>(), 0, 0, Projectile.owner, 0.7f);
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			float esc = Carga ? MathHelper.Clamp(Projectile.localAI[0] / 70f, 0.1f, 1f) * 0.9f : 0.55f;
			float pul = 1f + 0.05f * (float)Math.Sin(Projectile.localAI[0] * 0.3f);
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Color.White * 0.9f, Projectile.rotation, t.Size() / 2f, esc * pul, SpriteEffects.None);
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, OdinArte.Aditivo(0.5f), Projectile.rotation, t.Size() / 2f, esc * pul * 1.08f, SpriteEffects.None);
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ raio de gelo

	/// <summary>
	/// Gungnir Desperta: o raio de gelo com runas que sai da ponta da lança. ai0 = índice do Odin; a direção é
	/// Projectile.rotation (o Odin vira o raio aos poucos na direção do alvo). Para no primeiro bloco sólido.
	/// </summary>
	public class OdinFeixeGungnir : OdinGolpe
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinFeixe";
		public const int Duracao = 130;
		private float Comprimento;
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 40; Projectile.timeLeft = Duracao; }
		public override void AI() {
			NPC odin = Main.npc[(int)Projectile.ai[0]];
			if (!odin.active || odin.ModNPC is not OdinPaiDeTodos o) { Projectile.Kill(); return; }
			Projectile.localAI[0]++;
			Projectile.Center = o.PontaDaLanca();
			Vector2 dir = Projectile.rotation.ToRotationVector2();
			Comprimento = 2400f;
			for (float s = 60f; s < 2400f; s += 16f) {
				Point p = (Projectile.Center + dir * s).ToTileCoordinates();
				if (!WorldGen.InWorld(p.X, p.Y, 2)) { Comprimento = s; break; }
				Tile t = Main.tile[p.X, p.Y];
				if (t.HasTile && Main.tileSolid[t.TileType] && !Main.tileSolidTop[t.TileType]) { Comprimento = s; break; }
			}
			Vector2 fim = Projectile.Center + dir * Comprimento;
			Lighting.AddLight(fim, 0.5f, 0.9f, 1.6f);
			DelegateMethods.v3_1 = new Vector3(0.3f, 0.6f, 1.2f);
			Utils.PlotTileLine(Projectile.Center, fim, 30f, DelegateMethods.CastLight);
			if (Main.rand.NextBool(1)) {
				Dust d = Dust.NewDustPerfect(fim, DustID.IceTorch, Main.rand.NextVector2Circular(6, 6) - dir * 3f, 0, default, 1.6f); d.noGravity = true;
				Dust e = Dust.NewDustPerfect(Projectile.Center + dir * Main.rand.NextFloat(Comprimento), DustID.IceTorch, Main.rand.NextVector2Circular(2, 2), 0, default, 1.1f); e.noGravity = true;
			}
			if (Projectile.localAI[0] % 20 == 1 && !Main.dedServ) Fx.Shake(3f);
		}
		private float Grossura => MathHelper.Clamp(Projectile.localAI[0] / 10f, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / 16f, 0f, 1f);
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Grossura < 0.5f) return false;
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.rotation.ToRotationVector2() * Comprimento, 60f * Grossura, ref _);
		}
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			Texture2D imp = OdinArte.Tex("OdinImpacto");
			float g = Grossura;
			if (g <= 0f) return false;
			Vector2 dir = Projectile.rotation.ToRotationVector2();
			float passo = t.Width - 2;
			float desliza = (Projectile.localAI[0] * 14f) % passo;
			Vector2 o = new(0, t.Height / 2f);
			for (float s = -desliza; s < Comprimento; s += passo) {
				float ini = Math.Max(0, s), fimSeg = Math.Min(Comprimento, s + passo);
				if (fimSeg <= ini) continue;
				int srcX = (int)(ini - s), srcW = (int)(fimSeg - ini);
				if (srcW <= 0) continue;
				Rectangle src = new(srcX, 0, Math.Min(srcW, t.Width - srcX), t.Height);
				Vector2 pos = Projectile.Center + dir * ini - Main.screenPosition;
				Main.EntitySpriteDraw(t, pos, src, OdinArte.Aditivo(1f), Projectile.rotation, o, new Vector2(1f, g), SpriteEffects.None);
			}
			// boca do raio (brilho) e o estouro no fim
			Main.EntitySpriteDraw(imp, Projectile.Center - Main.screenPosition, null, OdinArte.Aditivo(0.7f * g), Projectile.rotation, imp.Size() / 2f, 0.6f * g, SpriteEffects.None);
			Vector2 fim = Projectile.Center + dir * Comprimento - Main.screenPosition;
			float pul = 1f + 0.08f * (float)Math.Sin(Projectile.localAI[0] * 0.8f);
			Main.EntitySpriteDraw(imp, fim, null, OdinArte.Aditivo(g), Projectile.rotation, imp.Size() / 2f, 1.1f * g * pul, SpriteEffects.None);
			return false;
		}
	}

	// ------------------------------------------------------------------------------------------------ impacto (visual)

	/// <summary>Estouro de gelo (só visual). ai0 = escala (0 = 1).</summary>
	public class OdinImpactoVisual : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Odin/OdinImpacto";
		public override void SetDefaults() { Projectile.width = Projectile.height = 10; Projectile.timeLeft = 24; Projectile.tileCollide = false; Projectile.ignoreWater = true; Projectile.penetrate = -1; }
		public override void AI() { Projectile.velocity = Vector2.Zero; Lighting.AddLight(Projectile.Center, 0.4f, 0.7f, 1.2f); }
		public override bool PreDraw(ref Color lightColor) {
			Texture2D t = TextureAssets.Projectile[Type].Value;
			float f = 1f - Projectile.timeLeft / 24f, esc = (Projectile.ai[0] <= 0 ? 1f : Projectile.ai[0]) * (0.6f + f * 0.7f);
			Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, OdinArte.Aditivo(1f - f), Projectile.whoAmI * 0.7f, t.Size() / 2f, esc, SpriteEffects.None);
			return false;
		}
	}
}
