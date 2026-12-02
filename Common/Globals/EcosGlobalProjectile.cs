using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Globals
{
	/// <summary>
	/// Chicote Flamejante (o item 218 do jogo em português, "Chicote Flamejante",
	/// que em inglês é o Flamelash): enquanto o jogador SEGURA o botão e controla
	/// a bola de fogo, a bola descarrega raios nos inimigos em volta, de tempo em
	/// tempo.
	///
	/// ATENÇÃO AO NOME: o Chicote Flamejante NÃO é o chicote vanilla. Nos nomes em
	/// português, "Chicote Flamejante" é o Flamelash — arma MÁGICA, projétil 34,
	/// que invoca uma bola de fogo controlável. O chicote de invocação (Firecracker,
	/// projétil 913) chama-se "Estalinho". Errar isso custou uma implementação
	/// inteira no item errado.
	///
	/// O gancho é o PostAI, e não o OnHitNPC, porque o efeito não depende de
	/// acertar: ele é o ataque básico em si. O PostAI roda depois da IA vanilla,
	/// então quando ele vê a bola, o ai[0] dela já foi escrito pela vanilla — e é
	/// esse ai[0] que diz se o ataque ainda está sendo controlado.
	///
	/// SÓ QUEM É DONO DA BOLA dispara: o NewProjectile manda pacote, e deixar cada
	/// máquina disparar multiplicaria os raios por jogador conectado. No servidor
	/// dedicado o dono nunca é o Main.myPlayer, então ele também fica fora.
	/// </summary>
	public class EcosGlobalProjectile : GlobalProjectile
	{
		/// <summary>De quanto em quanto tempo a bola descarrega, em ticks (~0,25 s).</summary>
		private const int Intervalo = 15;

		/// <summary>Ticks desde a última descarga. Contador LOCAL no localAI[1] da
		/// bola: o SyncProjectile não manda localAI, mas só o dono dispara, então o
		/// relógio das outras máquinas não serve para nada — e usar um campo aqui
		/// exigiria InstancePerEntity para uma bola que já é única.</summary>
		public override void PostAI(Projectile projectile) {
			if (projectile.type != ProjectileID.Flamelash)
				return;

			if (projectile.owner != Main.myPlayer)
				return;

			// "Está sendo controlada": segurando o botão, a vanilla escreve a mira
			// do mouse em ai[0]; ao soltar, ela joga -1 (e -2 depois do primeiro
			// acerto). É o próprio sinal da vanilla para "o ataque básico está
			// ativo", então não há por que reimplementar a checagem de channel.
			if (projectile.ai[0] < 0f)
				return;

			// O relógio para no talo em vez de continuar correndo: assim a descarga
			// sai no tick em que o inimigo entra no alcance, e não até 15 ticks
			// depois. Sem isso, mirar num inimigo que acabou de aparecer teria um
			// atraso que parece aleatório.
			projectile.localAI[1] = MathHelper.Min(projectile.localAI[1] + 1f, Intervalo);
			if (projectile.localAI[1] < Intervalo)
				return;

			if (Descarregar(projectile))
				projectile.localAI[1] = 0f;
		}

		/// <summary>
		/// A descarga: um raio para cada inimigo vizinho, até
		/// <see cref="CorrenteFlamejante.RaiosPorDescarga"/>. Devolve se algum raio
		/// saiu — é o que diz ao relógio se ele pode zerar.
		/// </summary>
		private static bool Descarregar(Projectile bola) {
			// O dano-base é o da bola, e os raios saem dele por fração. Uma bola
			// com dano zerado (jogador morto, item trocado) não tem o que dividir.
			if (bola.damage <= 0)
				return false;

			Vector2 origem = bola.Center;
			int[] alvos = new int[CorrenteFlamejante.RaiosPorDescarga];
			int quantos = EscolherAlvos(bola, origem, alvos);

			if (quantos == 0)
				return false;

			int tipo = ModContent.ProjectileType<CorrenteFlamejante>();
			int identidade = bola.identity;

			for (int raio = 0; raio < quantos; raio++) {
				Projectile.NewProjectile(bola.GetSource_FromThis(), origem, Vector2.Zero, tipo,
					CorrenteFlamejante.DanoDoRaio(bola.damage, raio), 0f, bola.owner,
					alvos[raio], raio, identidade);
			}

			Faisca(origem);
			return true;
		}

		/// <summary>
		/// Os inimigos que vão levar raio: os mais perto da bola, um raio cada, com
		/// a linha de visão livre. Devolve quantos foram escolhidos.
		///
		/// A escolha é gulosa por raio (o mais perto que ainda não foi escolhido)
		/// em vez de um único passo ordenando todos: com no máximo três raios e um
		/// punhado de candidatos, a diferença não aparece, e assim não há lista
		/// intermediária para alocar.
		/// </summary>
		private static int EscolherAlvos(Projectile bola, Vector2 origem, int[] alvos) {
			int quantos = 0;

			for (int raio = 0; raio < alvos.Length; raio++) {
				float melhor = CorrenteFlamejante.Alcance;
				int escolhido = -1;

				for (int i = 0; i < Main.maxNPCs; i++) {
					NPC n = Main.npc[i];
					if (!n.active || !n.CanBeChasedBy(bola))
						continue;

					bool repetido = false;
					for (int u = 0; u < quantos; u++) {
						if (alvos[u] == i) {
							repetido = true;
							break;
						}
					}
					if (repetido)
						continue;

					// A distância é testada ANTES da visão de propósito: o
					// CanHitLine é o caro da conta, e assim ele só roda para quem
					// ameaça ser o escolhido, em vez de para os 200 NPCs do mundo.
					float dist = Vector2.Distance(origem, n.Center);
					if (dist >= melhor)
						continue;

					// Sem linha de visão não há raio: raio atravessando parede
					// parece bug, não efeito.
					if (!Collision.CanHitLine(origem, 0, 0, n.Center, 0, 0))
						continue;

					melhor = dist;
					escolhido = i;
				}

				if (escolhido < 0)
					break; // acabaram os vizinhos: a descarga sai mais curta

				alvos[quantos++] = escolhido;
			}

			return quantos;
		}

		/// <summary>Clarão na bola de fogo: é de lá que os raios saem, então a
		/// faísca tem de estar na ponta de partida deles. Um por descarga, e não um
		/// por raio, senão três raios no mesmo tick dariam três clarões empilhados.</summary>
		private static void Faisca(Vector2 origem) {
			if (Main.netMode == NetmodeID.Server)
				return;

			Fx.Ring(origem, 30f, 8, DustID.GoldFlame, 2.6f);
			Lighting.AddLight(origem, 1.1f, 0.66f, 0.2f);
		}
	}
}
