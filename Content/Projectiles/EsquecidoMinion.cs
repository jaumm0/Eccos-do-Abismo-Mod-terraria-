using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// Base dos três Esquecidos que o <see cref="Items.Weapons.Magic.CajadoDosEsquecidos"/>
	/// ergue. Carrega tudo o que os três têm em comum — seguir o dono, achar
	/// alvo, cair com o dono, morrer bonito — e cada subclasse só define os
	/// próprios números e o próprio ataque.
	///
	/// O que faz disto um bicho de MAGO e não de summoner é
	/// <c>minionSlots = 0f</c>: <c>minion = true</c> dá a IA de seguidor e a
	/// mira automática do jogo, mas o slot não é cobrado. É por isso que o
	/// limite aqui é um TETO CONTADO (2 vivos, ver
	/// <see cref="ContarVivos"/>) e não o <c>player.maxMinions</c> — o mago não
	/// tem slots para gastar, então o freio tem de ser outro.
	///
	/// Eles NÃO expiram por tempo: seguram <c>timeLeft = 2</c> a cada tique e
	/// só caem quando alguém os mata, ou quando o dono morre. É a mesma mecânica
	/// do <see cref="GuardiaoMinion"/>, com uma diferença importante — lá o
	/// buff de invocação é quem segura o minion vivo, aqui não existe buff
	/// nenhum (não há cronômetro para refrescar), então a morte do dono é
	/// tratada direto no <see cref="AI"/>.
	/// </summary>
	public abstract class EsquecidoMinion : ModProjectile
	{
		/// <summary>Distância a que o Esquecido enxerga inimigo, em pixels.</summary>
		protected abstract float Alcance { get; }

		/// <summary>Teto de velocidade. É o que separa o Morto apressado do Campeão pesado.</summary>
		protected abstract float VelocidadeMaxima { get; }

		/// <summary>Onde ele fica quando não há briga, relativo ao dono. Cada tipo
		/// num canto diferente, senão os dois vivos viram um borrão só.</summary>
		protected abstract Vector2 Posto { get; }

		/// <summary>Poeira da morte dele — cristal para o Espectro, sobra do
		/// Vazio para o Campeão, nada de roxo para o Morto.</summary>
		protected virtual int PoeiraDeMorte => DustID.Shadowflame;

		/// <summary>O ataque: chamado a cada tique com um alvo em alcance.</summary>
		protected abstract void Atacar(NPC alvo);

		public override void SetStaticDefaults() {
			// Dão a ele a mira automática de minion (o alvo do jogador vale para
			// os três) e o tratamento de "bicho de estimação" do jogo, que é o
			// que impede o despawn por distância.
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.friendly = true;

			// Dano MÁGICO, não de invocação: escala com os mesmos bônus da arma
			// que o ergueu. Se fosse DamageClass.Summon, o item seria um cajado
			// de mago que escala com equipamento de summoner — incoerente.
			Projectile.DamageType = DamageClass.Magic;

			Projectile.minion = true;
			Projectile.minionSlots = 0f;   // NÃO cobra slot: é o ponto do item
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;
			Projectile.timeLeft = 2;

			// width/height ficam para a subclasse: o corpo de cada um é o que
			// decide a hitbox, e a base não tem como adivinhar.
		}

		public override void AI() {
			Player player = Main.player[Projectile.owner];

			// Sem o dono o contrato acaba: os Esquecidos voltam ao pó com ele.
			// (Não há buff para o jogo limpar sozinho, então é aqui.)
			if (!player.active || player.dead) {
				Projectile.Kill();
				return;
			}

			// Seguram a própria vida. Só caem quando morrem — o limite do item é
			// o teto de 2, não um cronômetro.
			Projectile.timeLeft = 2;

			NPC alvo = AcharAlvo(Alcance);

			if (alvo != null)
				Atacar(alvo);
			else
				VoltarPara(player);

			// Fricção e teto de velocidade, iguais para os três: é o que faz o
			// movimento parecer flutuação e não um sprite empurrado no eixo.
			Projectile.velocity *= 0.92f;
			if (Projectile.velocity.Length() > VelocidadeMaxima)
				Projectile.velocity = Vector2.Normalize(Projectile.velocity) * VelocidadeMaxima;
		}

		/// <summary>Inimigo mais próximo em alcance, ou null.</summary>
		protected NPC AcharAlvo(float alcance) {
			NPC melhor = null;
			float melhorDist = alcance;

			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC n = Main.npc[i];

				// Mesmo filtro do Guardião: fora os amigos, os bonecos de treino
				// (lifeMax baixo) e quem não toma dano.
				if (!n.active || n.friendly || n.lifeMax <= 5 || n.dontTakeDamage)
					continue;

				float dist = Vector2.Distance(n.Center, Projectile.Center);
				if (dist < melhorDist) {
					melhorDist = dist;
					melhor = n;
				}
			}

			return melhor;
		}

		/// <summary>Sem briga: volta para o posto ao lado do dono.</summary>
		protected virtual void VoltarPara(Player player) {
			Vector2 posto = player.Center + new Vector2(Posto.X * player.direction, Posto.Y);
			Vector2 ate = posto - Projectile.Center;

			// Longe demais (o jogador teleportou, morreu e voltou): recolhe
			// direto. Sem isso o Esquecido atravessa o mundo atrás do dono e
			// chega minutos depois da briga ter acabado.
			if (ate.Length() > 2000f) {
				Projectile.position = posto;
				Projectile.netUpdate = true;
				return;
			}

			if (ate.Length() > 30f)
				Projectile.velocity += Vector2.Normalize(ate) * 0.15f;

			// Flutuação de quem está parado: sem ela o sprite fica colado no ar
			// como um decalque.
			if (Projectile.velocity.Length() < 0.5f)
				Projectile.position.Y += (float)System.Math.Sin(Main.GameUpdateCount * 0.05f) * 0.15f;
		}

		/// <summary>
		/// Quantos Esquecidos deste jogador estão de pé. É o freio do item — e é
		/// contado por TIPO-BASE (<c>is EsquecidoMinion</c>) e não por uma lista
		/// de tipos: assim acrescentar um quarto Esquecido amanhã não exige
		/// lembrar de atualizar este número em outro arquivo.
		/// </summary>
		public static int ContarVivos(Player player) {
			int quantos = 0;

			for (int i = 0; i < Main.maxProjectiles; i++) {
				Projectile p = Main.projectile[i];
				if (p.active && p.owner == player.whoAmI && p.ModProjectile is EsquecidoMinion)
					quantos++;
			}

			return quantos;
		}

		public override void OnKill(int timeLeft) {
			if (Main.netMode == NetmodeID.Server)
				return;

			Fx.Burst(Projectile.Center, 18f, 10, PoeiraDeMorte, 3.4f);
			Lighting.AddLight(Projectile.Center, 0.18f, 0.26f, 0.34f);
		}
	}
}
