using System;
using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Lich
{
	/// <summary>
	/// Alma Necrótica (golpe do Lich Arcano): uma chama de alma verde com caveirinhas girando em volta (efeito
	/// shadow/necro-skulls da galeria do pixelfx). Flutua devagar atrás do jogador; encostar na alma ou no anel de
	/// caveiras machuca. ai[0] = jogador alvo.
	/// </summary>
	public class AlmaNecrotica : ModProjectile
	{
		private static readonly LichSheet Folha = new(90, 21, 194, 186, 30, 96, 176, true);
		// centro da alma dentro do quadro (o pivô da folha é o pé do efeito)
		private static readonly Vector2 Alma = new(99, 90);
		private const int Vida = 330;
		private float Age => Projectile.localAI[0];
		private float Op => MathHelper.Clamp(Age / 20f, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / 20f, 0f, 1f);

		public override string Texture => "EcosDoAbismo/Content/Projectiles/Lich/AlmaNecrotica";
		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 500;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 40;
			Projectile.hostile = true;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Vida;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Age == 1 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item103 with { Pitch = 0.3f, Volume = 0.6f }, Projectile.Center);
			Player p = Main.player[(int)Projectile.ai[0]];
			if (p.active && !p.dead) {
				Vector2 quer = (p.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * (Age < 40 ? 1.2f : 2.6f);
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, quer, 0.04f);
			}
			if (!Main.dedServ) Lighting.AddLight(Projectile.Center, new Vector3(0.15f, 0.6f, 0.45f) * Op);
		}

		public override bool CanHitPlayer(Player target) => Op > 0.6f;
		// a alma e o anel de caveiras (raio ~80 px)
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
			Op > 0.6f && Vector2.Distance(targetHitbox.ClosestPointInRect(Projectile.Center), Projectile.Center) < 78f;

		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Weak, 240);

		public override bool PreDraw(ref Color lightColor) {
			Texture2D cor = ModContent.Request<Texture2D>(Texture).Value, luz = ModContent.Request<Texture2D>(Texture + "_Luz").Value;
			Rectangle src = Folha.Source(Folha.FrameAt(Age));
			Vector2 pos = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(cor, pos, src, Color.White * Op, 0f, Alma, 1f, SpriteEffects.None);
			Main.EntitySpriteDraw(luz, pos, src, new Color(Op, Op, Op, 0f), 0f, Alma, 1f, SpriteEffects.None);
			return false;
		}
	}
}
