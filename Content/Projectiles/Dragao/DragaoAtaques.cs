using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Dragao
{
	// Golpes dos Dragões Gêmeos. Toda a arte foi desenhada no pixelfx (src/fx/dragao/*): água e vento para o
	// Dragão de Jade, fogo e brasa para o irmão, o Dragão Rubro.

	/// <summary>
	/// Base dos tiros que voam: toca a folha em loop, gira pela velocidade (a arte olha para a direita) e,
	/// quando some, solta um efeito de impacto (<see cref="OnPop"/>).
	/// </summary>
	public abstract class DragaoTiro : ModProjectile
	{
		protected abstract LichSheet Sheet { get; }
		protected virtual Vector3 LightColor => new Vector3(0.1f, 0.4f, 0.7f);
		protected virtual int Life => 240;
		protected virtual int Size => 22;
		protected float Age => Projectile.localAI[0];

		public override void SetDefaults() {
			Projectile.width = Projectile.height = Size;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Life;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Move();
			if (Projectile.velocity.LengthSquared() > 0.01f) Projectile.rotation = Projectile.velocity.ToRotation();
			if (Projectile.timeLeft < 12) Projectile.Opacity = Projectile.timeLeft / 12f;
			if (!Main.dedServ) Lighting.AddLight(Projectile.Center, LightColor);
		}

		protected virtual void Move() { }
		protected virtual void OnPop() { }

		public override void OnKill(int timeLeft) {
			if (Main.myPlayer == Projectile.owner) OnPop();
		}

		public override bool PreDraw(ref Color lightColor) {
			LichSheet s = Sheet;
			Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, s.Source(s.FrameAt(Age)),
				Color.White * Projectile.Opacity, Projectile.rotation, s.Pivot, Projectile.scale, SpriteEffects.None);
			return false;
		}

		protected void Spawn<T>(Vector2 at, int damage = 0, float ai0 = 0) where T : ModProjectile =>
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<T>(), damage, 0f, Projectile.owner, ai0);
	}

	// ================================================================== Jade: água e vento

	/// <summary>Bolha d'água: sai devagar da pérola, persegue o jogador de leve e estoura num respingo.</summary>
	public class Bolha : DragaoTiro
	{
		protected override LichSheet Sheet => DragaoSheets.Bolha;
		protected override int Life => 200;
		protected override int Size => 30;

		protected override void Move() {
			Player p = Main.player[(int)Projectile.ai[0]];
			if (p.active && !p.dead && Age > 20) {
				Vector2 want = (p.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 6.5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.025f);
			}
			Projectile.rotation = 0f;
		}

		public override void AI() { base.AI(); Projectile.rotation = 0f; }

		public override void OnHitPlayer(Player target, Player.HurtInfo info) => Projectile.Kill();

		protected override void OnPop() => Spawn<Respingo>(Projectile.Center, Projectile.damage);

		public override void OnKill(int timeLeft) {
			base.OnKill(timeLeft);
			if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item54 with { Pitch = 0.2f }, Projectile.Center);
		}
	}

	/// <summary>Respingo da bolha estourada: molha em volta por poucos quadros.</summary>
	public class Respingo : LichVfx
	{
		protected override LichSheet Sheet => DragaoSheets.Respingo;
		protected override Vector3 LightColor => new Vector3(0.1f, 0.45f, 0.8f);
		public override void SetDefaults() { base.SetDefaults(); Projectile.hostile = true; }
		protected override bool Hurts => Age < 8 && Projectile.damage > 0;
		protected override Rectangle HurtBox => Utils.CenteredRectangle(Projectile.Center, new Vector2(70));
	}

	/// <summary>Lâmina de vento: corta reto e acelera. ai[0] = aceleração extra (0 = padrão).</summary>
	public class LaminaDeVento : DragaoTiro
	{
		protected override LichSheet Sheet => DragaoSheets.LaminaDeVento;
		protected override Vector3 LightColor => new Vector3(0.3f, 0.55f, 0.6f);
		protected override int Life => 180;
		protected override void Move() { if (Projectile.velocity.Length() < 16f) Projectile.velocity *= 1.025f; }
	}

	/// <summary>Gota pesada (chuva da fase 2): cai acelerando e estoura no chão.</summary>
	public class GotaPesada : DragaoTiro
	{
		protected override LichSheet Sheet => DragaoSheets.GotaPesada;
		protected override int Life => 200;
		protected override int Size => 14;

		public override void SetDefaults() { base.SetDefaults(); Projectile.tileCollide = true; }
		protected override void Move() { Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.35f, 15f); }
		public override void AI() { base.AI(); Projectile.rotation = 0f; }
		protected override void OnPop() => Spawn<Respingo>(Projectile.Center, 0);
	}

	/// <summary>
	/// Onda gigante: sobe do chão, rola na direção do jogador colada ao terreno e afunda no fim.
	/// ai[0] = direção (1 direita, -1 esquerda).
	/// </summary>
	public class OndaGigante : DragaoTiro
	{
		protected override LichSheet Sheet => DragaoSheets.OndaGigante;
		protected override int Life => 190;
		protected override int Size => 16;
		private const int Sobe = 24, Afunda = 24;
		private float Dir => Projectile.ai[0] == 0 ? 1 : Projectile.ai[0];

		/// <summary>Altura relativa: 0 no chão, 1 de pé.</summary>
		private float Rise => System.Math.Min(System.Math.Min(Age / Sobe, Projectile.timeLeft / (float)Afunda), 1f);

		protected override void Move() {
			float speed = Age < Sobe ? 2f : 10.5f;
			Projectile.velocity = new Vector2(Dir * speed, 0);
			Vector2 floor = DragaoDeJade.FindFloor(Projectile.Center.X, Projectile.Center.Y - 80);
			Projectile.Center = new Vector2(Projectile.Center.X, MathHelper.Lerp(Projectile.Center.Y, floor.Y, 0.35f));
			if (Main.dedServ) return;
			if (Age == 1) SoundEngine.PlaySound(SoundID.Splash with { Pitch = -0.8f, Volume = 1.4f }, Projectile.Center);
			if (Age % 3 == 0) {
				// espuma e respingos na frente e atrás
				Dust.NewDustPerfect(Projectile.Center + new Vector2(Dir * 60, -6), DustID.Water, new Vector2(Dir * Main.rand.NextFloat(2, 5), -Main.rand.NextFloat(2, 5)), 0, default, 1.6f);
				Dust.NewDustPerfect(Projectile.Center + new Vector2(-Dir * 150, -4), DustID.Water, new Vector2(-Dir, -2), 0, default, 1.2f);
			}
			if (Rise >= 1 && Age % 30 == 0) Fx.Shake(2f);
		}

		public override void AI() { base.AI(); Projectile.rotation = 0f; Projectile.Opacity = 1f; }

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Rise < 0.6f) return false;
			int h = (int)(140 * Rise);
			// a frente da onda (crista e tubo) e o começo da encosta de trás
			var box = new Rectangle((int)(Projectile.Center.X + (Dir > 0 ? -120 : -70)), (int)Projectile.Center.Y - h, 190, h);
			return box.Intersects(targetHitbox);
		}

		public override bool PreDraw(ref Color lightColor) {
			LichSheet s = Sheet;
			bool left = Dir < 0;
			Vector2 o = left ? new Vector2(s.FW - s.PivotX, s.PivotY) : s.Pivot;
			Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, s.Source(s.FrameAt(Age)),
				Color.White, 0f, o, new Vector2(1f, Rise), left ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
			return false;
		}
	}

	/// <summary>Explosão d'água: a troca de fase e a chegada do irmão. Empurra com força nos primeiros quadros.</summary>
	public class ExplosaoDagua : LichVfx
	{
		protected override LichSheet Sheet => DragaoSheets.ExplosaoDagua;
		protected override Vector3 LightColor => new Vector3(0.2f, 0.6f, 1.0f);
		public override void SetDefaults() { base.SetDefaults(); Projectile.hostile = true; Projectile.scale = 1.4f; }
		protected override bool Hurts => Projectile.damage > 0 && Age > 12 && Age < 26;
		protected override Rectangle HurtBox => Utils.CenteredRectangle(Projectile.Center, new Vector2(260));
		protected override void OnTick() {
			if (Main.dedServ) return;
			if ((int)Age == 12) { Fx.Shake(10f); SoundEngine.PlaySound(SoundID.Item96 with { Pitch = -0.5f, Volume = 1.2f }, Projectile.Center); }
		}
	}

	/// <summary>Morte do Dragão de Jade: um gêiser explode do chão embaixo dele. Só visual.</summary>
	public class GeiserDoDragao : LichVfx
	{
		protected override LichSheet Sheet => DragaoSheets.GeiserDoDragao;
		protected override Vector3 LightColor => new Vector3(0.3f, 0.8f, 1.2f);
		public override void SetDefaults() { base.SetDefaults(); Projectile.scale = 1.6f; }
		protected override void OnTick() {
			if (Main.dedServ) return;
			if ((int)Age == 1) { Fx.Shake(16f); SoundEngine.PlaySound(SoundID.Splash with { Pitch = -0.6f, Volume = 1.5f }, Projectile.Center); }
		}
	}

	// ================================================================== Rubro: fogo e brasa

	/// <summary>Bola de fogo: reta e rápida; explode ao sumir.</summary>
	public class BolaDeFogo : DragaoTiro
	{
		protected override LichSheet Sheet => DragaoSheets.BolaDeFogo;
		protected override Vector3 LightColor => new Vector3(0.9f, 0.4f, 0.1f);
		protected override int Life => 150;
		protected override int Size => 20;

		public override void SetDefaults() { base.SetDefaults(); Projectile.tileCollide = true; }

		/// <summary>ai[0] = 1: meteoro, cai com gravidade.</summary>
		protected override void Move() {
			if (Projectile.ai[0] == 1) Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.3f, 16f);
			if (!Main.dedServ && Main.rand.NextBool(3))
				Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.2f, 0, default, 1.5f).noGravity = true;
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) { target.AddBuff(BuffID.OnFire, 180); Projectile.Kill(); }
		protected override void OnPop() => Spawn<ExplosaoDeFogo>(Projectile.Center, Projectile.damage, 0.45f);
	}

	/// <summary>Explosão de fogo. ai[0] = escala (0 = grande, a chegada do irmão).</summary>
	public class ExplosaoDeFogo : LichVfx
	{
		protected override LichSheet Sheet => DragaoSheets.ExplosaoDeFogo;
		protected override Vector3 LightColor => new Vector3(1.2f, 0.5f, 0.15f);
		public override void SetDefaults() { base.SetDefaults(); Projectile.hostile = true; }
		private float Scale => Projectile.ai[0] == 0 ? 1.4f : Projectile.ai[0];
		protected override bool Hurts => Projectile.damage > 0 && Age < 14;
		protected override Rectangle HurtBox => Utils.CenteredRectangle(Projectile.Center, new Vector2(150 * Scale));
		protected override void OnTick() {
			Projectile.scale = Scale;
			if (Main.dedServ) return;
			if ((int)Age == 1) SoundEngine.PlaySound(SoundID.Item14 with { Pitch = Scale < 1 ? 0.2f : -0.4f, Volume = Scale < 1 ? 0.6f : 1.2f }, Projectile.Center);
			if ((int)Age == 1 && Scale >= 1) Fx.Shake(10f);
		}
		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 180);
	}

	/// <summary>Lâmina de brasa: o contrário da lâmina de vento; começa rápida e vai freando.</summary>
	public class LaminaDeBrasa : DragaoTiro
	{
		protected override LichSheet Sheet => DragaoSheets.LaminaDeBrasa;
		protected override Vector3 LightColor => new Vector3(0.9f, 0.45f, 0.15f);
		protected override int Life => 150;
		protected override void Move() { if (Projectile.velocity.Length() > 4f) Projectile.velocity *= 0.985f; }
		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 120);
	}

	/// <summary>Pilar de fogo: brilha no chão como aviso e depois sobe uma coluna de chamas.</summary>
	public class PilarDeFogo : LichVfx
	{
		protected override LichSheet Sheet => DragaoSheets.PilarDeFogo;
		protected override Vector3 LightColor => new Vector3(1.1f, 0.45f, 0.1f);
		public override void SetDefaults() { base.SetDefaults(); Projectile.hostile = true; Projectile.scale = 1.3f; }
		protected override bool Hurts => Age > 10 && Age < 40;
		protected override Rectangle HurtBox => new Rectangle((int)Projectile.Center.X - 26, (int)Projectile.Center.Y - 250, 52, 250);
		protected override void OnTick() {
			if (!Main.dedServ && (int)Age == 9) SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.2f, Volume = 0.8f }, Projectile.Center);
		}
		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 240);
	}

	// ================================================================== jatos (os dois irmãos)

	/// <summary>
	/// Jato que sai da pérola da cabeça e acompanha a cabeça enquanto ela vira. O feixe é feito de segmentos
	/// de 64 px que se repetem sem emenda, até bater em bloco (ou no alcance máximo). ai[0] = índice da cabeça.
	/// </summary>
	public abstract class JatoBase : ModProjectile
	{
		protected abstract LichSheet Sheet { get; }
		protected abstract Vector3 LightColor { get; }
		protected virtual void DrawEnd(Vector2 end, float rot, float age) { }
		public const int Duracao = 120;
		private const float Alcance = 1100f;

		protected float Age => Projectile.localAI[0];
		private float Length { get => Projectile.localAI[1]; set => Projectile.localAI[1] = value; }

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Duracao;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.localAI[0]++;
			NPC head = Main.npc[(int)Projectile.ai[0]];
			if (!head.active || head.ModNPC is not DragaoDeJade dragon) { Projectile.Kill(); return; }
			Projectile.rotation = head.rotation;
			Projectile.Center = dragon.PearlPosition;
			Vector2 dir = Projectile.rotation.ToRotationVector2();
			// cresce rápido, para no primeiro bloco
			float max = System.Math.Min(Alcance, Age * 70f);
			float len = 0f;
			while (len < max) {
				Vector2 p = Projectile.Center + dir * (len + 16f);
				Point t = p.ToTileCoordinates();
				if (WorldGen.InWorld(t.X, t.Y) && WorldGen.SolidTile(t.X, t.Y)) break;
				len += 16f;
			}
			Length = len;
			Projectile.Opacity = Projectile.timeLeft < 15 ? Projectile.timeLeft / 15f : 1f;
			if (!Main.dedServ)
				for (float d = 0; d < Length; d += 90f) Lighting.AddLight(Projectile.Center + dir * d, LightColor);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Age < 6) return false;
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
				Projectile.Center + Projectile.rotation.ToRotationVector2() * Length, 34f, ref _);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			LichSheet s = Sheet;
			Rectangle f = s.Source(s.FrameAt(Age));
			Vector2 dir = Projectile.rotation.ToRotationVector2();
			float thick = Projectile.Opacity * (Age < 8 ? Age / 8f : 1f);
			for (float d = 0; d < Length; d += s.FW) {
				int w = (int)System.Math.Min(s.FW, Length - d);
				var src = new Rectangle(f.X, f.Y, w, f.Height);
				Main.EntitySpriteDraw(tex, Projectile.Center + dir * d - Main.screenPosition, src, Color.White * Projectile.Opacity,
					Projectile.rotation, new Vector2(0, s.PivotY), new Vector2(1f, thick), SpriteEffects.None);
			}
			DrawEnd(Projectile.Center + dir * Length, Projectile.rotation, Age);
			return false;
		}
	}

	/// <summary>Jato d'água do Dragão de Jade.</summary>
	public class JatoDagua : JatoBase
	{
		protected override LichSheet Sheet => DragaoSheets.JatoDagua;
		protected override Vector3 LightColor => new Vector3(0.15f, 0.5f, 0.9f);
		private static Asset<Texture2D> ponta;
		public override void Load() { if (!Main.dedServ) ponta = ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/Dragao/JatoDaguaPonta"); }
		public override void Unload() => ponta = null;

		protected override void DrawEnd(Vector2 end, float rot, float age) {
			LichSheet s = DragaoSheets.JatoDaguaPonta;
			Main.EntitySpriteDraw(ponta.Value, end - Main.screenPosition, s.Source(s.FrameAt(age)), Color.White * Projectile.Opacity, rot, s.Pivot, 1f, SpriteEffects.None);
		}
	}

	/// <summary>Jato de fogo do Dragão Rubro. Na ponta, o fogo espirra em brasas.</summary>
	public class JatoDeFogo : JatoBase
	{
		protected override LichSheet Sheet => DragaoSheets.JatoDeFogo;
		protected override Vector3 LightColor => new Vector3(1.0f, 0.45f, 0.1f);

		public override void AI() {
			base.AI();
			if (Main.dedServ) return;
			Vector2 end = Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.localAI[1];
			for (int i = 0; i < 3; i++) {
				Dust d = Dust.NewDustPerfect(end, i == 0 ? DustID.SolarFlare : DustID.Torch, Main.rand.NextVector2Circular(6, 6), 0, default, 2f);
				d.noGravity = true;
			}
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 240);
	}
}
