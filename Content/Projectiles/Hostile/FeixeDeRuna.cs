using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Feixe de Runa: lanceta de gelem dourado-runico disparada pelo Fenrir no
	/// Ragnarok. Muito rápida, em linha reta — a defesa é o eixo de mira
	/// telegrafado pela carga da runa, nunca reflexo depois do tiro.
	/// </summary>
	public class FeixeDeRuna : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false; // gelem runico atravessa pedra
			Projectile.timeLeft = 90;
			Projectile.penetrate = 1;
			Projectile.light = 0.8f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();

			// Rastro: faíscas ciano + poeira dourada da runa.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
					-Projectile.velocity * 0.08f, 80, default, 1.2f);
				d.noGravity = true;
			}
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(6)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame,
					Vector2.Zero, 120, default, 1.0f);
				d.noGravity = true;
			}

			Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 24f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 7; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
					Main.rand.NextVector2Circular(2.8f, 2.8f), 90, default, 1.2f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// Estela dourada-runica + núcleo de gelem.
			Color glow = new Color(255, 200, 120) * 0.45f;
			Main.spriteBatch.Draw(tex, pos, null, glow, Projectile.rotation,
				tex.Size() * 0.5f, new Vector2(2.2f, 1.1f) * 0.55f, SpriteEffects.None, 0f);

			Color core = new Color(170, 230, 255) * 0.9f;
			Main.spriteBatch.Draw(tex, pos, null, core, Projectile.rotation,
				tex.Size() * 0.5f, 0.55f, SpriteEffects.None, 0f);
			return false;
		}
	}
}