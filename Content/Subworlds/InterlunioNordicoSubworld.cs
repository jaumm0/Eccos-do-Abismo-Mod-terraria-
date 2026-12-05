using System.Collections.Generic;
using Terraria.WorldBuilding;

namespace EcosDoAbismo.Content.Subworlds
{
	/// <summary>
	/// O Interlúnio Nórdico: o "Inverno Eterno" — a dimensão inteira é um
	/// bioma nórdico único (<see cref="BiomaNordicoCompletoGenPass"/>): céu
	/// aberto com sol, colinas e montanhas de neve, subsolo de Pedra Nórdica
	/// com cavernas gigantes, a Yggdrasil gigante no centro do mundo e o
	/// Santuário da Fenda (saída) aos seus pés.
	/// Herda de <see cref="InterlunioSubworld"/> o tamanho e o salvamento,
	/// mas troca as fases de geração: nada de casca com salão do Vazio —
	/// o mundo inteiro é o bioma. A classe existe para ter arquivo de mundo
	/// próprio: para regerar um mundo antigo, apague
	/// <c>Worlds\&lt;guid&gt;\EcosDoAbismo_InterlunioNordicoSubworld.*</c>.
	/// </summary>
	public class InterlunioNordicoSubworld : InterlunioSubworld
	{
		public override List<GenPass> Tasks => new List<GenPass>() {
			new BiomaNordicoCompletoGenPass()
		};
	}
}