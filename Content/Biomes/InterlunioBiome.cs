using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Biomes
{
	/// <summary>
	/// O Interlúnio: bolsão-dimensão fora do mundo — o hub do mod. Frio, em
	/// silêncio absoluto, suspenso entre fases da lua. Chega-se a ele apenas
	/// pelas Fendas.
	/// </summary>
	public class InterlunioBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

		// Trilha vanilla ambiente até o mod ter música própria (Roadmap).
		public override int Music => MusicID.Ocean;

		public override bool IsBiomeActive(Player player) {
			var rp = player.GetModPlayer<InterlunioPlayer>();
			return rp.ZoneInterlunio;
		}

		public override void OnInBiome(Player player) {
			if (player.whoAmI == Main.myPlayer && Main.rand.NextBool(5)) {
				// Fragmentos de luar flutuando no silêncio.
				Dust.NewDust(player.position, player.width, player.height, DustID.Demonite,
					0f, -0.3f, 100, default, 1.2f);
			}
		}
	}
}