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
	/// EspinhoDoVazio: estaca de cristal do Vazio que ERUPCIONA do chão no
	/// impacto do esmagamento do Guardião (referência: Slam do Golem no
	/// Infernum — o chão que vai rasgar acende antes, depois a estaca sobe).
	/// ~0,6s de aviso (poeira + luz no ponto, inofensivo), então erupciona
	/// pra cima com dano. O perigo é legível: veio a coluna, saiu o espinho.
	/// </summary>
	public class EspinhoDoVazio : ModProjectile
	{
		private const int TelegraphTicks = 36;
		private const int LifeTicks = 46; // duração da erupção (depois do aviso)

		// ai[0] = clock local (telegraph → erupção → dissipação).
		private ref float Clock => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 32;
			Projectile.height = 48;
			Projectile.hostile = false; // o aviso NÃO machuca — só a erupção
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = TelegraphTicks + LifeTicks;
			Projectile.penetrate = -1;
			Projectile.netImportant = true;
			Clock = 0f;
		}

		public override void AI() {
			Clock++;

			// ---- AVISO: coluna de energia pulsando no ponto de erupção ----
			if (Clock < TelegraphTicks) {
				Projectile.velocity = Vector2.Zero;
				if (Main.netMode != NetmodeID.Server) {
					float carga = Clock / TelegraphTicks;
					float pulso = 0.6f + 0.4f * carga + 0.15f * (float)System.Math.Sin(Clock * 0.5f);
					Lighting.AddLight(Projectile.Center, 0.45f * pulso, 0.15f * pulso, 1.0f * pulso);

					// Poeira converge para a base — "algo está brotando aqui".
					if (Main.rand.NextBool(2)) {
						Vector2 rim = Projectile.Bottom + Main.rand.NextVector2Circular(26f, 6f);
						Dust d = Dust.NewDustPerfect(rim, DustID.PurpleCrystalShard,
							(Projectile.Bottom - rim) * 0.08f, 100, default, 1.0f + carga * 0.5f);
						d.noGravity = true;
					}
				}
				return;
			}

			// ---- ERUPÇÃO: a estaca dispara pra cima e o contato fere ----
			Projectile.hostile = true;
			if (Clock == TelegraphTicks) {
				Projectile.velocity = new Vector2(0f, -13f);
				Fx.Burst(Projectile.Bottom, 26f, 8, DustID.PurpleCrystalShard, 3.5f);
				SoundEngine.PlaySound(SoundID.Item70 with { Pitch = 0.25f, Volume = 0.7f }, Projectile.Center);
			}

			// Sobe rápido e freia — a ameaça é rápida, não persistente.
			Projectile.velocity.Y *= 0.955f;
			if (Projectile.velocity.Y > -0.5f)
				Projectile.velocity.Y = -0.5f;

			// Rastro de cristais enquanto rasga o ar.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 16f),
					DustID.PurpleCrystalShard, new Vector2(0f, 1f), 90, default, 1.1f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			bool avisando = Clock < TelegraphTicks;
			float vidaRestante = Projectile.timeLeft / (float)LifeTicks;

			// Aviso: só o "fantasma" do espinho (transparente, tremendo) — o
			// jogador vê ONDE vai brotar, sem ver a estaca ainda.
			float alpha;
			float scale;
			float tremor = 0f;
			if (avisando) {
				float carga = Clock / TelegraphTicks;
				alpha = 0.25f + 0.3f * carga;
				scale = 0.7f + 0.1f * carga;
				tremor = (1f - carga) * 1.5f;
			}
			else {
				// Erupção: sólido, escala 1, dissolve no fim da vida.
				alpha = System.Math.Min(1f, vidaRestante * 3f);
				scale = 1f;
			}

			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Bottom - Main.screenPosition
				+ new Vector2(avisando ? Main.rand.NextFloat(-tremor, tremor) : 0f, 0f);
			Color cor = new Color(200, 140, 255) * alpha;

			Main.spriteBatch.Draw(tex, pos, null, cor, 0f,
				new Vector2(tex.Width * 0.5f, tex.Height), scale, SpriteEffects.None, 0f);
			return false; // desenho próprio
		}
	}
}