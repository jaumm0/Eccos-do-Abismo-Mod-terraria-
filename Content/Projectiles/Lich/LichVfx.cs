using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Lich
{
	/// <summary>
	/// Base dos efeitos do Lich Arcano: um projétil parado que toca uma folha do pixelfx uma vez
	/// (ou em loop) ancorado no próprio centro, e some no fim. Os que causam dano definem uma
	/// janela de tempo (<see cref="Hurts"/>) e uma área (<see cref="HurtBox"/>) — fora dela não
	/// machucam, então a animação de aviso nunca pune o jogador.
	/// </summary>
	public abstract class LichVfx : ModProjectile
	{
		protected abstract LichSheet Sheet { get; }

		/// <summary>Ticks desde que nasceu (local em cada cliente; o efeito é determinístico).</summary>
		protected float Age => Projectile.localAI[0];

		/// <summary>Cor de luz que o efeito joga no mundo, se houver.</summary>
		protected virtual Vector3 LightColor => new Vector3(0.12f, 0.32f, 0.75f);

		/// <summary>Machuca agora? (janela da animação em que o golpe está de fato no ar)</summary>
		protected virtual bool Hurts => false;

		/// <summary>Área de dano em coordenadas do mundo.</summary>
		protected virtual Rectangle HurtBox => Projectile.Hitbox;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.hostile = false;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Sheet.LengthTicks + 2;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.localAI[0]++;
			OnTick();
			if (!Sheet.Loop && Age >= Sheet.LengthTicks)
				Projectile.Kill();
			if (!Main.dedServ && LightColor != Vector3.Zero) {
				float k = Sheet.Loop ? 1f : 1f - Age / Sheet.LengthTicks;
				Lighting.AddLight(Projectile.Center, LightColor * (0.4f + 0.6f * k));
			}
		}

		/// <summary>Gancho por tick para sons, tremor e eventos (invocar, etc.).</summary>
		protected virtual void OnTick() { }

		public override bool CanHitPlayer(Player target) => Hurts;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
			Hurts && HurtBox.Intersects(targetHitbox);

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			LichSheet s = Sheet;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, s.Source(s.FrameAt(Age)),
				Color.White * Projectile.Opacity, Projectile.rotation, s.Pivot, Projectile.scale, SpriteEffects.None);
			return false;
		}
	}
}
