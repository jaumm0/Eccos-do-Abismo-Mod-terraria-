using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Lich
{
	/// <summary>
	/// Míssil arcano: sai das esferas das mãos do Lich e persegue o jogador por pouco mais de
	/// 1 s, depois segue reto (dá para desviar). ai[0] = índice do jogador alvo; ai[1] = 1 desliga a perseguição (anel de mísseis).
	/// </summary>
	public class MisselArcano : ModProjectile
	{
		protected virtual int HomingTicks => 70;
		protected virtual float Speed => 9.5f;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 22;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] == 1 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item20 with { Pitch = 0.4f }, Projectile.Center);
			Player target = Main.player[(int)Projectile.ai[0]];
			if (Projectile.ai[1] == 0 && Projectile.localAI[0] < HomingTicks && target.active && !target.dead) {
				Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Speed;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.045f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (!Main.dedServ) {
				Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 1.1f);
				if (Main.rand.NextBool(2)) {
					Dust d = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.5f, DustID.IceTorch, -Projectile.velocity * 0.15f, 100, default, 1.2f);
					d.noGravity = true;
				}
			}
		}

		public override void OnKill(int timeLeft) {
			if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
			if (Projectile.owner == Main.myPlayer)
				Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ImpactoArcano>(), 0, 0, Main.myPlayer);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			LichSheet s = LichSheets.MisselArcano;
			// a arte do pixelfx aponta para a direita: gira pela velocidade
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, s.Source(s.FrameAt(Projectile.localAI[0])),
				Color.White, Projectile.rotation, s.Pivot, Projectile.scale, SpriteEffects.None);
			return false;
		}
	}

	/// <summary>
	/// Estrela cadente: cai do céu acelerando sobre a área do jogador e estoura no chão.
	/// Usa a mesma arte do míssil, apontada para baixo. ai[1] = altura dos pés do jogador quando
	/// foi lançada (só colide com blocos perto dali, para não morrer no teto de uma caverna).
	/// </summary>
	public class EstrelaArcana : MisselArcano
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Lich/MisselArcano";
		protected override int HomingTicks => 0;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.scale = 0.85f;
		}

		public override void AI() {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.22f, 15f);
			Projectile.tileCollide = Projectile.Center.Y > Projectile.ai[1] - 120;
			base.AI();
		}
	}
}
