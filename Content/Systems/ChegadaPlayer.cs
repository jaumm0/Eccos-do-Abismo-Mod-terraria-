using EcosDoAbismo.Common.Utilities;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Detecção de "A Chegada": o jogador precisa estar dentro da cicatriz
	/// determinística E o mundo precisa ter derrotado o Colosso — antes disso
	/// o lugar existe, mas permanece dormente (sem bioma, sem spawns).
	/// </summary>
	public class ChegadaPlayer : ModPlayer
	{
		/// <summary>O jogador está atualmente dentro da Cicatriz ativada?</summary>
		public bool ZoneChegada;

		public override void ResetEffects() {
			ZoneChegada = false;
		}

		public override void PostUpdateMiscEffects() {
			if (!DownedBossSystem.downedColosso)
				return;

			Microsoft.Xna.Framework.Point tilePos = Player.Center.ToTileCoordinates();
			ZoneChegada = ChegadaLocation.ScarRect.Contains(tilePos.X, tilePos.Y);
		}
	}
}