using EcosDoAbismo.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Estilhaço Ressonante: o cristal que o Guardião Corrompido arranca do
	/// próprio filete e dispara em leque.
	///
	/// Compartilha a ARTE do <see cref="EstilhacoDeGelo"/> — mesma silhueta de
	/// fragmento, e assim os dois leem como o MESMO material — mas não o tema:
	/// o estilhaço de gelo deixa rastro de neve, e neve no Núcleo do Abismo não
	/// faz sentido. Aqui o rastro é de cristal do Vazio, com um resto de fumaça
	/// roxa do material drenado.
	///
	/// Mecânica copiada do original de propósito: gravidade leve e cap de queda,
	/// então a defesa é SAIR DA LINHA do tiro, não pular no lugar.
	/// </summary>
	public class EstilhacoRessonante : ModProjectile
	{
		private const float Gravity = 0.07f;
		private const float MaxFall = 8f;

		private static Asset<Texture2D> _tex;

		// Sem isto o tML procura EstilhacoRessonante.png no autoload e o mod inteiro
		// falha ao carregar (MissingResourceException). Aponta para a arte compartilhada.
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Hostile/EstilhacoDeGelo";

		public override void SetStaticDefaults() {
			// Mesma arte do estilhaço de gelo: nenhum PNG novo, e a família de
			// fragmentos do mod fica coerente. Por isso o PreDraw desenha daqui
			// e não de TextureAssets.Projectile (que cairia na textura faltante).
			_tex = ModContent.Request<Texture2D>(
				"EcosDoAbismo/Content/Projectiles/Hostile/EstilhacoDeGelo",
				AssetRequestMode.ImmediateLoad);
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 200;
			Projectile.penetrate = 1;
			Projectile.light = 0.5f;
			Projectile.netImportant = true;
		}

		public override void AI() {
			// Queda leve — o cristal cai como fragmento solto.
			Projectile.velocity.Y += Gravity;
			if (Projectile.velocity.Y > MaxFall)
				Projectile.velocity.Y = MaxFall;

			Projectile.rotation = Projectile.velocity.ToRotation();

			if (Main.netMode != NetmodeID.Server) {
				// Rastro: cristal frio — a assinatura ressonante do Guardião.
				if (Main.rand.NextBool(3)) {
					Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
						-Projectile.velocity * 0.1f, 90, default, 1.1f);
					d.noGravity = true;
				}
				// E a fumaça roxa do que sobrou dele.
				if (Main.rand.NextBool(5)) {
					Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame,
						Main.rand.NextVector2Circular(0.6f, 0.6f), 140, default, 0.8f);
					d.noGravity = true;
				}

				Lighting.AddLight(Projectile.Center, 0.16f, 0.42f, 0.52f);
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
					Main.rand.NextVector2Circular(2.4f, 2.4f), 90, default, 1.0f);
				d.noGravity = true;
			}
			SoundEngine.PlaySound(SoundID.Item27 with { Pitch = 0.3f, Volume = 0.5f }, Projectile.Center);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = _tex.Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// Glow frio atrás: o cristal ACENDE no escuro do Abismo (e é assim
			// que o jogador vê o tiro chegando antes de levar).
			Main.spriteBatch.Draw(tex, pos, null, Palette.Crystal * 0.5f, Projectile.rotation,
				tex.Size() * 0.5f, 0.55f, SpriteEffects.None, 0f);

			Main.spriteBatch.Draw(tex, pos, null, lightColor, Projectile.rotation,
				tex.Size() * 0.5f, 0.42f, SpriteEffects.None, 0f);
			return false;
		}
	}
}
