using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Globals
{
	/// <summary>
	/// A Katana do jogo base (<see cref="ItemID.Katana"/>) passa a ATIRAR o
	/// golpe INTEIRO da Lâmina da Terra — em NEGRO.
	///
	/// O golpe é o mesmo par de projéteis que o jogo cria no ramo
	/// <c>else if (sItem.type == 757)</c> de <c>Player.ItemCheck_Shoot</c>: o
	/// ARCO DO GIRO (<see cref="ArcoDoRasgo"/>, o 984) preso ao peito do
	/// jogador, que gira e varre em volta, e a CRESCENTE que voa
	/// (<see cref="RasgoNegro"/>, o 985) na direção da mira. Os dois são do
	/// mod porque a cor do vanilla não dá para trocar: o verde da Lâmina da
	/// Terra mora no código do jogo (o <c>Lighting.AddLight(..., (64, 220, 96))</c>
	/// do <c>AI_191</c> e as cores fixas do desenho), não num campo. Só com
	/// projétil próprio o corte fica preto de verdade — inclusive a luz e a
	/// poeira, que é onde o verde mais aparecia.
	///
	/// O que foi copiado do vanilla, número por número, está documentado nos
	/// dois arquivos; aqui só ficam as constantes que o ITEM define.
	///
	/// Três campos do item 757 existem justamente para esse ramo funcionar, e
	/// sem eles o golpe sai errado ou a menos:
	///
	/// <c>shootsEveryUse = true</c> — sem isto o vanilla só atira no primeiro
	/// quadro de um golpe a cada DOIS (é a alternância da espada), e metade dos
	/// cliques sairia vazia.
	///
	/// <c>shootSpeed = 12</c> — a velocidade de tiro do 757. A crescente leva
	/// ×5 (<see cref="FatorDaCrescente"/>), e é esse 60 px/tique de largada que
	/// faz o corte sair disparado e ir freando.
	///
	/// <c>noMelee = true</c> — quem fere no giro é o arco, não a caixa do item.
	/// Também é do 757: desligar o dano de corpo a corpo do item é o que evita
	/// o golpe bater duas vezes (arco + caixa).
	///
	/// Duas coisas ficam por cima disso, e são do mod, não do vanilla:
	///
	/// A AURA DA LÂMINA. Na mão, a katana fumega escuro e acende o chão em
	/// volta, na cor do corte que ela dispara (ver <see cref="HoldItem"/>). Não
	/// há preço nenhum no golpe: atirar é de graça.
	///
	/// A INVESTIDA CORTANTE (botão direito). O jogador arranca ~200 px na
	/// direção do cursor e o próprio deslocamento corta — o estado vive no
	/// <see cref="KatanaPlayer"/>, porque recarga é por jogador e instância de
	/// GlobalItem é singleton por tipo de item.
	///
	/// Todo hook aqui começa com <c>item.type != ItemID.Katana → return</c> em
	/// vez de <c>AppliesToEntity</c>. É de propósito: um GlobalItem sem filtro
	/// é chamado para TODOS os itens do jogo, e a checagem explícita deixa
	/// evidente no próprio código qual item é afetado.
	/// </summary>
	public class KatanaRasgo : GlobalItem
	{
		/// <summary>
		/// A velocidade de tiro do item 757 (a Lâmina da Terra) — é ela que o
		/// vanilla lê em <c>shootSpeed</c>.
		/// </summary>
		public const float VelocidadeDoVanilla = 12f;

		/// <summary>
		/// O multiplicador que o ramo do 757 aplica na velocidade da crescente.
		/// Juntos: 12 × 5 = 60 px/tique de largada, que é o que faz o risco sair
		/// disparado e ir FREANDO (o freio de 6% por tique está no
		/// <see cref="RasgoNegro"/>).
		/// </summary>
		public const float FatorDaCrescente = 5f;

		/// <summary>
		/// O <c>ai[1]</c> com que o 757 cria a crescente — e é 18 fixo, não o
		/// tempo do golpe: é a janela em que a crescente existe (o AI a mata em
		/// <c>ai[1] + 25</c>) e o quanto ela cresce antes de estabilizar.
		/// </summary>
		public const float DuracaoDaCrescente = 18f;

		public override void SetDefaults(Item item) {
			if (item.type != ItemID.Katana)
				return;

			// Ver o comentário da classe: os três campos que o ramo do 757
			// exige. O `shoot` é a crescente do mod — o tipo precisa existir
			// para o jogo chamar o Shoot; quem dispara de verdade é o Golpe.
			item.shoot = ModContent.ProjectileType<RasgoNegro>();
			item.shootSpeed = VelocidadeDoVanilla;
			item.shootsEveryUse = true;
			item.noMelee = true;
		}

		/// <summary>
		/// Efeito da LÂMINA: enquanto a katana está na mão, ela fumega escuro e
		/// acende o chão em volta; durante o corte, o rastro engrossa e a lâmina
		/// estica.
		///
		/// Roda no <see cref="HoldItem"/> e não num <c>PlayerDrawLayer</c>: desenhar
		/// por cima do item segurado exigiria reimplementar a matemática de
		/// <c>Main.DrawPlayerItem</c> (origem, rotação com espelhamento, camada de
		/// desenho), e o mod não tem nenhum DrawLayer hoje. Poeira + luz entregam
		/// o mesmo efeito sem esse risco — e a luz é justamente o que mais
		/// aparece à noite, que é quando a katana é usada.
		/// </summary>
		public override void HoldItem(Item item, Player player) {
			if (item.type != ItemID.Katana)
				return;

			// Só o dono emite: nas outras máquinas o Main.MouseWorld aponta para
			// o cursor DELAS, e a poeira sairia no lugar errado.
			if (player.whoAmI != Main.myPlayer)
				return;

			bool golpeando = player.itemAnimation > 0;

			// Fração do golpe já executada: 0 na largada, 1 no fim. O
			// itemAnimation CONTA PARA BAIXO a partir do itemAnimationMax, daí o
			// complemento. É este número que faz o brilho VARRER a lâmina em vez
			// de piscar sempre no mesmo ponto — sem ele o efeito lê como uma
			// lâmpada presa, não como um corte.
			float progresso = golpeando && player.itemAnimationMax > 0
				? 1f - player.itemAnimation / (float)player.itemAnimationMax
				: 0f;

			// Parada, o rastro é esparso; no corte, sai a cada tique — é o que
			// transforma a varredura num traço contínuo em vez de pontos soltos.
			if (!golpeando && (Main.GameUpdateCount + player.whoAmI * 5) % 8 != 0)
				return;

			// Direção da lâmina: a espada aponta para o cursor, então o vetor do
			// cursor JÁ É a direção da lâmina. Não uso o itemRotation de
			// propósito — ele carrega correção de espelhamento (o valor é
			// gravado para casar com o flip do sprite) e decodificá-lo erra
			// fácil; o cursor não tem esse problema.
			Vector2 mira = Main.MouseWorld - player.Center;
			if (mira.LengthSquared() < 1f)
				mira = new Vector2(player.direction, 0f);
			mira.Normalize();

			// Alcance: parada ela descansa baixa; no corte, o ponto percorre do
			// punho (10) até além da ponta (46).
			float alcance = golpeando
				? MathHelper.Lerp(10f, 46f, progresso)
				: Main.rand.NextFloat(4f, 18f);

			Vector2 ponto = player.Center + mira * alcance;

			// Tremor: menor durante o golpe. A varredura tem de ler como um
			// traço firme; espalhar demais viraria poeira solta.
			ponto += Main.rand.NextVector2Circular(golpeando ? 1f : 2f, golpeando ? 2f : 3f);

			// A fumaça SOBE mesmo com a lâmina parada: é o que faz a katana
			// parecer instável em vez de só suja.
			Vector2 deriva = Main.rand.NextVector2Circular(0.4f, 0.4f) + new Vector2(0f, -0.35f);

			// A fumaça escura. A Shadowflame é a chama escura que o resto do mod
			// usa (a lâmina não é mais verde — o corte dela é negro).
			Dust fumo = Dust.NewDustPerfect(ponto, DustID.Shadowflame, deriva, 140, default,
				golpeando ? Main.rand.NextFloat(1.0f, 1.6f) : Main.rand.NextFloat(0.7f, 1.1f));
			fumo.noGravity = true;

			// A COR é a do corte que esta lâmina dispara — o violeta escuro de
			// <see cref="CrescenteNegra.Luz"/>, a mesma luz que a crescente
			// acende no chão. Só a intensidade é daqui.
			//
			// A LUZ VEM ANTES DOS OUTROS PORTÕES, de propósito. Guardada, a
			// katana acesa é o que mais se vê à noite, e é o estado em que o
			// jogador passa a maior parte do tempo; se ela ficasse depois do
			// sorteio das fagulhas, a lâmina parada acenderia em ~3% dos tiques
			// e o efeito sumiria. No corte, a intensidade sobe até o pico.
			//
			// E é de propósito que ela seja FRACA: uma lâmina negra que ilumina
			// o chão como um lampião deixaria de ler como negra.
			Lighting.AddLight(ponto,
				CrescenteNegra.Luz.ToVector3() * (golpeando ? 0.7f : 0.35f));

			// Fagulha rara com a lâmina parada — é o brilho que separa a lâmina
			// do fundo escuro. É a poeira de energia do mod (a Demonite, que o
			// próprio arco do corte usa).
			if (!golpeando && !Main.rand.NextBool(4))
				return;

			Dust brilho = Dust.NewDustPerfect(ponto, DustID.Demonite,
				deriva * 0.5f, 120, default, golpeando ? 1.1f : 0.9f);
			brilho.noGravity = true;

			if (!golpeando)
				return;

			// A lâmina INTEIRA acende no corte, não só o ponto da varredura: é
			// o que faz a espada parecer acesa em vez de só soltar faísca.
			Vector2 naLamina = player.Center + mira * Main.rand.NextFloat(8f, 44f);
			Dust l = Dust.NewDustPerfect(naLamina, DustID.Shadowflame,
				Main.rand.NextVector2Circular(0.5f, 0.5f), 150, default, Main.rand.NextFloat(0.8f, 1.2f));
			l.noGravity = true;
		}

		/// <summary>
		/// O botão direito passa a existir. Sem este <c>true</c> o vanilla nem
		/// chegaria a marcar <c>player.altFunctionUse = 2</c>, e o ramo da
		/// investida nunca seria alcançado — o clique direito viraria só mais um
		/// corte.
		/// </summary>
		public override bool AltFunctionUse(Item item, Player player) => item.type == ItemID.Katana;

		/// <summary>
		/// A investida é decidida AQUI, e não no <see cref="Shoot"/>. É o que a
		/// própria documentação do <c>AltFunctionUse</c> manda: o valor de
		/// <c>altFunctionUse</c> é para ser lido no <c>UseItem</c>. Devolver
		/// <c>true</c> consome o clique e impede que o jogo siga para o
		/// <see cref="Shoot"/> — sem isso o botão direito arrancaria o jogador E
		/// dispararia um corte, dois golpes por um clique.
		/// </summary>
		public override bool? UseItem(Item item, Player player) {
			if (item.type != ItemID.Katana || player.altFunctionUse != 2)
				return null;

			// Fora do dono o clique ainda é consumido: quem não arranca também
			// não pode deixar o fluxo seguir para o Shoot e criar um rasgo que
			// não é dele.
			if (player.whoAmI != Main.myPlayer)
				return true;

			Investida(item, player);
			return true;
		}

		/// <summary>
		/// O GOLPE da Lâmina da Terra. Cria o par de projéteis do ramo
		/// <c>sItem.type == 757</c>, com os mesmos <c>ai</c>, a mesma direção e a
		/// mesma escala do vanilla — o que muda é o tipo (o do mod, que é o
		/// mesmo desenho em negro):
		///
		/// 1. o <see cref="ArcoDoRasgo"/> (o 984), o ARCO do giro — ele nasce na
		///    direção em que o jogador olha (não na mira) e vive o tempo do
		///    golpe; é ele quem carrega o dano de corpo a corpo, daí o
		///    <c>noMelee</c> no item;
		/// 2. o <see cref="RasgoNegro"/> (o 985), a CRESCENTE — essa sim sai na
		///    mira, com a velocidade multiplicada.
		///
		/// O <c>ai[0]</c> é a direção com a gravidade (é o que espelha o giro em
		/// cada lado), o <c>ai[1]</c> é a duração (o tempo do golpe no arco, 18
		/// fixo na crescente) e o <c>ai[2]</c> é a escala da arma. Trocar
		/// qualquer um deles muda o golpe — é o vanilla que os define assim.
		/// </summary>
		public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source,
			Vector2 position, Vector2 velocity, int type, int damage, float knockBack) {

			// Não é a katana: devolve true para o jogo seguir o caminho normal.
			if (item.type != ItemID.Katana)
				return true;

			// Só o dono dispara. O ItemCheck roda nas outras máquinas também, e
			// sem este portão cada cliente criaria o seu próprio golpe — o mesmo
			// corte saindo uma vez por máquina.
			if (player.whoAmI != Main.myPlayer)
				return false;

			// O botão direito já foi resolvido no UseItem. Este portão existe
			// porque o UseItem devolve true justamente para NÃO chegar aqui — se
			// algum dia chegar, o certo é não atirar, e nunca atirar duas vezes.
			if (player.altFunctionUse == 2)
				return false;

			GolpeDaTerraBlade(item, player, source, velocity, damage, knockBack);

			// false = o jogo não spawna o projétil padrão do item (que aqui nem
			// existe, já que o Golpe cria os dois). O GOLPE DE CORPO A CORPO
			// continua acontecendo: quem cuida dele é o arco do giro, e não mais
			// a caixa do item.
			return false;
		}

		/// <summary>
		/// Cria os dois projéteis do golpe — o mesmo par (e os mesmos números) do
		/// 757. Está num método só porque a investida do botão direito dispara o
		/// MESMO golpe: duplicar as duas chamadas seria duplicar a chance de uma
		/// delas sair diferente do vanilla.
		/// </summary>
		/// <param name="mira">
		/// Direção e velocidade da CRESCENTE (já na velocidade de tiro do item,
		/// como o <c>velocity</c> que o Shoot recebe). O arco não usa isto.
		/// </param>
		private static void GolpeDaTerraBlade(Item item, Player player, IEntitySource source,
			Vector2 mira, int dano, float knockBack) {

			float escala = player.GetAdjustedItemScale(item);
			float lado = player.direction * player.gravDir;

			// 1. O ARCO DO GIRO (984). Nasce no peito, apontado para onde o
			// jogador olha — é o rastro do próprio giro, e não um tiro. O
			// vanilla passa o tempo do golpe como duração.
			Projectile.NewProjectile(source, player.MountedCenter,
				new Vector2(player.direction, 0f), ModContent.ProjectileType<ArcoDoRasgo>(),
				dano, knockBack, player.whoAmI, lado, player.itemAnimationMax, escala);

			// 2. A CRESCENTE (985). Essa sai na mira e com o multiplicador de
			// velocidade do vanilla (ver FatorDaCrescente).
			Projectile.NewProjectile(source, player.MountedCenter,
				mira * FatorDaCrescente, ModContent.ProjectileType<RasgoNegro>(),
				dano, knockBack, player.whoAmI, lado, DuracaoDaCrescente, escala);
		}

		/// <summary>
		/// A INVESTIDA CORTANTE. O arranque em si é do <see cref="KatanaPlayer"/>;
		/// o que mora aqui é o que só o item sabe — para onde o cursor aponta e
		/// quanto vale a lâmina.
		/// </summary>
		private static void Investida(Item item, Player player) {
			Vector2 mira = Main.MouseWorld - player.Center;
			if (mira.LengthSquared() < 1f)
				mira = new Vector2(player.direction, 0f);
			mira.Normalize();

			// O dano é o da lâmina COM os bônus do jogador, e não o número cru do
			// item: como aqui não existe projétil para carregar os modificadores
			// de dano, eles têm de ser aplicados à mão. Aplicar aqui e não no
			// KatanaPlayer é de propósito — o ModPlayer não tem o item.
			int dano = (int)player.GetTotalDamage(DamageClass.Melee).ApplyTo(item.damage);

			// A recarga é conferida DENTRO do Investir, e o clique é engolido se
			// ela não passou: é isto que impede a investida de virar
			// invulnerabilidade permanente.
			if (!KatanaPlayer.Get(player).Investir(mira, dano))
				return;

			// A crescente sai JUNTO com o arranque, e não no fim: ela é a lâmina
			// abrindo caminho, então tem de estar à frente do corpo desde o
			// primeiro tique. Quem corta o que ficou para trás é o corpo, no
			// KatanaPlayer.
			//
			// A velocidade tem de vir pronta daqui (o Shoot receberia isto pronto
			// do jogo): é a da mira vezes a velocidade de tiro do item.
			GolpeDaTerraBlade(item, player, new EntitySource_ItemUse(player, item),
				mira * VelocidadeDoVanilla, dano, item.knockBack);
		}

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
			if (item.type != ItemID.Katana)
				return;

			// O texto vive no hjson, como todo o resto do mod; o que mora aqui é
			// só a ligação com a katana vanilla, que não tem chave de
			// localização própria no namespace do mod.
			tooltips.Add(new TooltipLine(Mod, "RasgoNegro",
				Language.GetTextValue("Mods.EcosDoAbismo.Misc.KatanaRasgo.Tooltip")));
		}
	}
}
