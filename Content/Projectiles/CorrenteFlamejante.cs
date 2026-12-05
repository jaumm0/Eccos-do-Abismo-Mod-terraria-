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
	/// Corrente Flamejante: o raio que a bola de fogo do Chicote Flamejante (o
	/// Flamelash vanilla, projétil 34) descarrega nos inimigos em volta enquanto
	/// o ataque é controlado.
	///
	/// O raio é AUTOSSUFICIENTE: carrega em ai[] quem ele morde (ai[0]) e de qual
	/// projétil ele sai (ai[2], a identidade da bola), então não conversa nem com
	/// a bola nem com os raios irmãos. Quem monta a descarga inteira é o gatilho
	/// (ver <see cref="Common.Globals.EcosGlobalProjectile"/>), que já tem tudo em
	/// mãos — a bola, os alvos e o índice de cada raio. É a mesma regra de ouro do
	/// Raio Ocular, e aqui ela também deixa o raio imune a qualquer estado que só
	/// exista na máquina que disparou o golpe.
	///
	/// A origem é lida AO VIVO da bola de fogo, e por IDENTIDADE e não por
	/// whoAmI: a bola anda atrás do mouse, e um raio apontado para onde ela estava
	/// dois décimos de segundo atrás sairia pendurado no ar. A identidade é o
	/// único número que designa o mesmo projétil em todas as máquinas — o
	/// SyncProjectile a manda, e a própria vanilla a usa assim para reencontrar um
	/// projétil (a doc de Projectile.identity recomenda exatamente essa busca).
	///
	/// O relógio é o localAI[0] somado ao atraso do raio, e não o timeLeft: o
	/// SyncProjectile não manda timeLeft, então um raio que dependesse dele
	/// viveria tempos diferentes em cada máquina. O timeLeft aqui é só o teto de
	/// SetDefaults, igual em todo raio.
	///
	/// ai[0] = whoAmI do inimigo mordido · ai[1] = índice do raio (0..2) ·
	/// ai[2] = identidade do projétil de origem (a bola de fogo).
	/// </summary>
	public class CorrenteFlamejante : ModProjectile
	{
		/// <summary>Raios por descarga: um para cada inimigo vizinho, no máximo.</summary>
		public const int RaiosPorDescarga = 3;

		/// <summary>Alcance do raio, em pixels: a que distância da bola ele ainda
		/// acha um inimigo para morder.</summary>
		public const float Alcance = 480f;

		/// <summary>Atraso entre um raio e o seguinte, em ticks. É o que faz a
		/// descarga estalar em sequência em vez de acender tudo no mesmo tick.</summary>
		private const int AtrasoRaio = 5;

		/// <summary>Quanto o dano cai a cada raio (0,55 · 0,30 · 0,17).</summary>
		private const float FatorRaio = 0.55f;

		/// <summary>Ticks aceso depois de morder.</summary>
		private const int Duracao = 12;

		/// <summary>Vãos do ziguezague — quanto mais, mais fino o dente do raio.</summary>
		private const int Passos = 5;

		/// <summary>Ticks entre re-sorteios do ziguezague: é a crepitação.</summary>
		private const int Crepitar = 2;

		/// <summary>Poeira do núcleo e do impacto (chama quente).</summary>
		private const int PoeiraQuente = DustID.Torch;

		/// <summary>Poeira das brasas que ficam para trás.</summary>
		private const int PoeiraBrasa = DustID.GoldFlame;

		private readonly Vector2[] pontos = new Vector2[Passos + 1];

		/// <summary>Dano do <paramref name="raio"/>-ésimo raio da descarga
		/// (0 = o primeiro) a partir do dano da bola de fogo.</summary>
		public static int DanoDoRaio(int danoDaBola, int raio) {
			return (int)(danoDaBola * (float)System.Math.Pow(FatorRaio, raio + 1));
		}

		/// <summary>Atraso do raio, em ticks, a partir do índice dele.</summary>
		public static int AtrasoDoRaio(int raio) => raio * AtrasoRaio;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;

			// Nem amigo nem hostil: o raio não fere por toque. O dano dele sai de
			// um golpe direto no alvo escolhido (ver Morder), e uma hitbox que
			// ferisse por contato acertaria tudo o que estivesse entre a bola e o
			// alvo — inclusive o próprio alvo antes da hora.
			Projectile.friendly = false;
			Projectile.hostile = false;

			// A bola de fogo é mágica, então o raio também é: assim ele escala com
			// os mesmos bônus que o jogador já empilhou para o Chicote Flamejante.
			Projectile.DamageType = DamageClass.Magic;

			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;

			// Teto de vida, não a vida real: cada raio se mata quando a sua fatia
			// (atraso + duração) acaba. Fica em SetDefaults porque é o único valor
			// que sai igual em todas as máquinas — o SyncProjectile não manda
			// timeLeft, então mexer nele no spawn dessincronizaria o raio.
			Projectile.timeLeft = AtrasoDoRaio(RaiosPorDescarga - 1) + Duracao;
		}

		/// <summary>Idade em ticks. Contador local, e igual em todo raio porque sai
		/// da mesma sequência desde o spawn — é ele que agenda o bote do raio.</summary>
		private float Idade {
			get => Projectile.localAI[0];
			set => Projectile.localAI[0] = value;
		}

		private int Raio => (int)MathHelper.Clamp(Projectile.ai[1], 0f, RaiosPorDescarga - 1);

		private bool Aceso => Idade > AtrasoDoRaio(Raio);

		/// <summary>Inimigo que o raio morde, ou null se ele já não está de pé.</summary>
		private NPC Alvo => Vivo((int)Projectile.ai[0]);

		private static NPC Vivo(int quem) {
			if (quem < 0 || quem >= Main.maxNPCs)
				return null;
			NPC n = Main.npc[quem];
			return n.active && n.life > 0 ? n : null;
		}

		/// <summary>A bola de fogo de onde o raio sai, achada pela identidade.</summary>
		private static Projectile AcharFonte(int identidade) {
			if (identidade <= 0)
				return null;

			for (int i = 0; i < Main.maxProjectiles; i++) {
				Projectile p = Main.projectile[i];
				if (p.active && p.identity == identidade)
					return p;
			}
			return null;
		}

		/// <summary>Ponta de partida: a bola de fogo, lida ao vivo. Se ela já
		/// morreu, cai para a posição de nascimento do raio — melhor um raio
		/// pendurado no último lugar onde a bola esteve do que um raio que some no
		/// meio da descarga.</summary>
		private Vector2 Origem {
			get {
				Projectile fonte = AcharFonte((int)Projectile.ai[2]);
				return fonte?.Center ?? Projectile.Center;
			}
		}

		/// <summary>Ponta de chegada: o inimigo mordido.</summary>
		private Vector2 Ponta => Alvo?.Center ?? Projectile.Center;

		public override void AI() {
			Idade++;

			if (Alvo == null) {
				// O alvo morreu antes de o raio chegar: esse raio da descarga se
				// perde e se desfaz sem morder ninguém.
				Projectile.Kill();
				return;
			}

			if (!Aceso) {
				Esperar();
				return;
			}

			if (Idade == AtrasoDoRaio(Raio) + 1f)
				Morder();

			Cintilar();

			if (Idade >= AtrasoDoRaio(Raio) + Duracao)
				Projectile.Kill();
		}

		/// <summary>Brasa na bola de fogo enquanto o raio ainda não é a vez dele:
		/// avisa que a descarga continua vindo, em vez de o raio brotar do nada
		/// alguns ticks depois. Como a bola está sempre em movimento, essa brasa
		/// é o que amarra visualmente o raio à origem.</summary>
		private void Esperar() {
			if (Main.netMode == NetmodeID.Server)
				return;

			if (!Main.rand.NextBool(2))
				return;

			Dust d = Dust.NewDustPerfect(Origem + Main.rand.NextVector2Circular(9f, 9f),
				PoeiraBrasa, Main.rand.NextVector2Circular(1.2f, 1.2f), 120, default, 0.9f);
			d.noGravity = true;
		}

		/// <summary>
		/// O bote: o dano e o estalo.
		///
		/// Só quem é dono do raio morde. O golpe direto manda pacote em
		/// multiplayer, então deixar cada máquina morder feriria o alvo uma vez
		/// por jogador conectado. O dono é o dono da bola, que é justamente quem
		/// tem o crédito do abate.
		/// </summary>
		private void Morder() {
			NPC alvo = Alvo;
			if (alvo != null && Projectile.owner == Main.myPlayer) {
				// O crítico não se propaga: quem rola é a bola, e o raio é um
				// bônus fixo em cima dela.
				alvo.SimpleStrikeNPC(Projectile.damage, alvo.Center.X < Projectile.Center.X ? 1 : -1,
					crit: false, knockBack: 0f, damageType: DamageClass.Magic);
			}

			if (Main.netMode == NetmodeID.Server)
				return;

			Vector2 ponta = Ponta;

			SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap with {
				Volume = 0.38f,
				Pitch = 0.15f + Raio * 0.18f, // sobe a cada raio: a descarga "escalando"
				MaxInstances = 6
			}, ponta);

			Fx.Burst(ponta, 14f, 10, PoeiraQuente, 5f);
			Fx.Ring(ponta, 26f, 9, PoeiraBrasa, 2.8f);
			Lighting.AddLight(ponta, 1.05f, 0.62f, 0.18f);
		}

		/// <summary>Faíscas e luz enquanto o raio está aceso.</summary>
		private void Cintilar() {
			if (Main.netMode == NetmodeID.Server)
				return;

			Vector2 de = Origem;
			Vector2 ponta = Ponta;
			Lighting.AddLight(Vector2.Lerp(de, ponta, 0.5f), 0.62f, 0.36f, 0.11f);

			if (!Main.rand.NextBool(2))
				return;

			// Faísca no meio do vão: o raio solta brasa por onde passa.
			Vector2 meio = Vector2.Lerp(de, ponta, Main.rand.NextFloat(0.25f, 0.75f));
			Dust d = Dust.NewDustPerfect(meio + Main.rand.NextVector2Circular(8f, 8f),
				PoeiraBrasa, Main.rand.NextVector2Circular(1.6f, 1.6f), 120, default, 1.05f);
			d.noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor) {
			if (!Aceso || Alvo == null)
				return false;

			Vector2 de = Origem;
			Vector2 ponta = Ponta;
			Trassar(de, ponta);

			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 centroTex = tex.Size() * 0.5f;

			// O raio ESTALA: aparece e some em poucos ticks, sem crescer. A cauda é
			// longa (6 ticks) de propósito: o raio morre no tick em que a conta
			// zeraria, e esse tick não é desenhado — então a cauda curta deixaria o
			// último quadro visível ainda bem aceso, com um pipoco ao sumir.
			float vida = Idade - AtrasoDoRaio(Raio);
			float acendendo = System.Math.Min(vida / 2f, 1f);
			float apagando = System.Math.Min((AtrasoDoRaio(Raio) + Duracao - Idade) / 6f, 1f);
			float alpha = 0.95f * acendendo * apagando;

			// Crepitação: a grossura alterna a cada re-sorteio do ziguezague, e é
			// isso que faz o traço parecer eletricidade e não um cano aceso.
			bool pulso = (int)(Idade / Crepitar) % 2 == 0;
			float grossura = (25f - Raio * 5.5f) * (pulso ? 1f : 1.22f) * acendendo;

			Color corpo = new Color(255, 176, 78) * (alpha * 0.9f);
			Color miolo = new Color(255, 246, 226) * alpha;

			// Cada vão é esticado meio fio além das pontas: dois segmentos girados
			// deixam uma falha escura no lado de fora da curva, e a sobra cobre a
			// junta (o preview do script da textura remonta o ziguezague justamente
			// para conferir isso).
			float sobra = grossura;
			for (int i = 0; i < Passos; i++) {
				Vector2 a = pontos[i] - Main.screenPosition;
				Vector2 b = pontos[i + 1] - Main.screenPosition;

				Vector2 eixo = b - a;
				float comp = eixo.Length() + sobra;
				if (comp <= 1f)
					continue;

				float rot = eixo.ToRotation();
				Vector2 escala = new Vector2(comp / tex.Width, grossura / tex.Height);
				Vector2 meio = (a + b) * 0.5f;

				Main.spriteBatch.Draw(tex, meio, null, corpo, rot, centroTex, escala, SpriteEffects.None, 0f);
				Main.spriteBatch.Draw(tex, meio, null, miolo, rot, centroTex,
					new Vector2(escala.X, escala.Y * 0.42f), SpriteEffects.None, 0f);
			}

			return false;
		}

		/// <summary>
		/// Traça o ziguezague entre as duas pontas.
		///
		/// O sorteio sai de um hash do índice do vão e do tique de crepitação, e
		/// não de Main.rand: o desenho é cliente, mas dois jogadores vendo o mesmo
		/// raio com ziguezagues diferentes veriam dois ataques diferentes. A
		/// semente vem só de ai[] (que é sincronizado) pelo mesmo motivo.
		/// </summary>
		private void Trassar(Vector2 de, Vector2 ponta) {
			Vector2 eixo = ponta - de;
			float comprimento = eixo.Length();
			Vector2 perpendicular = eixo.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);

			int semente = (int)(Projectile.ai[0] * 31f) + (int)(Projectile.ai[2] * 977f) + Raio * 7;
			int tique = (int)(Idade / Crepitar);

			for (int i = 0; i <= Passos; i++) {
				float t = i / (float)Passos;
				Vector2 ponto = de + eixo * t;

				if (i != 0 && i != Passos) {
					// Deslocamento nulo nas pontas: o raio tem de começar e
					// terminar exatamente na bola e no inimigo, e não ao lado deles.
					float amplitude = comprimento * 0.055f * (float)System.Math.Sin(t * System.Math.PI);
					ponto += perpendicular * amplitude * Ruido(semente + i * 977 + tique * 13);
				}

				pontos[i] = ponto;
			}
		}

		/// <summary>Ruído determinístico em -1..1 a partir de um inteiro (hash
		/// xorshift: barato, sem estado e igual em qualquer máquina).</summary>
		private static float Ruido(int semente) {
			uint h = (uint)semente * 2654435761u;
			h ^= h >> 13;
			h *= 2246822519u;
			h ^= h >> 17;
			return (h & 0xFFFFu) / 32767.5f - 1f;
		}
	}
}
