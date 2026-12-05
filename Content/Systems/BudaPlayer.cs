using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Deteção do Jardim Celestial: o jogador está dentro do bolsão flutuante.
	/// Sem portão de progresso — o santuário responde a quem carrega o Portal.
	/// </summary>
	public class BudaPlayer : ModPlayer
	{
		/// <summary>O jogador está atualmente dentro do Jardim Celestial?</summary>
		public bool ZoneJardimCelestial;

		public override void ResetEffects() {
			ZoneJardimCelestial = false;
		}

		public override void PostUpdateMiscEffects() {
			Microsoft.Xna.Framework.Point tilePos = Player.Center.ToTileCoordinates();
			ZoneJardimCelestial = BudaLocation.InterorRect.Contains(tilePos.X, tilePos.Y);
		}
	}
}