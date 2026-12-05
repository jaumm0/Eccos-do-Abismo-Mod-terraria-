using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
	/// <summary>
	/// O ARCO DO GIRO — o rastro da própria espada, o segundo projétil que o
	/// golpe da Lâmina da Terra cria (o 984 do jogo), aqui em NEGRO.
	///
	/// Ele não voa: fica PRESO ao peito do jogador, avançando no máximo 77 px à
	/// frente, e GIRA — é o giro dele que desenha o arco do corte em volta de
	/// quem ataca. Quem corta o que ficou perto é ele: o cone de ferimento tem
	/// 94 px, e é a razão de o item da katana ficar com <c>noMelee</c> (a caixa
	/// do item não pode ferir junto, ou o golpe bateria duas vezes).
	///
	/// Todos os números são do ramo do 984 de <c>AI_191_TrueNightsEdge</c>, e
	/// estão copiados um a um: a vida (<c>ai[1] + 65</c> = 83 tiques, muito
	/// depois de o desenho sumir — os últimos 65 tiques são só a poeira que
	/// fica no ar), o giro (<c>2π × (4 + Opacity×4)/90</c> por tique, que
	/// acelera conforme o arco abre), a escala (1,12× encolhendo até 1×) e a
	/// poeira presa a 84 px do centro.
	///
	/// O desenho é o do vanilla — a mesma máscara em várias cópias giradas, ver
	/// <see cref="CrescenteNegra.Desenhar"/> —, com a paleta negra do mod no
	/// lugar do azul/verde/lima. As estrelinhas que o vanilla monta em volta
	/// (<c>DrawPrettyStarSparkle</c>, que é privado do <c>Main</c> e não dá
	/// para chamar daqui) voltam como POEIRA, no <see cref="AI"/>.
	///
	/// A textura é a mesma do <see cref="RasgoNegro"/> de propósito: as duas
	/// são a MESMA crescente do jogo, e manter um PNG só garante que as duas
	/// nunca saiam de sincronia se a máscara for refeita.
	/// </summary>
	public class ArcoDoRasgo : ModProjectile
	{
		public override string Texture => "EcosDoAbismo/Content/Projectiles/RasgoNegro";

		/// <summary>O <c>ai[1]</c> de reserva — o <c>itemAnimationMax</c> de uma katana.</summary>
		private const float DuracaoPadrao = 18f;

		/// <summary>A cauda depois do golpe: <c>ai[1] + 65</c> é quando o vanilla mata o 984.</summary>
		private const float CaudaDeVida = 65f;

		/// <summary>Quanto o arco avança do peito até o fim da vida (77 px, vanilla).</summary>
		private const float AvancoMaximo = 77f;

		/// <summary>Raio em que a poeira nasce do centro do arco (84 px, vanilla).</summary>
		private const float RaioDaPoeira = 84f;

		/// <summary>
		/// O som do golpe. É o MESMO do vanilla (o <c>Item60</c> do 984, com o
		/// volume 0,65 que ele usa): o que o jogador ouvia na Lâmina da Terra —
		/// e na katana antes desta mudança — continua sendo o som do corte.
		/// Quem NÃO toca som é a crescente: o vanilla também só toca no arco.
		/// </summary>
		private static readonly SoundStyle SomDoGolpe =
			SoundID.Item60 with { Volume = 0.65f };

		/// <summary>O som já tocou? Ver <see cref="SetDefaults"/>.</summary>
		private bool tocou;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = CrescenteNegra.Quadros;
		}

		public override void SetDefaults() {
			// A caixa é 16x16, como no vanilla. Ela NÃO é o que fere — quem mede
			// o corte é o cone de 94 px do Colliding (o mesmo do aiStyle 190).
			Projectile.width = 16;
			Projectile.height = 16;

			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Melee;

			// Retrato do 984: fere 3 inimigos e o dano passa pelo cooldown de
			// corpo a corpo do dono — é ele que impede o arco e a crescente de
			// ferirem o MESMO inimigo no mesmo golpe.
			Projectile.penetrate = 3;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.usesOwnerMeleeHitCD = true;
			Projectile.stopsDealingDamageAfterPenetrateHits = true;

			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.ownerHitCheck = true;
			Projectile.ownerHitCheckDistance = 300f;

			// O AI mata pelo relógio dele; isto é só a rede de segurança.
			Projectile.timeLeft = 200;

			// A instância é RECICLADA entre spawns: sem este reset o segundo
			// golpe da partida nasceria mudo.
			tocou = false;
		}

		/// <summary>
		/// Interpolação linear com trava — o <c>Utils.Remap</c> do vanilla, escrito
		/// à mão para não depender de um utilitário que pode não estar exposto.
		/// </summary>
		private static float Remap(float valor, float de, float ate, float de2, float ate2) {
			if (ate == de)
				return de2;

			return MathHelper.Lerp(de2, ate2, MathHelper.Clamp((valor - de) / (ate - de), 0f, 1f));
		}

		public override void AI() {
			float duracao = Projectile.ai[1] > 0f ? Projectile.ai[1] : DuracaoPadrao;
			float fim = duracao + CaudaDeVida;
			float lado = Projectile.ai[0] >= 0f ? 1f : -1f;

			Projectile.localAI[0] += 1f;
			float t = Projectile.localAI[0];

			// A OPACIDADE abre e fecha sozinha: aparece nos primeiros tiques do
			// golpe e some no fim da cauda. É ela que apaga o rastro no ar.
			Projectile.Opacity = Remap(t, 0f, duracao, 0f, 1f)
				* Remap(t, duracao + 50f, fim, 1f, 0f);

			if (t >= fim) {
				Projectile.Kill();
				return;
			}

			Player player = Main.player[Projectile.owner];

			// O ARCO NÃO VOA: ele é reposicionado no peito do dono a cada tique
			// (o RotatedRelativePoint segue a rotação do corpo), e o "avanço" é
			// só um empurrãozinho de até 77 px na direção do golpe. A posição
			// do projétil é do dono, não do projétil.
			float avanco = Remap(t, duracao * 0.4f, fim, 0f, 1f);

			Projectile.direction = Projectile.spriteDirection = (int)lado;
			Projectile.Center = player.RotatedRelativePoint(player.MountedCenter)
				- Projectile.velocity + Projectile.velocity * avanco * avanco * AvancoMaximo;

			// O GIRO: acelera conforme o arco abre (o +4 no meio da conta é o
			// mínimo, e a Opacity soma até mais 4). É este giro que desenha a
			// varredura — parado, o arco seria só uma crescente pendurada.
			Projectile.rotation += lado * MathHelper.TwoPi * (4f + Projectile.Opacity * 4f) / 90f;

			// A escala começa um pouco maior e assenta em 1× (o vanilla usa
			// 1,12). Como o cone de ferimento multiplica pela escala, o golpe
			// abre largo e afina no fim.
			Projectile.scale = Remap(t, duracao + 2f, fim, 1.12f, 1f)
				* (Projectile.ai[2] > 0f ? Projectile.ai[2] : 1f);

			if (Main.netMode == NetmodeID.Server)
				return;

			if (!tocou) {
				tocou = true;
				SoundEngine.PlaySound(SomDoGolpe, Projectile.Center);
			}

			// A LUZ é violeta e fraca, no lugar do azul-esverdeado (15, 84, 125)
			// do vanilla: o corte é negro, e luz verde no chão negaria isso.
			Lighting.AddLight(Projectile.Center,
				CrescenteNegra.Luz.ToVector3() * (0.15f + 0.45f * Projectile.Opacity));

			// A POEIRA nasce na BORDA do arco, num ponto sorteado ao longo do
			// giro (o vanilla sorteia um ângulo em ±0,7 × 90° a partir da
			// rotação) — é isso que faz o rastro acompanhar a varredura em vez
			// de ficar parado no centro.
			float angulo = Projectile.rotation
				+ Main.rand.NextFloat(-1f, 1f) * MathHelper.PiOver2 * 0.7f;
			Vector2 ponto = Projectile.Center + angulo.ToRotationVector2() * RaioDaPoeira * Projectile.scale;

			// A fagulha rara e sem luz: no vanilla é a poeira 14 (que é a
			// Demonite — a mesma que o resto do mod usa como energia do Vazio).
			if (Main.rand.NextBool(5)) {
				Dust fagulha = Dust.NewDustPerfect(ponto, DustID.Demonite, null, 150, default, 1.4f);
				fagulha.noLight = true;
			}

			// A chama que corre pela borda. O vanilla alterna entre a poeira 75
			// (CursedTorch, a chama VERDE) e a 27; aqui a verde sai e entram a
			// Shadowflame (a chama escura do mod) e o caco de cristal violeta.
			float comprimento = Projectile.velocity.Length();
			Vector2 rumo = comprimento > 0.01f ? Projectile.velocity / comprimento : Vector2.UnitX;

			for (int i = 0; i < 3f * Projectile.Opacity; i++) {
				Dust d = Dust.NewDustPerfect(ponto,
					Main.rand.NextFloat() < Projectile.Opacity ? DustID.Shadowflame : DustID.PurpleCrystalShard,
					Projectile.velocity * 0.2f + rumo * 3f, 100, default, 1.4f);
				d.noGravity = true;
			}
		}

		/// <summary>
		/// O cone do aiStyle 190 (o mesmo do 984): 94 px de comprimento por 45°
		/// de abertura, girado junto com o arco (<c>2π/25 × lado</c> por tique,
		/// a conta do vanilla). É ELE que faz o giro ferir em volta do
		/// jogador — a caixa de 16 px não alcançaria nada.
		/// </summary>
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float lado = Projectile.ai[0] >= 0f ? 1f : -1f;
			float giro = MathHelper.TwoPi / 25f * lado;

			if (targetHitbox.IntersectsConeFastInaccurate(Projectile.Center, 94f * Projectile.scale,
					Projectile.rotation + giro, MathHelper.PiOver4))
				return true;

			return false;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D textura = TextureAssets.Projectile[Type].Value;

			// A folha é uma tira vertical de 4 quadros: o 0 é a crescente cheia
			// e o 3 é o arco fino. O vanilla desenha os DOIS na mesma passada
			// (o cheio por fora, o fino como linha de dentro), e é o que se faz
			// aqui.
			int lado = textura.Height / CrescenteNegra.Quadros;
			Rectangle cheio = new Rectangle(0, 0, textura.Width, lado);
			Rectangle fino = new Rectangle(0, 3 * lado, textura.Width, lado);

			float duracao = Projectile.ai[1] > 0f ? Projectile.ai[1] : DuracaoPadrao;
			float prog = Projectile.localAI[0] / duracao;
			float lado0 = Projectile.ai[0] >= 0f ? 1f : -1f;

			// O brilho do desenho é uma CAMPÂNULA no tempo do golpe: acende
			// até 60% da duração e apaga daí em diante (a mesma conta do
			// vanilla). Depois disso o arco continua vivo, mas invisível — só
			// soltando poeira.
			float brilho = Remap(prog, 0f, 0.6f, 0f, 1f) * Remap(prog, 0.6f, 1f, 1f, 0f);

			float escala = Projectile.scale * 1.1f;
			Vector2 onde = Projectile.Center;

			// O LEQUE: as cópias giradas que dão a leitura de movimento. No
			// vanilla são o azul (bem aberto, no começo do golpe), um par de
			// cópias quase no mesmo ângulo e o fino três vezes. Os ângulos são
			// os dele, um a um.
			float abertura = lado0 * MathHelper.PiOver4 * (1f - prog);

			CrescenteNegra.Desenhar(textura, cheio, onde, Projectile.rotation - abertura,
				escala * 0.95f, Color.White * brilho * Projectile.Opacity);

			CrescenteNegra.Desenhar(textura, cheio, onde, Projectile.rotation + lado0 * 0.01f,
				escala, Color.White * brilho * Projectile.Opacity * 0.6f);

			CrescenteNegra.Desenhar(textura, cheio, onde, Projectile.rotation,
				escala * 0.975f, Color.White * brilho * Projectile.Opacity * 0.5f);

			CrescenteNegra.Desenhar(textura, fino, onde, Projectile.rotation + lado0 * 0.01f,
				escala, Color.White * 0.6f * brilho);

			CrescenteNegra.Desenhar(textura, fino, onde, Projectile.rotation - lado0 * 0.05f,
				escala * 0.8f, Color.White * 0.5f * brilho);

			CrescenteNegra.Desenhar(textura, fino, onde, Projectile.rotation - lado0 * 0.1f,
				escala * 0.6f, Color.White * 0.4f * brilho);

			return false;
		}
	}
}
