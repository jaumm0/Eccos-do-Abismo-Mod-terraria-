using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Meteoro do Vazio: cai do céu durante a Fase 2 do Guardião. Atelegrafado no
	/// chão antes do lançamento — a defesa é sair do anel, não correr depois.
	/// Ao colidir, estilha rocha e escuridão em burst (dano só no impacto).
	/// </summary>
	public class MeteoroDoVazio : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.light = 0.5f;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;

			// Cauda: brasa e fumaça enquanto cai.
			if (Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(0f, -10f), DustID.PurpleCrystalShard,
					-Projectile.velocity * 0.25f + new Vector2(0f, -1f), 120, default, 1.4f);
				d.noGravity = true;
			}
			if (Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.Smoke,
					Main.rand.NextVector2Circular(0.5f, 0.5f), 140, default, 1.1f);
			}
		}

		public override void OnKill(int timeLeft) {
			// Impacto: burst duplo (escuridão viva + fumaça de pedra).
			for (int i = 0; i < 12; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard,
					Main.rand.NextVector2Circular(3.5f, 3.5f), 120, default, Main.rand.NextFloat(1.2f, 1.8f));
				d.noGravity = true;
			}
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke,
					Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 0f));
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.9f);

			// Terremoto curto: o chão sente o peso da rocha.
			Fx.Shake(5.5f);
			SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

			// Leve destruição: cratera pequena onde o terreno cede.
			Fx.CraterDamage(Projectile.Bottom + new Vector2(0f, 6f), 3);

			// Efeitos de impacto (cosméticos): nova sombria + pilar de luz do Vazio
			// erguendo da cratera. Fora do cliente: spawn de projétil fica no host.
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero,
					ModContent.ProjectileType<ImpactoDoVazio>(), 0, 0f, Main.myPlayer);
				Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Bottom + new Vector2(0f, 8f), Vector2.Zero,
					ModContent.ProjectileType<PilarDeVazio>(), 0, 0f, Main.myPlayer);
			}
		}
	}
}