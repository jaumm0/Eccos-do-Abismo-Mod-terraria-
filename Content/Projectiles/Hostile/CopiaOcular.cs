using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.GlobalNPCs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Hostile
{
	/// <summary>
	/// Cópia Ocular: um sósia do Olho de Cthulhu. Não é um NPC de verdade — é
	/// um projétil inofensivo que desenha a MESMA textura, o MESMO quadro e a
	/// MESMA pose do original, para o jogador ter de descobrir qual dos três é
	/// o real.
	///
	/// Só o verdadeiro toma dano: a cópia não tem hitbox hostil nem amigável,
	/// então ataques passam direto por ela sem ferir nada, e encostar nela não
	/// machuca. É ESSA a pista — quem bate vê o número de dano (e a barra de vida
	/// do chefe) cair em um só dos três.
	///
	/// Acertar o original NÃO desfaz as cópias. O primeiro rascunho desmanchava
	/// todas no primeiro dano no dono (a vida do NPC é sincronizada, então
	/// desfaziam juntas) — era entregar de graça: um acerto e a ilusão acabava.
	/// Agora cada uma vive os seus 15 s e só some sozinha, ou junto com o dono.
	///
	/// Elas também investem: fora da investida a cópia é mola frouxa e fica para
	/// trás; quando o dono entra no sub-estado de investida ela entra em formação
	/// e atravessa a arena junto — os três olhos passam voando.
	///
	/// ai[0] = whoAmI do Olho · ai[1] = lado (-1 / +1).
	/// </summary>
	public class CopiaOcular : ModProjectile
	{
		public const int TempoDeVida = 900;   // 15 s

		/// <summary>Raio base da órbita. Cada cópia puxa o dela a partir da
		/// semente (0,82x a 1,34x deste valor).</summary>
		public const float RaioOrbita = 168f;

		/// <summary>Quanto a órbita é enviesada para cima: o olho paira no ar,
		/// então uma cópia logo abaixo dele fica estranha.</summary>
		public const float AlturaOrbita = 78f;

		/// <summary>Deriva angular da órbita (rad/tick), em sentidos OPOSTOS
		/// para as duas cópias. É o que impede a formação de ser um par
		/// espelhado fixo — ver <see cref="Ancora"/>.</summary>
		public const float DerivaOrbita = 0.006f;

		/// <summary>A textura é a do próprio Olho de Cthulhu vanilla.</summary>
		public override string Texture => "Terraria/Images/NPC_" + NPCID.EyeofCthulhu;

		// Sem estado aqui de propósito: a cópia não observa mais a vida do dono
		// (o desmanche no primeiro dano no original entregava a ilusão).

		/// <summary>
		/// Ponto de órbita de uma cópia a partir da semente dela.
		///
		/// É PÚBLICO porque o nascimento (na GlobalNPC) tem de cair exatamente
		/// aqui: se a cópia nascesse no olho e escorregasse até a órbita, o
		/// próprio trajeto entregaria qual dos três é o verdadeiro.
		///
		/// O ângulo sai da semente, e cada cópia deriva em sentido oposto à
		/// outra, então a formação gira devagar em volta do olho. Sem isso o par
		/// ficava sempre no mesmo ±168 no horizontal, os dois na mesma altura, e
		/// o verdadeiro era SEMPRE o do meio — uma pista muito mais óbvia do que
		/// qualquer atraso de movimento que a cópia pudesse ter.
		///
		/// O tique vem de timeLeft, não de Main.GameUpdateCount: os dois
		/// relógios não são o mesmo em servidor e cliente, e a órbita precisa dar
		/// a mesma volta nas duas pontas (a posição do projétil é sincronizada,
		/// então uma âncora diferente por máquina viraria tremida).
		/// </summary>
		public static Vector2 Ancora(NPC dono, float lado, float semente, float tique) {
			float angulo = semente * MathHelper.TwoPi + tique * DerivaOrbita * lado;
			float raio = RaioOrbita * (0.82f + semente * 0.52f);

			Vector2 desloc = angulo.ToRotationVector2() * raio;
			desloc.Y -= AlturaOrbita * 0.45f;
			desloc.Y += (float)System.Math.Sin(tique * 0.021f + semente * 9.4f) * 20f;
			return dono.Center + desloc;
		}

		public override void SetDefaults() {
			Projectile.width = 100;
			Projectile.height = 110;

			// Inofensiva de propósito: o perigo é a confusão, não o contato.
			Projectile.hostile = false;
			Projectile.friendly = false;
			Projectile.damage = 0;

			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = TempoDeVida;
			Projectile.netImportant = true;
			Projectile.ignoreWater = true;
		}

		public override void AI() {
			NPC dono = Main.npc[(int)Projectile.ai[0]];
			if (!dono.active || dono.type != NPCID.EyeofCthulhu || dono.life <= 0) {
				Projectile.Kill();
				return;
			}

			float lado = Projectile.ai[1] >= 0f ? 1f : -1f;

			// ai[2] = semente sorteada no nascimento (ver Ancora). ai[2] É um dos
			// campos que o SyncProjectile manda, então é a mesma nas duas pontas.
			float semente = Projectile.ai[2];

			// Se o Olho se esconde (Piscada), a cópia apaga junto: segui-lo até o
			// ponto do teleporte entregaria qual dos três é o verdadeiro.
			if (dono.GetGlobalNPC<OlhoDeCthulhuGlobalNPC>().Escondido) {
				Projectile.velocity *= 0.84f;
				if (Projectile.alpha < 200)
					Projectile.alpha += 12;
			} else {
				if (Projectile.alpha > 0)
					Projectile.alpha -= 14;

				Vector2 ancora = Ancora(dono, lado, semente, TempoDeVida - Projectile.timeLeft);

				// Investida do dono: ai[1] 2 é a rampa (as duas fases) e ai[1] 4 é a
				// preditiva do Expert — os sub-estados em que a vanilla crava a
				// velocidade e o olho atravessa a arena.
				bool investindo = dono.ai[1] == 2f || dono.ai[1] == 4f;

				// No pairar a cópia é uma mola frouxa e herda metade da velocidade:
				// segue atrás. Na investida ela entra em formação — herda quase toda
				// a velocidade e endurece a mola — para os três olhos investirem
				// juntos em vez de a cópia ficar comendo poeira lá atrás.
				float heranca = investindo ? 0.92f : 0.5f;
				float mola = investindo ? 0.11f : 0.085f;
				float suavidade = investindo ? 0.55f : 0.3f;

				Vector2 desejado = (ancora - Projectile.Center) * mola + dono.velocity * heranca;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desejado, suavidade);
			}

			// Mesma pose do original (a rotação do Olho é local de cada máquina,
			// mas sai da mesma IA, então coincide).
			Projectile.rotation = dono.rotation;
			Projectile.spriteDirection = dono.spriteDirection;

			Lighting.AddLight(Projectile.Center, 0.26f, 0.1f, 0.34f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			NPC dono = Main.npc[(int)Projectile.ai[0]];

			// O quadro certo é o que o dono está usando: além de sair de graça, é
			// o que faz a cópia ficar idêntica nas duas fases do Olho.
			Rectangle quadro = new Rectangle(0, 0, tex.Width, tex.Height);
			if (dono.active && dono.frame.Width > 0 && dono.frame.Height > 0 && dono.frame.Bottom <= tex.Height)
				quadro = dono.frame;

			Color cor = lightColor * ((255 - Projectile.alpha) / 255f);
			Vector2 origem = quadro.Size() * 0.5f;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			Main.spriteBatch.Draw(tex, pos, quadro, cor, Projectile.rotation, origem, 1f,
				Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);

			return false;
		}

		public override void OnKill(int timeLeft) {
			if (Main.netMode == NetmodeID.Server)
				return;

			// Desmanche: a ilusão estoura em pó psiônico.
			Fx.Burst(Projectile.Center, Projectile.width * 0.5f, 22, DustID.Shadowflame, 5.5f);
			Fx.Ring(Projectile.Center, 96f, 16, DustID.PurpleCrystalShard, 3.2f);
			SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.55f, Pitch = 0.35f }, Projectile.Center);
		}
	}
}
