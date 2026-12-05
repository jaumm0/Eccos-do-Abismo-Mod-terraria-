using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// A crescente que o corte da Katana abre no ar — o golpe da Lâmina da
	/// Terra, em NEGRO.
	///
	/// Por que não é o projétil do jogo (o 985) direto: porque o verde dele é
	/// código, não dado. O <c>AI_191_TrueNightsEdge</c> acende o chão com
	/// <c>Lighting.AddLight(..., (64, 220, 96))</c> e o desenho tem as cores
	/// fixas; nada disso passa por um campo que dê para trocar. Manter o
	/// projétil do vanilla e pintar por cima deixaria o rastro e a luz verdes
	/// para sempre.
	///
	/// Então a FORMA é a do jogo — a mesma máscara, os mesmos 4 quadros, a
	/// mesma receita de camadas (ver <see cref="CrescenteNegra"/>) — e o
	/// MOVIMENTO é o do jogo, copiado do ramo do 985: larga a 60 px/tique
	/// (12 × 5, a velocidade de tiro do 757), vai FREANDO 6% por tique
	/// enquanto passa de 8 px/tique, começa 1,5× maior e encolhe até 1×, vive
	/// <c>ai[1] + 25</c> tiques (43 com o ai[1] do vanilla) e fere num CONE de
	/// 90 px por 45° à frente — exatamente a caixa que o 985 usa em
	/// <c>Projectile.Colliding</c>. O que muda é só a cor, a poeira e o que
	/// ela acende.
	///
	/// A forma é uma LUA CRESCENTE atravessada no caminho: o lado convexo
	/// lidera o voo e as duas pontas ficam para trás. Não é uma barra dobrada
	/// — a espessura varia (máxima no meio, zero nas pontas), e é justamente
	/// isso que separa "corte" de "boomerangue".
	///
	/// Três armadilhas que este projétil tem de desviar:
	///
	/// 1. <c>penetrate = -1</c> sozinho NÃO dá imunidade contra o mesmo
	///    inimigo. Sem <see cref="Projectile.localNPCHitCooldown"/>, um rasgo
	///    parado dentro de um chefe aplicaria dano a cada tique e derreteria
	///    qualquer coisa. O vanilla usa -1 aqui (acerta cada um UMA vez), e é
	///    o que vale.
	///
	/// 2. A caixa padrão (AABB) acertaria inimigos bem acima e abaixo de uma
	///    fenda que é FINA. O 985 resolve com um cone à frente, e é o cone que
	///    este projétil usa — ele acompanha a escala, então a crescente que
	///    nasce grande alcança mais longe, como no vanilla.
	///
	/// 3. A poeira não pode nascer no CENTRO do projétil. Enquanto a fenda era
	///    uma agulha ao longo do voo, o centro bastava; agora a crescente tem
	///    144 px de ponta a ponta, e poeira só no centro desenharia um risco
	///    fino atravessando um rasgo alto — o rastro pararia de acompanhar a
	///    forma. Ver <see cref="AI"/>.
	/// </summary>
	public class RasgoNegro : ModProjectile
	{
		/// <summary>
		/// O <c>ai[1]</c> de reserva, caso o projétil nasça de algum caminho que
		/// não seja a katana. É o valor do vanilla (18 fixo na crescente).
		/// </summary>
		private const float DuracaoPadrao = 18f;

		/// <summary>
		/// Quanto a crescente vive DEPOIS da duração do golpe. É do vanilla:
		/// <c>AI_191</c> mata o 985 em <c>ai[1] + 25</c>. Com os 18 do golpe
		/// dão 43 tiques — o tempo de voo inteiro, e não os 90 de
		/// <c>timeLeft</c>, que o jogo nem chega a usar.
		/// </summary>
		private const float CaudaDeVida = 25f;

		/// <summary>
		/// Abaixo desta velocidade a crescente para de frear. É do vanilla: sem
		/// o corte, o 0,94 por tique levaria a velocidade a zero e o corte
		/// ficaria pendurado no ar no fim da vida.
		/// </summary>
		private const float VelocidadeMinima = 8f;

		/// <summary>O atrito por tique — 6%, do vanilla.</summary>
		private const float Atrito = 0.94f;

		/// <summary>
		/// A duração do golpe — o <c>ai[1]</c> que a katana manda. O mesmo
		/// número que o vanilla passa para o arco (o <c>itemAnimationMax</c>) e
		/// o 18 fixo da crescente. Mora em campo, e não em propriedade, porque
		/// vem do projétil: a vida (<see cref="vida"/>) e o encolhimento são
		/// calculados a partir dele.
		/// </summary>
		private float duracao = DuracaoPadrao;

		/// <summary>Quanto tempo o rasgo vive, em tiques: o golpe mais a cauda.</summary>
		private int vida = (int)DuracaoPadrao + (int)CaudaDeVida;

		/// <summary>
		/// Quantos passos de pós-imagem o rastro guarda. Ver <see cref="SetStaticDefaults"/>.
		/// </summary>
		private const int RastroPassos = 6;

		/// <summary>
		/// Trava do tremor de tela, em tiques. Numa horda o <see cref="OnHitNPC"/>
		/// dispara várias vezes no MESMO tique (a fenda atravessa tudo), e sem
		/// trava a tela viraria um terremoto a cada corte num formigueiro.
		/// Campo simples, e não <c>localAI</c>, porque o reset do <c>localAI</c>
		/// é responsabilidade do vanilla e aqui a intenção tem de ser explícita.
		/// </summary>
		private int travaTremor;

		public override void SetStaticDefaults() {
			// ESTAS DUAS LINHAS SÃO OBRIGATÓRIAS PARA O PÓS-IMAGEM. O array
			// Projectile.oldPos existe em todo projétil, mas o vanilla só o
			// PREENCHE quando o tipo declara um cache de rastro; sem elas o
			// array fica zerado e o rastro desenha todas as cópias empilhadas
			// na origem do mundo.
			ProjectileID.Sets.TrailCacheLength[Type] = RastroPassos;
			ProjectileID.Sets.TrailingMode[Type] = 0;

			// A folha de 4 quadros é a animação original da máscara (ver
			// CrescenteNegra.Quadros). Sem esta linha o tModLoader lê a textura
			// como um quadro único de 180x720 e o desenho sai esticado.
			Main.projFrames[Type] = CrescenteNegra.Quadros;
		}

		public override void SetDefaults() {
			// O TAMANHO é o do 985: 8x8. Ele NÃO é a caixa que fere — quem mede
			// o ferimento é o cone do Colliding —, mas é ele que decide duas
			// coisas: quando o corte bate na parede (tileCollide) e onde ficam
			// as cópias da pós-imagem (o oldPos guarda o canto, e o desenho
			// reconstrói o centro com Size/2, seja qual for o tamanho).
			Projectile.width = 8;
			Projectile.height = 8;

			Projectile.friendly = true;
			Projectile.hostile = false;

			// Dano MELEE: quem dispara é uma katana, e o rasgo tem de escalar
			// com os mesmos bônus que a lâmina.
			Projectile.DamageType = DamageClass.Melee;

			// Estes três são o RETRATO do 985 (ver SetDefaults do vanilla):
			// atravessa tudo (penetrate -1) e acerta cada inimigo UMA vez (o -1
			// local). O 985 NÃO usa o cooldown de corpo a corpo do dono — quem
			// usa é o arco do giro —, e é de propósito que se copia isso: quem
			// estiver dentro dos dois cones leva as duas partes do golpe, como
			// no vanilla.
			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;

			// O 985 morre na parede. Aqui também: um rasgo que atravessa a
			// montanha inteira não lê como corte, lê como erro de colisão.
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;

			// O dono manda: só fere perto dele (o vanilla usa 300 px).
			Projectile.ownerHitCheck = true;
			Projectile.ownerHitCheckDistance = 300f;

			// A instância do projétil é RECICLADA entre spawns, então os campos
			// de estado têm de voltar ao padrão aqui — senão o segundo rasgo da
			// partida já nasceria sem tremor.
			duracao = DuracaoPadrao;
			vida = (int)DuracaoPadrao + (int)CaudaDeVida;
			travaTremor = 0;

			// A vida de verdade é posta no OnSpawn (o golpe + a cauda); este
			// valor é só a rede de segurança para o caso de ninguém mandar ai.
			Projectile.timeLeft = vida;
		}

		/// <summary>
		/// A vida vem do <c>ai[1]</c> — o mesmo número que define a duração do
		/// golpe —, e não de uma constante: é o vanilla (morte em
		/// <c>ai[1] + 25</c>) e é o que deixa a investida do botão direito
		/// mandar um tempo diferente sem uma segunda constante para manter em dia.
		/// </summary>
		public override void OnSpawn(IEntitySource source) {
			duracao = Projectile.ai[1] > 0f ? Projectile.ai[1] : DuracaoPadrao;
			vida = (int)duracao + (int)CaudaDeVida;
			Projectile.timeLeft = vida;
		}

		public override void AI() {
			// Derivada da velocidade, que o SyncProjectile manda — a rotação em
			// si NÃO é sincronizada, então guardá-la do spawn deixaria o rasgo
			// torto nas outras máquinas.
			Projectile.rotation = Projectile.velocity.ToRotation();

			// O FREIO é do vanilla: 6% por tique enquanto passa de 8 px/tique.
			// É ele que faz o corte SAIR disparado e ir perdendo força — o
			// risco abre rápido e fecha devagar. Sem o freio a crescente
			// atravessaria o mapa inteiro.
			if (Projectile.velocity.Length() > VelocidadeMinima)
				Projectile.velocity *= Atrito;

			// O corte se ESVAZIA enquanto voa: nasce no quadro cheio (0) e
			// termina no arco fino (3). Não é um laço — um laço faria a
			// crescente pulsar cheia e vazia várias vezes dentro de um voo só,
			// o que lê como piscada de sprite.
			Projectile.frame = Math.Clamp(
				(int)((vida - Projectile.timeLeft) / (float)vida * CrescenteNegra.Quadros),
				0, CrescenteNegra.Quadros - 1);

			// A ESCALA também é do vanilla: nasce 1,5× e encolhe até 1× (o
			// <c>Utils.Remap(..., 1.5f, 1f)</c> do ramo do 985). Como o cone de
			// ferimento acompanha a escala, o golpe começa largo e vai
			// afinando — a crescente "abre" e depois assenta.
			float avanco = MathHelper.Clamp(
				(vida - Projectile.timeLeft - duracao * 0.5f) / (vida - duracao * 0.5f),
				0f, 1f);
			float curva = 1f - (1f - avanco) * (1f - avanco);
			Projectile.scale = MathHelper.Lerp(1.5f, 1f, curva)
				* (Projectile.ai[2] > 0f ? Projectile.ai[2] : 1f);

			if (Main.netMode == NetmodeID.Server)
				return;

			if (travaTremor > 0)
				travaTremor--;

			// A luz acompanha a ABERTURA: a crescente acende enquanto se
			// escancara e estabiliza depois. Luz fixa do começo ao fim lê como
			// uma lanterna presa no projétil.
			//
			// A COR é violeta e fraca (ver CrescenteNegra.Luz): o rasgo é
			// negro, e um negro que ilumina o chão como um lampião não lê como
			// negro.
			float aberto = MathHelper.Clamp((vida - Projectile.timeLeft) / 5f, 0f, 1f);

			Lighting.AddLight(Projectile.Center,
				CrescenteNegra.Luz.ToVector3() * MathHelper.Lerp(0.4f, 0.75f, aberto));

			// A fenda gira em torno do eixo do voo: "ao longo" é a corda entre
			// as duas pontas, "atrás" é o sentido contrário ao movimento (onde
			// fica a esteira).
			Vector2 frente = Projectile.rotation.ToRotationVector2();
			Vector2 aoLongo = frente.RotatedBy(MathHelper.PiOver2);

			// Rastro: nasce ao longo da FENDA INTEIRA, e não no centro. As
			// pontas são finas e quase não soltam nada; o miolo, que é gordo,
			// solta mais — é esse peso que faz a esteira ter a forma do rasgo
			// em vez de ser um borrão.
			//
			// A poeira é a do abismo (Shadowflame, a mesma que o resto do mod
			// usa para energia escura) e não a 107 do vanilla, que é verde. A
			// fumaça preta por cima é o que dá volume: só faísca violeta leria
			// como fogo roxo, não como rasgo negro.
			if (Main.rand.NextBool(2)) {
				float t = Main.rand.NextFloat(-1f, 1f);

				if (Main.rand.NextFloat() < 1f - t * t) {
					Vector2 ponto = Projectile.Center + aoLongo * (t * CrescenteNegra.Comprimento * 0.5f)
						- frente * Main.rand.NextFloat(1f, 8f);

					Dust fumo = Dust.NewDustPerfect(ponto, DustID.Smoke,
						Main.rand.NextVector2Circular(0.6f, 0.6f) - frente * 0.4f, 160,
						new Color(18, 14, 26), Main.rand.NextFloat(0.9f, 1.4f));
					fumo.noGravity = true;

					Dust faisca = Dust.NewDustPerfect(ponto, DustID.Shadowflame,
						Main.rand.NextVector2Circular(1f, 1f) - frente * 0.6f, 150, default, 1.1f);
					faisca.noGravity = true;
				}
			}

			// A FAGULHA. No vanilla estas faíscas são DESENHADAS — são as
			// estrelinhas que o DrawProj_TerraBlade2Shot monta em volta da
			// crescente —, e não poeira. Aqui elas voltam como poeira, arrancada
			// para trás: é o brilho pontual sobre o rastro, sem o qual a esteira
			// vira um borrão só.
			//
			// Ela nasce no FIO — a aresta convexa, que voa À FRENTE — e é
			// arrancada para trás. É esse par (nasce à frente, sai para trás)
			// que desenha o movimento; sorteada no meio da fita, a fagulha
			// pareceria pairar parada ao lado do corte.
			int quantas = 1 + (Main.rand.NextBool(2) ? 1 : 0);

			for (int i = 0; i < quantas; i++) {
				float t = Main.rand.NextFloat(-1f, 1f);

				if (Main.rand.NextFloat() >= 1f - t * t * 0.7f)
					continue;

				Vector2 ponto = Projectile.Center + aoLongo * (t * CrescenteNegra.Comprimento * 0.5f)
					+ frente * Main.rand.NextFloat(0f, CrescenteNegra.Profundidade * 0.5f);

				Dust d = Dust.NewDustPerfect(ponto, DustID.Demonite,
					Main.rand.NextVector2Circular(1.6f, 1.6f)
						- frente * Main.rand.NextFloat(1.5f, 4f),
					110, default, Main.rand.NextFloat(1.1f, 1.6f));
				d.noGravity = true;
			}
		}

		/// <summary>
		/// O cone do 985, copiado: 90 px de comprimento por 45° de abertura, na
		/// direção do voo, multiplicado pela escala (a crescente nasce 1,5× e
		/// encolhe), e só vale com linha de visão limpa. É um CONE e não a
		/// linha fina que este projétil usava antes: o cone é a caixa do
		/// vanilla, e é ele que faz o golpe pegar o que está à frente da
		/// crescente, e não só o que ela atravessa.
		/// </summary>
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float comprimento = 90f * Projectile.scale;

			if (targetHitbox.IntersectsConeFastInaccurate(Projectile.Center, comprimento,
					Projectile.rotation, MathHelper.PiOver4)
				&& Collision.CanHit(Projectile.Center, 0, 0, targetHitbox.Center.ToVector2(), 0, 0))
				return true;

			return false;
		}

		/// <summary>
		/// A pancada na parede. O vanilla também mata o 985 no bloco; o que se
		/// acrescenta é o responso: sem poeira, o corte some do nada no meio da
		/// tela e o jogador não sabe se acertou a pedra ou se o golpe falhou.
		/// </summary>
		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Main.netMode != NetmodeID.Server) {
				Fx.Burst(Projectile.Center, 12f, 6, DustID.Shadowflame, 3f);
				Fx.Burst(Projectile.Center, 8f, 4, DustID.Smoke, 1.5f);
			}

			return true;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D textura = TextureAssets.Projectile[Type].Value;

			// A folha é uma tira vertical: o quadro é uma FAIXA dela, e a origem
			// é o ponto de encolhimento (ver CrescenteNegra.Desenhar), não o canto.
			int lado = textura.Height / CrescenteNegra.Quadros;
			Rectangle quadro = new Rectangle(0, Projectile.frame * lado, textura.Width, lado);

			float fechamento = MathHelper.Clamp(Projectile.timeLeft / 10f, 0f, 1f);

			// PÓS-IMAGEM: as posições antigas do próprio projétil, esmaecendo
			// para trás e encolhendo.
			//
			// A rotação é a mesma de todas as cópias: o rasgo voa em linha reta,
			// então o ângulo não muda de um passo para o outro.
			for (int i = RastroPassos - 1; i >= 1; i--) {
				// O vanilla deixa em Zero os passos que ainda não foram
				// preenchidos; desenhá-los empilharia cópias na origem do mundo.
				if (Projectile.oldPos[i] == Vector2.Zero)
					continue;

				float forca = (1f - i / (float)RastroPassos) * 0.20f * fechamento;
				Vector2 antigo = Projectile.oldPos[i] + Projectile.Size * 0.5f;

				CrescenteNegra.Desenhar(textura, quadro, antigo, Projectile.rotation,
					Projectile.scale * (1f - i * 0.04f), Color.White * forca);
			}

			CrescenteNegra.Desenhar(textura, quadro, Projectile.Center, Projectile.rotation,
				Projectile.scale, Color.White * fechamento);

			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.netMode == NetmodeID.Server)
				return;

			// O corte responde no PONTO DO IMPACTO, não no centro do projétil: o
			// inimigo pode ter sido pego por uma das pontas, e a faísca tem de
			// nascer onde a lâmina encostou.
			Vector2 ponto = target.Center;

			// O impacto é VIOLETA (a energia do abismo) e não branco: a
			// crescente é preta, e um estouro claro no meio dela apagaria a
			// leitura de negro.
			Fx.Burst(ponto, 12f, 6, DustID.Shadowflame, 2.6f);
			Fx.Burst(ponto, 8f, 4, DustID.PurpleCrystalShard, 2.2f);

			// Tremor curto e travado: é reforço do corte, não um evento.
			if (travaTremor <= 0) {
				Fx.Shake(2.2f);
				travaTremor = 14;
			}
		}

		public override void OnKill(int timeLeft) {
			if (Main.netMode == NetmodeID.Server)
				return;

			// O rasgo se fecha: a poeira vem de volta para o centro em vez de
			// explodir para fora. O anel que fecha é o oposto do burst de
			// impacto, e é o que diz "acabou" em vez de "bateu".
			Fx.Ring(Projectile.Center, 24f, 10, DustID.Smoke, -3.5f);
			Fx.Burst(Projectile.Center, 14f, 8, DustID.Shadowflame, 2f);
		}
	}
}
