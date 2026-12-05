using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Portal de Niflvar fincado no chão, desenhado no pixelfx (src/fx/niflvar/portal.js, pixel 2x2).
	/// Abertura: uma rachadura acesa sobe do chão, dois menires rúnicos e as pedras flutuantes se levantam, a fenda
	/// se rasga com overshoot e um clarão, e as runas acendem uma a uma. Aberto: o aro carmesim corre, o vazio gira
	/// para dentro e puxa flocos de neve. Ao expirar, a abertura toca ao contrário e o portal se fecha.
	/// </summary>
	public class PortalDeNiflvarAtivo : ModProjectile
	{
		private const int Lifetime = 1200;
		private const int CloseTime = 34;
		// gerado por gig3/export_portal.mjs: as duas folhas têm o mesmo recorte; pivô = centro da fenda (chão 42 px abaixo)
		private static readonly LichSheet Abre = new(19, 19, 156, 144, 20, 78, 90, false);
		private static readonly LichSheet Aberto = new(24, 24, 156, 144, 20, 78, 90, true);
		// a fenda é o portal da galeria do pixelfx (arcane/portal), em pé no chão: pivô = ponto do chão
		private static readonly LichSheet Fenda = new(72, 14, 284, 222, 30, 142, 204, true);
		private const int Estalo = 37; // tick em que a fenda termina de rasgar (clarão)

		public override string Texture => "EcosDoAbismo/Content/Projectiles/PortalNiflvar";

		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 600;

		public override void SetDefaults() {
			Projectile.width = 4;
			Projectile.height = 4;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.penetrate = -1;
		}

		private float Age => Lifetime - Projectile.timeLeft;
		private float Abertura => MathHelper.Clamp(Age / Abre.LengthTicks, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / (float)CloseTime, 0f, 1f);

		public override void AI() {
			if (Main.netMode == NetmodeID.Server)
				return;
			float age = Age;
			Vector2 chao = Projectile.Center + new Vector2(0, 42);

			if (age == 1) SoundEngine.PlaySound(SoundID.Item69 with { Pitch = -0.4f, Volume = 0.6f }, chao);
			// lascas de pedra saltando enquanto a rachadura sobe
			if (age < 14 && age % 2 == 0)
				Dust.NewDust(chao + new Vector2(-16, -6), 32, 6, DustID.Stone, Main.rand.NextFloat(-1.2f, 1.2f), Main.rand.NextFloat(-2.6f, -1f));
			if (age == Estalo) {
				Fx.Shake(2.5f);
				SoundEngine.PlaySound(SoundID.Item103 with { Pitch = -0.35f, Volume = 0.6f }, Projectile.Center);
				for (int i = 0; i < 10; i++) {
					Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(44, 60), DustID.PurpleTorch, Main.rand.NextVector2Circular(2.5f, 2.5f), 120, default, 1f);
					d.noGravity = true;
				}
			}
			if (Projectile.timeLeft == CloseTime) SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.6f, Volume = 0.6f }, Projectile.Center);
			// uma brasa de vez em quando sendo puxada para dentro
			if (age > Abre.LengthTicks && Main.rand.NextBool(10)) {
				Vector2 fora = Projectile.Center + Main.rand.NextVector2CircularEdge(70, 86);
				Dust d = Dust.NewDustPerfect(fora, DustID.PurpleTorch, (Projectile.Center - fora) * 0.03f, 140, default, 0.8f);
				d.noGravity = true;
			}
			float flash = MathHelper.Clamp(1f - Math.Abs(age - Estalo) / 6f, 0f, 1f);
			float k = Abertura;
			Lighting.AddLight(Projectile.Center, (0.45f + flash * 0.4f) * k, 0.15f * k, (0.6f + flash * 0.3f) * k);
		}

		public override bool PreDraw(ref Color lightColor) {
			float age = Age;
			LichSheet s; string nome; int quadro;
			if (Projectile.timeLeft < CloseTime) { s = Abre; nome = "PortalNiflvarAbre"; quadro = (int)((Abre.Frames - 1) * Projectile.timeLeft / (float)CloseTime); }
			else if (age < Abre.LengthTicks) { s = Abre; nome = "PortalNiflvarAbre"; quadro = s.FrameAt(age); }
			else { s = Aberto; nome = "PortalNiflvar"; quadro = s.FrameAt(age); }
			Texture2D tex = ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/" + nome).Value;
			Texture2D luz = ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/" + nome + "_Luz").Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			pos = new Vector2((float)Math.Round(pos.X), (float)Math.Round(pos.Y));
			Rectangle src = s.Source(quadro);
			// a fenda (atrás das pedras): cresce do chão com overshoot quando o rasgo abre e encolhe ao fechar
			float rasgo = MathHelper.Clamp((age - 14f) / 24f, 0f, 1f);
			float u = rasgo - 1f, k = rasgo <= 0 ? 0f : 1f + 2.7f * u * u * u + 1.7f * u * u;
			if (Projectile.timeLeft < CloseTime) k = Projectile.timeLeft / (float)CloseTime;
			if (k > 0.02f) {
				Texture2D ft = ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/PortalNiflvarFenda").Value;
				Texture2D fl = ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/PortalNiflvarFenda_Luz").Value;
				Vector2 chao = pos + new Vector2(0, 42);
				Rectangle fs = Fenda.Source(Fenda.FrameAt(age));
				Vector2 esc = new Vector2(MathHelper.Clamp(k, 0f, 1.2f), k);
				Main.EntitySpriteDraw(ft, chao, fs, Color.White, 0f, Fenda.Pivot, esc, SpriteEffects.None);
				Main.EntitySpriteDraw(fl, chao, fs, new Color(1f, 1f, 1f, 0f), 0f, Fenda.Pivot, esc, SpriteEffects.None);
			}
			// as pedras recebem a luz do mundo (um pouco clareadas pelo próprio portal); a fenda e as runas brilham por conta própria
			Color cor = Color.Lerp(lightColor, Color.White, 0.55f);
			Main.EntitySpriteDraw(tex, pos, src, cor, 0f, s.Pivot, 1f, SpriteEffects.None);
			Main.EntitySpriteDraw(luz, pos, src, new Color(1f, 1f, 1f, 0f), 0f, s.Pivot, 1f, SpriteEffects.None);
			return false;
		}
	}
}
