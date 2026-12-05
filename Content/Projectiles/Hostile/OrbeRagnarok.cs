using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Orbe do Ragnarok: orbe de gelem giratório cuspido pelo Fenrir na
	/// Fase 2. Primeiro voa reto; depois SENTE o calor do jogador e passa a
	/// perseguir o pensamento (leitura: "fuja do orbe, não desvie dele").
	/// </summary>
	public class OrbeRagnarok : ModProjectile
	{
		// Depois de ~0,6s o orbe sente o alvo e passa a homing.
		private const float HomingAfter = 40f;

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.penetrate = 1;
			Projectile.light = 0.6f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Projectile.rotation += 0.15f * (Projectile.velocity.X >= 0f ? 1f : -1f);

			if (Projectile.ai[0] < HomingAfter) {
				// Voo reto com leve espiral lateral.
				Projectile.ai[0]++;
			}
			else {
				// Homing suave: curva em direção ao jogador, velocidade fixa.
				Player player = Main.player[Main.myPlayer];
				Vector2 toTarget = player.Center - Projectile.Center;
				float targetSpeed = 7.5f;
				if (toTarget.LengthSquared() > 64f) {
					Vector2 desired = Vector2.Normalize(toTarget) * targetSpeed;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.045f);
				}
			}

			if (Main.netMode != NetmodeID.Server) {
				if (Main.rand.NextBool(2)) {
					Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
						Main.rand.NextVector2Circular(0.8f, 0.8f), 90, default, 1.2f);
					d.noGravity = true;
				}
				if (Main.rand.NextBool(8)) {
					Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame,
						Vector2.Zero, 120, default, 0.9f);
					d.noGravity = true;
				}
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
					Main.rand.NextVector2Circular(3f, 3f), 90, default, 1.2f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			Color glow = new Color(120, 200, 255) * 0.5f;
			Main.spriteBatch.Draw(tex, pos, null, glow, Projectile.rotation,
				tex.Size() * 0.5f, 0.65f, SpriteEffects.None, 0f);

			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation,
				tex.Size() * 0.5f, 0.5f, SpriteEffects.None, 0f);
			return false;
		}
	}
}