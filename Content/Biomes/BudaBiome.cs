using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Biomes
{
	/// <summary>
	/// Jardim Celestial: a dimensão-bolsão flutuante do Buda Celestial. Ilhas
	/// de Pedra Celestial suspensas no céu selado, lótus dourados, cristais
	/// que ainda guardam a serenidade do chefe que os deixou.
	/// </summary>
	public class BudaBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

		public override int Music => MusicID.EmpressOfLight;

		public override bool IsBiomeActive(Player player) {
			return player.GetModPlayer<BudaPlayer>().ZoneJardimCelestial;
		}

		public override void OnInBiome(Player player) {
			// Pétalas de luz dourada em deriva ascendente — assinatura do Buda.
			if (player.whoAmI == Main.myPlayer && Main.rand.NextBool(4)) {
				Dust.NewDust(player.position, player.width, player.height, DustID.GoldCoin,
					Main.rand.NextFloat(-0.4f, 0.4f), -0.6f, 120, default, 1.2f);
			}
		}
	}
}