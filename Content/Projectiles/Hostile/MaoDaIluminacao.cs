using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Mão da Iluminação: energia que se adensa em PALMA de luz (telegraph de
	/// carga: a imagem cresce girando) e então CAÇA o jogador lentamente. Ao
	/// terminar, explode em um anel de Esferas da Iluminação.
	/// </summary>
	public class MaoDaIluminacao : ModProjectile
	{
		private const int ChargeTime = 50;
		private const float MaxSpeed = 5.5f;
		private const int LifeTime = 420;

		public override void SetDefaults() {
			Projectile.width = 90;
			Projectile.height = 100;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = LifeTime;
			Projectile.penetrate = 1;
			Projectile.netImportant = true;
			Projectile.light = 0.7f;
		}

		private ref float ChargeTimer => ref Projectile.localAI[0];

		public override void AI() {
			// Carga: fica no lugar, cresce e pulsa — DEPOIS caça.
			if (ChargeTimer < ChargeTime) {
				ChargeTimer++;
				Projectile.velocity *= 0.9f;
				if (Main.netMode != NetmodeID.Server && ChargeTimer % 6f == 0f) {
					Vector2 rim = Projectile.Center + Main.rand.NextVector2Circular(70f, 70f);
					Dust d = Dust.NewDustPerfect(rim, DustID.GoldCoin,
						(Projectile.Center - rim) * 0.05f, 100, default, 1.3f);
					d.noGravity = true;
				}
				return;
			}

			// Caça lenta: pressão constante, dá para manter distância.
			Vector2 aim = Main.player[Main.myPlayer].Center - Projectile.Center;
			aim.Normalize();
			Projectile.velocity = (Projectile.velocity * 24f + aim * 0.9f) / 25f;
			if (Projectile.velocity.Length() > MaxSpeed)
				Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MaxSpeed;

			Projectile.rotation += 0.015f; // giro sutil de meditação

			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(6)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(40f, 50f),
					DustID.AmberBolt, new Vector2(0f, -0.6f), 110, default, 1.2f);
				d.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.45f, 0.35f, 0.12f);
		}

		public override void OnKill(int timeLeft) {
			// Estouro: anel de esferas + brilho.
			Fx.Ring(Projectile.Center, 60f, 14, DustID.GoldCoin, 2f);
			Fx.Burst(Projectile.Center, 80f, 18, DustID.AmberBolt, 4f);
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = 0.3f }, Projectile.Center);

			if (Main.netMode != NetmodeID.MultiplayerClient) {
				int count = 8;
				for (int i = 0; i < count; i++) {
					Vector2 vel = (i / (float)count * MathHelper.TwoPi).ToRotationVector2() * 5.5f;
					Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel,
						ModContent.ProjectileType<EsferaDaIluminacao>(), 65, 1f, Main.myPlayer);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			float charging = ChargeTimer < ChargeTime ? ChargeTimer / ChargeTime : 1f;
			float pulse = 1f + 0.08f * (float)System.Math.Sin(Main.GameUpdateCount * 0.2f);

			Color glow = new Color(255, 220, 130) * (0.35f + 0.35f * charging);
			Main.spriteBatch.Draw(tex, pos, null, glow, Projectile.rotation,
				tex.Size() * 0.5f, pulse * 1.25f, SpriteEffects.None, 0f);
			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation,
				tex.Size() * 0.5f, pulse, SpriteEffects.None, 0f);
			return false;
		}
	}
}