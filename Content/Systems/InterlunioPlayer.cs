using EcosDoAbismo.Content.Subworlds;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Detecção do Interlúnio: o jogador está dentro da dimensão
	/// (<see cref="InterlunioSubworld"/>)? No submundo inteiro o bioma vale.
	/// No Interlúnio Nórdico o jogador emite uma luz fria suave — a "aurora"
	/// do bioma (a dimensão não tem sol; sem isso a noite e o subsolo seriam breu)).
	/// </summary>
	public class InterlunioPlayer : ModPlayer
	{
		/// <summary>O jogador está no Interlúnio?</summary>
		public bool ZoneInterlunio;

		public override void PostUpdate() {
			// Vale para o Interlúnio original e para o Nórdico (mesma dimensão).
			ZoneInterlunio = SubworldSystem.IsActive<InterlunioSubworld>()
				|| SubworldSystem.IsActive<InterlunioNordicoSubworld>();

			if (SubworldSystem.IsActive<InterlunioNordicoSubworld>()) {
				Lighting.AddLight(Player.Center, 0.35f, 0.45f, 0.65f);
			}
		}
	}
}