using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// O Esquecido que foi enterrado com o que tinha de valor: maior, mais lento
	/// e mais pesado. O que o separa do <see cref="MortoEsquecido"/> não é um
	/// ataque novo, é o PESO — ele demora a chegar, mas quando chega o
	/// <c>knockBack</c> alto joga o inimigo longe.
	///
	/// Fica de propósito sem ataque próprio: dois corpos a corpo com números
	/// diferentes é uma escolha mais honesta do que inventar uma investida que
	/// a silhueta não sustenta.
	/// </summary>
	public class CampeaoEsquecido : EsquecidoMinion
	{
		protected override float Alcance => 1000f;
		protected override float VelocidadeMaxima => 5.5f;   // a lentidão é o preço

		/// <summary>Posto atrás do dono, e mais alto — ele é grande e não cabe colado.</summary>
		protected override Vector2 Posto => new Vector2(0f, -70f);

		protected override int PoeiraDeMorte => DustID.Shadowflame;

		public override void SetDefaults() {
			base.SetDefaults();

			Projectile.width = 32;
			Projectile.height = 42;
			Projectile.knockBack = 9f;   // o peso dele sente-se no impacto
		}

		protected override void Atacar(NPC alvo) {
			Vector2 ate = alvo.Center - Projectile.Center;
			Projectile.velocity += Vector2.Normalize(ate) * 0.22f;
		}
	}
}
