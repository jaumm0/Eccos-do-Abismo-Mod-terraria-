using System;
using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// O anel do Lampião da Saúde (pixelfx cura/aura): segue o dono enquanto cresce e, quando a onda passa,
	/// abençoa os aliados no raio. Aliado = você, quem está sem PvP, ou quem está no seu time.
	/// </summary>
	public class AuraDaSaude : ModProjectile
	{
		// gerado por /tmp/export_aura.mjs
		private static readonly LichSheet Folha = new(15, 10, 400, 406, 20, 200, 206, false);
		public const float Raio = 380f;

		public override string Texture => "EcosDoAbismo/Content/Projectiles/AuraDaSaude";

		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 900;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 8;
			Projectile.friendly = false; Projectile.hostile = false;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Folha.LengthTicks;
		}

		private float Age => Folha.LengthTicks - Projectile.timeLeft;

		public override void AI() {
			Player dono = Main.player[Projectile.owner];
			if (dono.active && !dono.dead) Projectile.Center = dono.Center + new Vector2(dono.direction * 6, -30);
			if (Age == 1) {
				if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.3f, Volume = 0.6f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) Abencoar(dono);
			}
			Lighting.AddLight(Projectile.Center, new Vector3(0.25f, 0.6f, 0.3f) * (1f - Age / Folha.LengthTicks));
		}

		/// <summary>Dá a bênção a todo aliado no raio. Para os outros jogadores, avisa o servidor.</summary>
		private void Abencoar(Player dono) {
			int buff = ModContent.BuffType<BencaoDoLampiao>();
			foreach (Player p in Main.ActivePlayers) {
				if (p.dead || p.Distance(Projectile.Center) > Raio) continue;
				bool aliado = p.whoAmI == dono.whoAmI || !p.hostile || !dono.hostile || (p.team != 0 && p.team == dono.team);
				if (!aliado) continue;
				if (p.whoAmI == Main.myPlayer) p.AddBuff(buff, BencaoDoLampiao.Duracao);
				else if (Main.netMode == NetmodeID.MultiplayerClient) NetMessage.SendData(MessageID.AddPlayerBuff, -1, -1, null, p.whoAmI, buff, BencaoDoLampiao.Duracao);
				if (!Main.dedServ) for (int i = 0; i < 10; i++) {
					Dust d = Dust.NewDustDirect(p.position, p.width, p.height, DustID.GreenFairy, 0f, -2f, 100, default, 1.1f);
					d.noGravity = true;
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Rectangle src = Folha.Source(Folha.FrameAt(Age));
			Vector2 pos = Projectile.Center - Main.screenPosition;
			pos = new Vector2((float)Math.Round(pos.X), (float)Math.Round(pos.Y));
			// o anel do pixelfx tem raio ~200 px; esticamos até o raio real da bênção mantendo os pixels nítidos o bastante
			float escala = Raio / 200f;
			Main.EntitySpriteDraw(ModContent.Request<Texture2D>(Texture).Value, pos, src, Color.White, 0f, Folha.Pivot, escala, SpriteEffects.None);
			Main.EntitySpriteDraw(ModContent.Request<Texture2D>(Texture + "_Luz").Value, pos, src, new Color(1f, 1f, 1f, 0f), 0f, Folha.Pivot, escala, SpriteEffects.None);
			return false;
		}
	}
}
