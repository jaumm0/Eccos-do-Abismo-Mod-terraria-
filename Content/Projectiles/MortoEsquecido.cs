using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// O Esquecido básico: um corpo que ainda lembra como se anda. Vai reto no
	/// inimigo mais perto e bate por contato — o dano é o do próprio projétil
	/// amigo, não um golpe disparado à parte.
	///
	/// É o padrão do cajado de propósito: é o mais simples de entender, e quem
	/// aperta o botão esquerdo pela primeira vez não devia precisar descobrir
	/// nada.
	/// </summary>
	public class MortoEsquecido : EsquecidoMinion
	{
		protected override float Alcance => 900f;
		protected override float VelocidadeMaxima => 9f;

		/// <summary>Posto à esquerda do dono, mais baixo que os outros dois — ele anda.</summary>
		protected override Vector2 Posto => new Vector2(-52f, -58f);

		public override void SetDefaults() {
			base.SetDefaults();

			Projectile.width = 24;
			Projectile.height = 30;
			Projectile.knockBack = 4f;
		}

		protected override void Atacar(NPC alvo) {
			Vector2 ate = alvo.Center - Projectile.Center;
			Projectile.velocity += Vector2.Normalize(ate) * 0.35f;
		}
	}
}
