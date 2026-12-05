using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Raio Psiônico: lanceta de psi puro disparada pelo Zhyros (e pelos Olhos do
	/// Abismo). MUITO rápida, em linha reta — a defesa é o telegraph do eixo de
	/// mira, não reflexo depois do tiro.
	/// </summary>
	public class RaioPsionico : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false; // o psi atravessa pedra (o perigo é ver)
			Projectile.timeLeft = 80;
			Projectile.penetrate = 1;
			Projectile.light = 0.7f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// Rastro denso: o raio deixa uma ferida de psi no ar.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
					-Projectile.velocity * 0.08f, 80, default, 1.2f);
				d.noGravity = true;
			}

			// O nariz aponta para a direção do tiro (sprite radial, rotação livre).
			Projectile.rotation = Projectile.velocity.ToRotation();

			// Estabiliza: o psi "gruda" na trajetória (sem queda, sem curva).
			Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 22f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame,
					Main.rand.NextVector2Circular(2.5f, 2.5f), 90, default, 1.1f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// Estela: glow esticado na direção do movimento (o "feixe" por trás).
			Color glow = new Color(200, 100, 255) * 0.5f;
			Main.spriteBatch.Draw(tex, pos, null, glow, Projectile.rotation,
				tex.Size() * 0.5f, new Vector2(2.6f, 1.1f), SpriteEffects.None, 0f);

			// Núcleo: a lanceta em si, girando sobre o próprio eixo.
			float spin = Main.GameUpdateCount * 0.3f;
			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation + spin,
				tex.Size() * 0.5f, 1.1f, SpriteEffects.None, 0f);
			return false;
		}
	}
}