using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Explosão Telepática: o estouro do ataque de mesmo nome do Zhyros. O sprite
	/// 96x96 EXPANDE do núcleo (dano só enquanto cresce — quem saiu do raio
	/// durante a carga escapou), depois dissolve em anéis de psi.
	/// </summary>
	public class ExplosaoTelepatica : ModProjectile
	{
		private const int DamageTicks = 22; // janela letal (a expansão)
		private const int LifeTicks = 46;

		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 60;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = LifeTicks;
			Projectile.penetrate = -1;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// A letalidade acompanha a EXPANSÃO: depois que estabiliza, é só ecos.
			Projectile.hostile = Projectile.timeLeft > LifeTicks - DamageTicks;

			if (Main.netMode != NetmodeID.Server) {
				// Onda de anéis soltos enquanto dissolve.
				if (Projectile.timeLeft % 6f == 0f) {
					Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
						Main.rand.NextVector2Circular(5f, 5f), 100, default, 1.6f);
					d.noGravity = true;
				}
				Lighting.AddLight(Projectile.Center, 0.7f, 0.35f, 0.9f);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			float t = 1f - Projectile.timeLeft / (float)LifeTicks;

			// Expansão rápida (0→0.5) e depois só brilho caindo.
			float scale = t < 0.5f
				? 0.3f + t * 3.4f
				: 2.0f + (t - 0.5f) * 0.4f;
			float alpha = t < 0.5f ? 1f : 1f - (t - 0.5f) / 0.5f;

			// Rotaciona devagar: a explosão "gira" ao crescer.
			float rot = Main.GameUpdateCount * 0.02f;
			Color cor = Color.Lerp(new Color(230, 160, 255), new Color(90, 40, 160), t) * alpha;

			Main.spriteBatch.Draw(tex, pos, null, cor, rot, tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
			return false;
		}
	}
}