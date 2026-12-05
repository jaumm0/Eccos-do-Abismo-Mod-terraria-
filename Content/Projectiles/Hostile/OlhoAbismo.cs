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
	/// Olho do Abismo: olho espectral que se desprende da sombra do Zhyros para
	/// o OLHAR DO ABISMO. Inofensivo por contato — a AMEAÇA é a mira: ele flutua,
	/// trava no jogador com uma linha pulsante e cospe rajadas de Raios
	/// Psiônicos. Dois olhos trabalham defasados (ai[0] = índice do lado).
	/// Ciclo: caçar (50t) → mirar (40t, linha) → 3 tiros (10t entre cada) x2.
	/// ai[0] = lado · ai[1] = whoAmI do boss-pai (segue a sombra dele).
	/// </summary>
	public class OlhoAbismo : ModProjectile
	{
		private const int HuntTicks = 50;
		private const int AimTicks = 40;
		private const int ShotInterval = 10;
		private const int Volleys = 2;

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.hostile = false; // o olho NÃO fere por contato — só os tiros
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 260;
			Projectile.penetrate = -1;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// clock local: SubTimer-esque — localAI[0] = timer do ciclo.
			Projectile.localAI[0]++;
			float t = Projectile.localAI[0];

			if (t < HuntTicks) {
				// CAÇAR: flutua em direção a um ponto acima do jogador.
				Vector2 hunt = Main.player[Main.myPlayer].Center + new Vector2(0f, -110f)
					+ new Vector2(Projectile.ai[0] == 0f ? -90f : 90f, 0f);
				Projectile.Center += (hunt - Projectile.Center) * 0.06f;
			}
			else if (t < HuntTicks + AimTicks) {
				// MIRAR: trava e treme — a linha de mira pulsa até o jogador.
				if (Main.netMode != NetmodeID.Server && t % 4f < 1f) {
					Vector2 aim = Vector2.Normalize(Main.player[Main.myPlayer].Center - Projectile.Center);
					for (int i = 1; i <= 9; i++) {
						float wave = 1f + 0.3f * (float)System.Math.Sin(t * 0.5f + i * 0.7f);
						var d = Dust.NewDustPerfect(Projectile.Center + aim * i * 26f,
							DustID.PurpleCrystalShard, Vector2.Zero, 140, default, wave);
						d.noGravity = true;
					}
				}
				// Carga audível: o olho "abre" antes do tiro.
				if (t == HuntTicks + 1f)
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.4f, Pitch = -0.4f }, Projectile.Center);
			}
			else {
				// TIRO: rajada de 3 raios psi pelo eixo capturado, 2 voltas.
				float shotPhase = t - (HuntTicks + AimTicks);
				if (shotPhase % ShotInterval < 1f && shotPhase < ShotInterval * 3f * Volleys) {
					Vector2 aim = Vector2.Normalize(Main.player[Main.myPlayer].Center - Projectile.Center);
					if (Main.netMode != NetmodeID.MultiplayerClient) {
						Projectile.NewProjectile(Projectile.GetSource_FromAI(),
							Projectile.Center, aim * 20f,
							ModContent.ProjectileType<RaioPsionico>(), 90, 1f, Main.myPlayer);
					}
					SoundEngine.PlaySound(SoundID.Item12, Projectile.Center);
					Fx.Ring(Projectile.Center, 36f, 8, DustID.PurpleCrystalShard, 1.2f);
				}
				// Fim do ciclo: recomeça a caçada (a luta continua até o tempo acabar).
				if (shotPhase >= ShotInterval * 3f * Volleys) {
					Projectile.localAI[0] = 0f;
				}
			}

			// Flutuação ida: pulso de "piscar" — o olho nunca fica estático.
			Projectile.rotation = (float)System.Math.Sin(Projectile.localAI[0] * 0.06f) * 0.15f;

			if (Main.netMode != NetmodeID.Server) {
				if (Main.rand.NextBool(8)) {
					Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(20f, 20f),
						DustID.Shadowflame, new Vector2(0f, -0.5f), 100, default, 1.0f);
					d.noGravity = true;
				}
				Lighting.AddLight(Projectile.Center, 0.45f, 0.2f, 0.7f);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// Pupila dilatando durante a mira (leitura: vai atirar).
			float aim = System.Math.Clamp((Projectile.localAI[0] - HuntTicks) / (float)AimTicks, 0f, 1f);
			float pulse = 1f + 0.1f * (float)System.Math.Sin(Projectile.localAI[0] * 0.3f) + 0.12f * aim;

			Color glow = new Color(120, 200, 140) * (0.35f + 0.3f * aim);
			Main.spriteBatch.Draw(tex, pos, null, glow, Projectile.rotation,
				tex.Size() * 0.5f, pulse * 1.35f, SpriteEffects.None, 0f);
			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation,
				tex.Size() * 0.5f, pulse, SpriteEffects.None, 0f);
			return false;
		}
	}
}