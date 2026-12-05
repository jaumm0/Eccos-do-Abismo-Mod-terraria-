using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Feixe de Luz: coluna vertical de luz que desce do céu — a Chuva de Luz e
	/// o Círculo da Purificação usam este projétil. TELEGRAPH OBRIGATÓRIO
	/// (regra da spec): 1s de coluna fraca e sem dano (a fé avisa), então o
	/// feixe INTEIRO acende e fere quem ficou.
	/// ai[0] = 0 → aviso · 1 → ativo (dano).
	/// localAI[0] trava a troca aviso → ativo.
	/// </summary>
	public class FeixeDeLuz : ModProjectile
	{
		private const int WarnTime = 60;
		private const int ActiveTime = 26;

		private static Asset<Texture2D> _tex;

		/// <summary>Altura total da coluna (do céu até fora da tela).</summary>
		private const float ColumnHeight = 2600f;
		private const float ColumnWidth = 76f;

		public override void SetStaticDefaults() {
			_tex = ModContent.Request<Texture2D>(
				"EcosDoAbismo/Content/Projectiles/Hostile/FeixeDeLuz", AssetRequestMode.ImmediateLoad);
		}

		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 3000;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.alpha = 255;
			Projectile.timeLeft = WarnTime + ActiveTime;
			Projectile.penetrate = -1;
			Projectile.netImportant = true;
			Projectile.light = 0.5f;
		}

		private bool Active => Projectile.ai[0] == 1f;

		public override void AI() {
			if (!Active) {
				// Aviso: coluna fraca pulsando; sem dano.
				Projectile.damage = 0;
				Projectile.hostile = false;
				if (Projectile.timeLeft <= ActiveTime) {
					// Fim do aviso: o feixe ACENDE.
					Projectile.ai[0] = 1f;
					Projectile.hostile = true;
					Projectile.netUpdate = true;

					if (Main.netMode != NetmodeID.Server) {
						for (int i = 0; i < 14; i++) {
							Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(
								Main.rand.NextFloat(-40f, 40f), Main.rand.NextFloat(-600f, 300f)),
								DustID.GoldCoin, new Vector2(0f, Main.rand.NextFloat(-4f, 4f)), 120, default, 1.6f);
							d.noGravity = true;
						}
					}
				}
			}

			// Luz da coluna (visível de longe).
			if (Main.netMode != NetmodeID.Server)
				Lighting.AddLight(new Vector2(Projectile.Center.X, Projectile.Center.Y - 200f),
					Active ? 0.9f : 0.25f, Active ? 0.7f : 0.18f, Active ? 0.3f : 0.08f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = _tex.Value;
			float alpha = Active
				? System.Math.Min(Projectile.timeLeft / (float)ActiveTime, 1f)
				: 0.28f + 0.1f * (float)System.Math.Sin(Main.GameUpdateCount * 0.4f);

			Color tint = (Active ? new Color(255, 235, 170) : new Color(200, 170, 110)) * alpha;

			// A textura é um fragmento de coluna: esticamos de cima até baixo.
			Vector2 pos = new Vector2(Projectile.Center.X, Projectile.Center.Y - ColumnHeight * 0.4f) - Main.screenPosition;
			Vector2 scale = new Vector2(ColumnWidth / tex.Width, ColumnHeight / tex.Height);
			Main.spriteBatch.Draw(tex, pos, null, tint, 0f, tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);

			// Núcleo mais fino e brilhante por cima quando ativo.
			if (Active) {
				Vector2 coreScale = new Vector2(scale.X * 0.45f, scale.Y);
				Color core = new Color(255, 250, 220) * alpha * 0.9f;
				Main.spriteBatch.Draw(tex, pos, null, core, 0f, tex.Size() * 0.5f, coreScale, SpriteEffects.None, 0f);
			}
			return false;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			// Colisão só na coluna visual (largura do feixe), não na hitbox bruta.
			if (!Active)
				return false;
			float x = Projectile.Center.X;
			return targetHitbox.Left - ColumnWidth * 0.5f < x && targetHitbox.Right + ColumnWidth * 0.5f > x
				&& targetHitbox.Top < Projectile.Center.Y + 200f;
		}
	}
}