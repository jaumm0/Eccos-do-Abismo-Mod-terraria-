using EcosDoAbismo.Common.Effects;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// O dardo do <see cref="EspectroEsquecido"/>: um losango de luz fria que
	/// atravessa o ar. Segue reto — quem mira é o espectro, não o dardo.
	///
	/// A rotação é recalculada da velocidade a cada tique em vez de ser
	/// definida uma vez no spawn. Isso parece redundante, mas é o jeito certo
	/// aqui: o SyncProjectile manda a velocidade e NÃO manda a rotação, então
	/// um dardo que guardasse a rotação do spawn apareceria torto nas outras
	/// máquinas. Derivando da velocidade, que é sincronizada, todo mundo vê o
	/// dardo apontado para o mesmo lado.
	/// </summary>
	public class DardoEspectral : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;

			Projectile.friendly = true;

			// Magia, para casar com quem o atirou: sem isso o dardo escalaria
			// por uma classe de dano diferente do espectro.
			Projectile.DamageType = DamageClass.Magic;

			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = true;
			Projectile.light = 0.45f;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();

			if (Main.netMode == NetmodeID.Server)
				return;

			Lighting.AddLight(Projectile.Center, 0.24f, 0.42f, 0.55f);

			if (Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
					Main.rand.NextVector2Circular(0.8f, 0.8f), 120, default, 0.8f);
				d.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			if (Main.netMode == NetmodeID.Server)
				return;

			Fx.Burst(Projectile.Center, 12f, 8, DustID.BlueCrystalShard, 3f);
		}
	}
}
