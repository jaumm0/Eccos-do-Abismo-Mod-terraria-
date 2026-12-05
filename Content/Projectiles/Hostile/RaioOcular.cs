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
	/// Raio Ocular: o laser que sai da pupila do Olho de Cthulhu. Uma única
	/// entidade cobre o ciclo inteiro — a carga (a pupila acende, ainda
	/// inofensiva) e o disparo (feixe varrendo o campo).
	///
	/// A carga é um PRÉ-AVISO de verdade: durante ela o caminho do feixe inteiro
	/// fica desenhado apagado no ar, pulsando e seguindo o alvo, e o som de carga
	/// avisa mesmo quem não está olhando para o Olho. Só no fim a mira trava —
	/// a carga toda é o tempo que o jogador tem para sair da linha.
	///
	/// O laser é vermelho (o Olho sangra luz), não roxo: a cor mora na textura,
	/// e a poeira e a luz seguem a mesma paleta.
	///
	/// O feixe é AUTOSSUFICIENTE: ele mesmo trava a mira no fim da carga e faz
	/// a varredura a partir dela. Nada aqui depende do estado da GlobalNPC do
	/// Olho, que é local de cada máquina — se dependesse, num cliente que não
	/// tivesse iniciado o golpe o feixe morreria sozinho e o laser ficaria
	/// invisível justamente para quem está levando o dano. A olho do dono
	/// (npc.rotation) só espelha a mesma conta, para a pupila mirar junto.
	///
	/// ai[0] = whoAmI do Olho · localAI[0] = contador da carga · localAI[1] =
	/// mira travada no fim da carga. Tudo local, e igual em todas as máquinas
	/// porque sai da mesma sequência de ticks desde o spawn.
	/// </summary>
	public class RaioOcular : ModProjectile
	{
		/// <summary>Ticks de carga antes de o feixe acender (compartilhado com a GlobalNPC).
		/// É o pré-aviso: durante ele o caminho do feixe fica desenhado no ar, seguindo
		/// o alvo, e só no último tick a mira trava. É esse tempo que o jogador tem
		/// para sair da linha — sem ele o raio era indefensável.</summary>
		public const int Carga = 46;

		/// <summary>Ticks de feixe ativo (compartilhado com a GlobalNPC).
		/// Carga + Duracao precisa caber na janela de pairar do Olho: o golpe só
		/// larga com ai[2] &lt;= 90 e a vanilla vira investida em 200, então o par
		/// tem de ficar bem abaixo de 110.</summary>
		public const int Duracao = 56;

		/// <summary>Varredura total do feixe, em radianos (~109°) — obriga a correr.</summary>
		public const float Varredura = 1.9f;

		private const float Alcance = 2400f;
		private const float Largura = 46f;

		/// <summary>Vermelho do pré-aviso: o caminho do feixe, ainda inofensivo.</summary>
		private static readonly Color CorAviso = new Color(255, 116, 96);

		/// <summary>Poeira vermelha do feixe — chama vermelha, não cristal roxo.</summary>
		private const int PoeiraFeixe = DustID.RedTorch;

		/// <summary>Poeira da carga — lascas vermelhas sugadas para dentro da pupila.</summary>
		private const int PoeiraCarga = DustID.GemRuby;

		/// <summary>Ângulo do feixe num progresso 0..1 (0 = recém-aceso).</summary>
		public static float Angulo(float mira, float progresso) {
			return mira + Varredura * MathHelper.Clamp(progresso, 0f, 1f);
		}

		/// <summary>Direção do jogador mais próximo — usada na carga e na mira.</summary>
		public static float AnguloParaOJogador(NPC dono) {
			if (dono.target >= 0 && dono.target < Main.maxPlayers) {
				Player direto = Main.player[dono.target];
				if (direto.active && !direto.dead)
					return (direto.Center - dono.Center).ToRotation();
			}

			float melhor = float.MaxValue;
			Player alvo = null;
			for (int i = 0; i < Main.maxPlayers; i++) {
				Player p = Main.player[i];
				if (!p.active || p.dead)
					continue;
				float dist = p.DistanceSQ(dono.Center);
				if (dist < melhor) {
					melhor = dist;
					alvo = p;
				}
			}

			return alvo == null ? dono.rotation : (alvo.Center - dono.Center).ToRotation();
		}

		/// <summary>
		/// Apaga o feixe em curso de um Olho (interrupção do golpe pelo GlobalNPC:
		/// alvo morto, amanhecer, transformação). Só faz sentido no servidor — é
		/// quem manda a morte do projétil para os clientes; nos demais a morte
		/// local seria desfeita pelo próximo sync.
		/// </summary>
		public static void Apagar(int donoWhoAmI) {
			for (int i = 0; i < Main.maxProjectiles; i++) {
				Projectile p = Main.projectile[i];
				if (p.active && p.type == ModContent.ProjectileType<RaioOcular>() && (int)p.ai[0] == donoWhoAmI)
					p.Kill();
			}
		}

		private float Contador {
			get => Projectile.localAI[0];
			set => Projectile.localAI[0] = value;
		}

		/// <summary>Mira travada no instante em que o feixe acendeu.</summary>
		private float Mira {
			get => Projectile.localAI[1];
			set => Projectile.localAI[1] = value;
		}

		private bool Aceso => Contador > Carga;

		private float AnguloAtual {
			get {
				if (!Aceso)
					return Mira;
				return Angulo(Mira, (Contador - (Carga + 1f)) / Duracao);
			}
		}

		private Vector2 Direcao => AnguloAtual.ToRotationVector2();

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;

			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Carga + Duracao;
			Projectile.netImportant = true;
			Projectile.ignoreWater = true;
			Projectile.light = 0.55f;
		}

		public override void AI() {
			NPC dono = Main.npc[(int)Projectile.ai[0]];
			if (!dono.active || dono.type != NPCID.EyeofCthulhu || dono.life <= 0) {
				Projectile.Kill();
				return;
			}

			Contador++;

			if (Contador == 1f) {
				// Abre o pré-aviso: som de carga, para o jogador levantar a cabeça
				// mesmo sem estar olhando para o Olho.
				SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.7f, Pitch = -0.5f }, Projectile.Center);
			}

			if (Contador == Carga + 1f) {
				// Acendeu: a mira congela no jogador AGORA — a carga inteira foi o
				// telegrafo, então quem parou no lugar leva.
				Mira = AnguloParaOJogador(dono);
				Acender();
			}

			Projectile.rotation = AnguloAtual + MathHelper.PiOver2;
			Projectile.Center = dono.Center + Direcao * 30f;
			Projectile.velocity = Vector2.Zero;

			// O dano só existe depois da carga — e é decidido localmente em cada
			// máquina, porque é o cliente que fere o próprio jogador.
			Projectile.hostile = Aceso;

			if (!Aceso) {
				CargaDaPupila();
				return;
			}

			Disparo();
		}

		private void Acender() {
			SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.8f, Pitch = -0.7f }, Projectile.Center);

			if (Main.netMode == NetmodeID.Server)
				return;

			for (int i = 0; i < 16; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, PoeiraFeixe,
					Main.rand.NextVector2Circular(7f, 7f), 110, default, 1.5f);
				d.noGravity = true;
			}
		}

		private void CargaDaPupila() {
			// A pupila vai ficando mais quente a cada tick; a direção acompanha o
			// alvo, para o jogador ver de onde o raio vai sair.
			Mira = AnguloParaOJogador(Main.npc[(int)Projectile.ai[0]]);

			// A luz vermelha acende junto com o aviso — quem está olhando para o
			// chão vê o cenário ficando vermelho antes de o feixe sair.
			float brilho = Contador / (float)Carga;
			Lighting.AddLight(Projectile.Center, 0.32f + brilho * 0.55f, 0.08f + brilho * 0.10f, 0.06f + brilho * 0.08f);

			if (Main.netMode == NetmodeID.Server)
				return;

			// Poeira caindo para dentro da pupila, como se o laser sugasse o ar.
			if (Main.rand.NextBool(2)) {
				Vector2 borda = Projectile.Center + Main.rand.NextVector2CircularEdge(110f, 110f);
				Dust d = Dust.NewDustPerfect(borda, PoeiraCarga,
					(Projectile.Center - borda) * 0.055f, 120, default, 1.15f);
				d.noGravity = true;
			}
		}

		private void Disparo() {
			Vector2 direcao = Direcao;
			Lighting.AddLight(Projectile.Center + direcao * 260f, 0.85f, 0.20f, 0.13f);

			if (Main.netMode == NetmodeID.Server)
				return;

			// Faíscas soltas ao longo do feixe.
			if (Main.rand.NextBool(2)) {
				float aoLongo = Main.rand.NextFloat(80f, Alcance * 0.85f);
				Vector2 ponto = Projectile.Center + direcao * aoLongo;
				Dust d = Dust.NewDustPerfect(ponto + Main.rand.NextVector2Circular(Largura * 0.5f, Largura * 0.5f),
					PoeiraFeixe, -direcao * Main.rand.NextFloat(1f, 4f), 120, default, 1.1f);
				d.noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (!Aceso)
				return false;

			// Feixe girado: a hitbox bruta (um quadrado) não serve. Amostra o
			// segmento de meio feixe em meio feixe e testa fatias contra o alvo.
			Vector2 origem = Projectile.Center;
			Vector2 direcao = Direcao;
			float passo = Largura * 0.5f;

			for (float d = 0f; d <= Alcance; d += passo) {
				Vector2 ponto = origem + direcao * d;
				Rectangle fatia = new Rectangle((int)(ponto.X - passo), (int)(ponto.Y - passo),
					(int)Largura, (int)Largura);
				if (fatia.Intersects(targetHitbox))
					return true;
			}
			return false;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Projectile.type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;

			// Boca do feixe = base da textura (a ponta afina para cima).
			Vector2 boca = new Vector2(tex.Width * 0.5f, tex.Height);

			if (!Aceso) {
				// Pré-aviso: o caminho do feixe desenhado apagado no ar, pulsando e
				// engrossando até o disparo. É este desenho que dá o tempo de
				// desviar — a linha já mostra por onde o raio vai passar, e ela
				// acompanha o alvo enquanto a mira ainda não travou.
				float brilho = Contador / (float)Carga;
				float pulso = 0.78f + 0.22f * (float)System.Math.Sin(Main.GameUpdateCount * 0.55f);
				float larguraAviso = Largura * (0.20f + 0.26f * brilho);
				Vector2 escalaAviso = new Vector2(larguraAviso / tex.Width, Alcance / tex.Height);

				Main.spriteBatch.Draw(tex, pos, null, CorAviso * ((0.17f + brilho * 0.36f) * pulso),
					Projectile.rotation, boca, escalaAviso, SpriteEffects.None, 0f);

				// Ponto de luz na pupila, crescendo de tamanho.
				Color ponto = CorAviso * (0.35f + brilho * 0.65f);
				Main.spriteBatch.Draw(tex, pos, null, ponto, Projectile.rotation,
					tex.Size() * 0.5f, 0.18f + brilho * 0.42f, SpriteEffects.None, 0f);
				return false;
			}

			// O feixe some nos últimos ticks de vida, em vez de cortar seco.
			float alpha = System.Math.Min(Projectile.timeLeft / (float)Duracao, 1f);
			Vector2 escala = new Vector2(Largura / tex.Width, Alcance / tex.Height);

			// O corpo vermelho já vem da textura: aqui o branco só devolve o brilho.
			Main.spriteBatch.Draw(tex, pos, null, Color.White * (0.92f * alpha),
				Projectile.rotation, boca, escala, SpriteEffects.None, 0f);

			// Núcleo fino e quase branco por cima.
			Main.spriteBatch.Draw(tex, pos, null, Color.White * (0.6f * alpha),
				Projectile.rotation, boca, new Vector2(escala.X * 0.4f, escala.Y), SpriteEffects.None, 0f);

			return false;
		}

		public override void OnKill(int timeLeft) {
			if (Main.netMode == NetmodeID.Server)
				return;

			for (int i = 0; i < 12; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center,
					PoeiraFeixe, Main.rand.NextVector2Circular(4f, 4f), 120, default, 1.2f);
				d.noGravity = true;
			}
		}
	}
}
