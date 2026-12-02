using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Biomes
{
	/// <summary>
	/// O bioma Abismo. A deteccao fica em <see cref="AbyssPlayer"/> (contagem de
	/// tiles ao redor do jogador); aqui definimos apenas os efeitos de cena:
	/// prioridade, musica e entrada do bestiario.
	/// </summary>
	public class AbyssBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

		// Musica vanilla do submundo enquanto o mod nao tem trilha propria (Roadmap).
		public override int Music => MusicID.Hell;

		public override bool IsBiomeActive(Player player) {
			return player.GetModPlayer<AbyssPlayer>().ZoneAbyss;
		}

		public override void OnInBiome(Player player) {
			// Leve presenca visual: poeira do Vazio flutuando ao redor do jogador.
			if (player.whoAmI == Main.myPlayer && Main.rand.NextBool(3)) {
				Dust.NewDust(player.position, player.width, player.height, DustID.Demonite, 0f, -0.5f);
			}
		}
	}
}