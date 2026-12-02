using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Biomes
{
	/// <summary>
	/// A Chegada: bioma endgame-mid, ativado pela queda do Colosso. A cicatriz
	/// onde os funduras floresceram para o lado de fora — pedra que respira,
	/// cristais que apontam para o céu que virou báculo.
	/// </summary>
	public class ChegadaBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

		public override int Music => MusicID.Eerie;

		public override bool IsBiomeActive(Player player) {
			return player.GetModPlayer<ChegadaPlayer>().ZoneChegada;
		}

		public override void OnInBiome(Player player) {
			// Sopro de pó vivo ascendente — a cicatriz libera pressão.
			if (player.whoAmI == Main.myPlayer && Main.rand.NextBool(5)) {
				Dust.NewDust(player.position, player.width, player.height, DustID.Shadowflame,
					Main.rand.NextFloat(-0.3f, 0.3f), -0.5f, 120, default, 1.1f);
			}
		}
	}
}