using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Biomes
{
	/// <summary>
	/// O Jardim Adormecido: primeiro bioma do mod, acessível desde o começo do
	/// jogo. Um encaixamento de vidro vivo crescido entre cavernas comuns —
	/// aqui o Vazio só sonha, não caça.
	/// </summary>
	public class GardenBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeLow;

		// Música de cavernas vanilla enquanto o mod não tem trilha própria (Roadmap).
		public override int Music => MusicID.Underground;

		public override bool IsBiomeActive(Player player) {
			return player.GetModPlayer<GardenPlayer>().ZoneGarden;
		}

		public override void OnInBiome(Player player) {
			// Sopro de esporos verdes: o jardim respira devagar.
			if (player.whoAmI == Main.myPlayer && Main.rand.NextBool(4)) {
				Dust.NewDust(player.position, player.width, player.height, DustID.Grass,
					0f, -0.4f, 120, default, 1.1f);
			}
		}
	}
}