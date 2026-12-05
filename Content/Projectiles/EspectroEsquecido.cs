using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// O Esquecido que já perdeu o corpo: flutua, mantém distância e atira
	/// dardos. Não troca soco — se o inimigo encosta, ele recua.
	///
	/// O ritmo do tiro mora no <c>ai[0]</c>, que é sincronizado, e não no
	/// <c>localAI</c>: o tiro é decidido pelo dono e as outras máquinas precisam
	/// ver o mesmo espectro piscando na mesma hora. Quem de fato spawna o dardo
	/// é só o dono — o NewProjectile manda pacote, e cada máquina disparando
	/// multiplicaria os dardos por jogador conectado.
	/// </summary>
	public class EspectroEsquecido : EsquecidoMinion
	{
		/// <summary>Tiques entre um dardo e o seguinte.</summary>
		private const int Cadencia = 60;

		/// <summary>Distância que ele tenta manter do alvo.</summary>
		private const float DistanciaIdeal = 320f;

		/// <summary>Folga em volta da distância ideal: dentro dela ele só flutua,
		/// em vez de ficar tremendo para frente e para trás no limite exato.</summary>
		private const float Folga = 60f;

		protected override float Alcance => 800f;
		protected override float VelocidadeMaxima => 8f;

		/// <summary>Posto à direita e mais alto: ele paira, não anda.</summary>
		protected override Vector2 Posto => new Vector2(52f, -78f);

		protected override int PoeiraDeMorte => DustID.BlueCrystalShard;

		public override void SetDefaults() {
			base.SetDefaults();

			Projectile.width = 26;
			Projectile.height = 36;
			Projectile.knockBack = 1f;
		}

		protected override void Atacar(NPC alvo) {
			Vector2 ate = alvo.Center - Projectile.Center;
			float dist = ate.Length();

			// Direção na mão em vez de Vector2.SafeNormalize: esta build do
			// tModLoader não expõe o helper como extensão, e o caso degenerado
			// (dist == 0) é uma linha só.
			Vector2 direcao = dist > 0.01f ? ate / dist : Vector2.UnitX;

			if (dist < DistanciaIdeal - Folga)
				Projectile.velocity -= direcao * 0.30f;   // encostou: recua
			else if (dist > DistanciaIdeal + Folga)
				Projectile.velocity += direcao * 0.22f;   // longe: aproxima

			Projectile.ai[0]++;
			if (Projectile.ai[0] < Cadencia)
				return;

			Projectile.ai[0] = 0f;

			// Longe demais para valer um dardo: o espectro fica só na presença.
			if (dist > DistanciaIdeal + 400f)
				return;

			if (Projectile.owner == Main.myPlayer) {
				Vector2 velocidade = direcao * 11f;
				Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, velocidade,
					ModContent.ProjectileType<DardoEspectral>(),
					(int)(Projectile.damage * 0.6f), 1f, Projectile.owner);
			}

			if (Main.netMode != NetmodeID.Server)
				SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.35f, Pitch = 0.35f, MaxInstances = 4 },
					Projectile.Center);
		}
	}
}
