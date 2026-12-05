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
	/// Cópia Espiritual: eco de luz do Buda Celestial (MULTIPLICAÇÃO). Flutua ao
	/// lado do dono espelhando a pose, cospe Esferas da Iluminação e se desfaz
	/// em pó de luz. Sem contato direto — o perigo são as esferas.
	/// ai[0] = lado (-1 esquerda, 1 direita) · ai[1] = whoAmI do dono.
	/// </summary>
	public class CopiaEspiritual : ModProjectile
	{
		private const int LifeTime = 480;

		private ref float Side => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 100;
			Projectile.height = 130;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.alpha = 120;
			Projectile.timeLeft = LifeTime;
			Projectile.penetrate = -1;
			Projectile.netImportant = true;
			Projectile.light = 0.6f;
		}

		private ref float FireTimer => ref Projectile.localAI[0];

		public override void AI() {
			NPC owner = Main.npc[(int)Projectile.ai[1]];
			bool ownerAlive = owner.active;

			// Flutua ao lado do dono (ou parado, se ele morreu).
			Vector2 anchor = ownerAlive
				? owner.Center + new Vector2(Side * 190f, -60f + (float)System.Math.Sin(Main.GameUpdateCount * 0.03f) * 22f)
				: Projectile.Center;
			Projectile.velocity = (anchor - Projectile.Center) * 0.06f;

			// Cospe esferas em intervalos (só enquanto o dono vive).
			if (ownerAlive) {
				FireTimer++;
				if (FireTimer % 75f == 0f && Projectile.timeLeft < LifeTime - 40f) {
					Vector2 muzzle = Projectile.Center;
					Fx.Ring(muzzle, 40f, 10, DustID.GoldCoin, 1.4f);

					if (Main.netMode != NetmodeID.MultiplayerClient) {
						Player target = Main.player[owner.target];
						Vector2 aim = Vector2.Normalize(target.Center - muzzle);
						for (int i = 0; i < 2; i++) {
							float spread = (i - 0.5f) * 0.3f;
							Projectile.NewProjectile(Projectile.GetSource_FromAI(), muzzle,
								aim.RotatedBy(spread) * 6f,
								ModContent.ProjectileType<EsferaDaIluminacao>(), 70, 1f, Main.myPlayer);
						}
					}
					SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.5f, Pitch = 0.2f }, muzzle);
				}
			}

			// Desmanche: nos últimos segundos vira transparência e pó.
			if (Projectile.timeLeft < 90 && Projectile.alpha < 220)
				Projectile.alpha += 2;

			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(10)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(45f, 70f),
					DustID.GoldCoin, new Vector2(0f, Main.rand.NextFloat(-1f, -0.3f)), 120, default, 1.1f);
				d.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.35f, 0.28f, 0.1f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			Color tint = lightColor * ((255 - Projectile.alpha) / 255f);
			// Halo fantasma por baixo.
			Color glow = new Color(255, 220, 130) * 0.35f * (tint.A / 255f);
			Main.spriteBatch.Draw(tex, pos, null, glow, 0f, tex.Size() * 0.5f, 1.1f, SpriteEffects.None, 0f);
			Main.spriteBatch.Draw(tex, pos, null, tint * 0.85f, 0f, tex.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
			return false;
		}
	}
}