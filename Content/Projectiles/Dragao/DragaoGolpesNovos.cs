using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Dragao
{
	// Golpes novos dos Dragões Gêmeos, no espírito da Imperatriz da Luz (lanças com trilho de aviso, espiral de
	// orbes) e do Duque Peixe-Dragão (investidas com pausa e tufões). Arte no pixelfx (src/fx/dragao: lanca,
	// aviso-linha, orbe, tufao), em versão de jade (água) e de brasa (fogo, para o Dragão Rubro).
	// ai[2] = 1 escolhe a versão de brasa.

	public static class DragaoNovasFolhas
	{
		public static readonly LichSheet Lanca = new(4, 4, 100, 16, 20, 64, 8, true);
		public static readonly LichSheet Aviso = new(8, 8, 48, 6, 20, 0, 2, true);
		public static readonly LichSheet Orbe = new(8, 8, 28, 20, 20, 14, 10, true);
		// tornados da galeria do pixelfx (nature/tornado, ice/blizzard-vortex, fire/fire-tornado); pivô = chão
		public static readonly LichSheet TornadoVento = new(60, 13, 298, 318, 30, 152, 298, true);
		public static readonly LichSheet TornadoAgua = new(60, 21, 188, 222, 30, 100, 200, true);
		public static readonly LichSheet TornadoFogo = new(60, 19, 212, 286, 30, 106, 262, true);

		public static void Desenhar(string arte, LichSheet s, float age, Vector2 mundo, float rot, Vector2 escala, float op) {
			Texture2D cor = ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/Dragao/" + arte).Value;
			Texture2D luz = ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/Dragao/" + arte + "_Luz").Value;
			Rectangle src = s.Source(s.FrameAt(age));
			Main.EntitySpriteDraw(cor, mundo - Main.screenPosition, src, Color.White * op, rot, s.Pivot, escala, SpriteEffects.None);
			Main.EntitySpriteDraw(luz, mundo - Main.screenPosition, src, new Color(op, op, op, 0f), rot, s.Pivot, escala, SpriteEffects.None);
		}
	}

	/// <summary>
	/// Lança: aparece parada com um trilho tracejado mostrando o caminho (o aviso), depois dispara reto e rápido.
	/// velocity = direção (unitária) no nascimento; ai[0] = espera em ticks; ai[1] = velocidade; ai[2] = brasa.
	/// </summary>
	public class LancaDoDragao : ModProjectile
	{
		private bool Brasa => Projectile.ai[2] == 1;
		private float Age => Projectile.localAI[0];
		private int Espera => (int)Projectile.ai[0];
		private bool Solta => Age >= Espera;
		private Vector2 Dir => Projectile.velocity.SafeNormalize(Vector2.UnitX);

		public override string Texture => "EcosDoAbismo/Content/Projectiles/Dragao/LancaDeJade";
		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2400;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 320;
		}

		public override bool ShouldUpdatePosition() => Solta;

		public override void AI() {
			Projectile.localAI[0]++;
			Projectile.rotation = Dir.ToRotation();
			if ((int)Age == Espera) {
				Projectile.velocity = Dir * Projectile.ai[1];
				if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item72 with { Pitch = Brasa ? -0.3f : 0.2f, Volume = 0.5f }, Projectile.Center);
			}
			if (Projectile.timeLeft < 12) Projectile.Opacity = Projectile.timeLeft / 12f;
			if (!Main.dedServ) Lighting.AddLight(Projectile.Center, Brasa ? new Vector3(0.6f, 0.25f, 0.08f) : new Vector3(0.1f, 0.4f, 0.7f));
		}

		public override bool CanHitPlayer(Player target) => Solta;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float ponto = 0f;
			return Solta && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - Dir * 44f, Projectile.Center + Dir * 34f, 10f, ref ponto);
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(Brasa ? BuffID.OnFire : BuffID.Wet, 180);

		public override bool PreDraw(ref Color lightColor) {
			if (!Solta) {
				// trilho de aviso: acende aos poucos e pisca no fim, mostrando todo o caminho
				float k = MathHelper.Clamp(Age / 10f, 0f, 1f) * (Espera - Age < 10 && (int)Age % 4 < 2 ? 1.3f : 0.85f);
				string av = Brasa ? "AvisoDeBrasa" : "AvisoDeJade";
				for (float d = 0; d < 2200f; d += 48f)
					DragaoNovasFolhas.Desenhar(av, DragaoNovasFolhas.Aviso, Age + d * 0.05f, Projectile.Center + Dir * d, Projectile.rotation, Vector2.One, k * (1f - d / 2600f));
				DragaoNovasFolhas.Desenhar(Brasa ? "LancaDeBrasa" : "LancaDeJade", DragaoNovasFolhas.Lanca, Age, Projectile.Center, Projectile.rotation, Vector2.One, MathHelper.Clamp(Age / 12f, 0f, 1f) * 0.8f);
				return false;
			}
			DragaoNovasFolhas.Desenhar(Brasa ? "LancaDeBrasa" : "LancaDeJade", DragaoNovasFolhas.Lanca, Age, Projectile.Center, Projectile.rotation, Vector2.One, Projectile.Opacity);
			return false;
		}
	}

	/// <summary>Orbe da Espiral das Marés: sai da pérola, gira (a velocidade vai virando) e acelera de leve.
	/// ai[0] = giro por tick (rad), ai[1] = aceleração por tick, ai[2] = brasa.</summary>
	public class OrbeDoDragao : ModProjectile
	{
		private bool Brasa => Projectile.ai[2] == 1;
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Dragao/OrbeDeJade";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 260;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0]) * (1f + Projectile.ai[1]);
			if (Projectile.velocity.Length() > 11f) Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 11f;
			if (Projectile.timeLeft < 15) Projectile.Opacity = Projectile.timeLeft / 15f;
			if (!Main.dedServ) Lighting.AddLight(Projectile.Center, Brasa ? new Vector3(0.5f, 0.2f, 0.05f) : new Vector3(0.08f, 0.35f, 0.6f));
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(Brasa ? BuffID.OnFire : BuffID.Wet, 120);

		public override bool PreDraw(ref Color lightColor) {
			DragaoNovasFolhas.Desenhar(Brasa ? "OrbeDeBrasa" : "OrbeDeJade", DragaoNovasFolhas.Orbe, Projectile.localAI[0], Projectile.Center, 0f, Vector2.One, Projectile.Opacity);
			return false;
		}
	}

	/// <summary>Tornado: nasce no chão, cresce, anda devagar atrás do jogador puxando-o de leve e se desfaz.
	/// Center = ponto do chão; ai[1] = 0 vento (cinza) / 1 água (ciano), só no Dragão de Jade; ai[2] = 1 fogo (Dragão Rubro).</summary>
	public class TufaoDoDragao : ModProjectile
	{
		private bool Fogo => Projectile.ai[2] == 1;
		private bool Agua => !Fogo && Projectile.ai[1] == 1;
		private float Age => Projectile.localAI[0];
		private const int Vida = 300;
		private LichSheet Folha => Fogo ? DragaoNovasFolhas.TornadoFogo : Agua ? DragaoNovasFolhas.TornadoAgua : DragaoNovasFolhas.TornadoVento;
		private string Arte => Fogo ? "TornadoDeFogo" : Agua ? "TornadoDeAgua" : "TornadoDeVento";
		private int AlturaMax => Fogo ? 250 : Agua ? 190 : 280;
		private int LarguraHit => Fogo ? 80 : Agua ? 80 : 100;
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Dragao/TornadoDeVento";
		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 700;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Vida;
		}

		private float Altura => MathHelper.Clamp(Age / 24f, 0.05f, 1f) * MathHelper.Clamp(Projectile.timeLeft / 24f, 0f, 1f);

		public override void AI() {
			Projectile.localAI[0]++;
			if (Age == 1 && !Main.dedServ) { SoundEngine.PlaySound((Fogo ? SoundID.Item34 : SoundID.Item66) with { Pitch = -0.4f, Volume = 1f }, Projectile.Center); Fx.Shake(3f); }
			Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
			float dx = p.Center.X - Projectile.Center.X;
			Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, Math.Sign(dx) * 1.4f, 0.03f);
			if ((int)Age % 4 == 0) {
				Vector2 chao = DragaoDeJade.FindFloor(Projectile.Center.X + Projectile.velocity.X * 4, Projectile.Center.Y - 60);
				if (Math.Abs(chao.Y - Projectile.Center.Y) < 140) Projectile.Center = new Vector2(Projectile.Center.X, MathHelper.Lerp(Projectile.Center.Y, chao.Y, 0.5f));
			}
			// puxa de leve quem está perto (só o jogador deste computador)
			Player eu = Main.LocalPlayer;
			if (!Main.dedServ && eu.active && !eu.dead && Altura > 0.6f) {
				float ddx = Projectile.Center.X - eu.Center.X;
				if (Math.Abs(ddx) < 340 && eu.Center.Y > Projectile.Center.Y - AlturaMax - 40 && eu.Center.Y < Projectile.Center.Y + 20) eu.velocity.X += Math.Sign(ddx) * 0.12f;
			}
			if (!Main.dedServ) Lighting.AddLight(Projectile.Center - new Vector2(0, AlturaMax / 2), Fogo ? new Vector3(0.9f, 0.45f, 0.1f) : Agua ? new Vector3(0.2f, 0.55f, 0.85f) : new Vector3(0.3f, 0.3f, 0.35f));
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			int h = (int)(AlturaMax * Altura);
			return Altura > 0.4f && new Rectangle((int)Projectile.Center.X - LarguraHit / 2, (int)Projectile.Center.Y - h, LarguraHit, h).Intersects(targetHitbox);
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(Fogo ? BuffID.OnFire : BuffID.Wet, 180);

		public override bool PreDraw(ref Color lightColor) {
			DragaoNovasFolhas.Desenhar(Arte, Folha, Age, Projectile.Center, 0f, new Vector2(1f, Altura), MathHelper.Clamp(Projectile.timeLeft / 20f, 0f, 1f));
			return false;
		}
	}
}
