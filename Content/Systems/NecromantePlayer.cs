using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Estado do necromante: qual Esquecido o Cajado dos Esquecidos ergue.
	///
	/// É <see cref="ModPlayer"/> e não um campo estático do cajado porque a
	/// escolha é DO JOGADOR, não do item: dois jogadores no mesmo servidor
	/// alternam os seus sem se atropelarem, e a escolha morre junto com o
	/// personagem em vez de vazar de um mundo para o outro.
	///
	/// Não precisa de SaveData: a escolha se refaz em dois cliques, e gravar um
	/// número que o jogador nem lembra ter escolhido seria peso morto no save.
	/// Também não precisa de sincronização — só o dono invoca, e as outras
	/// máquinas descobrem o tipo pelo projétil spawnado, que o SyncProjectile
	/// manda com o resto.
	/// </summary>
	public class NecromantePlayer : ModPlayer
	{
		/// <summary>
		/// Qual Esquecido o cajado ergue: 0 = Morto (padrão, o mais direto),
		/// 1 = Espectro, 2 = Campeão. O cajado traduz este índice em tipo de
		/// projétil; aqui é só a escolha.
		/// </summary>
		public int EsquecidoEscolhido;

		public static NecromantePlayer Get(Player player) => player.GetModPlayer<NecromantePlayer>();
	}
}
