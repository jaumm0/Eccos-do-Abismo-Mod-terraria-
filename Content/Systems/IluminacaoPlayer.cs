using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Luz do Jogador: a assinatura do Set da Iluminação. Enquanto o set
	/// completo está ativo, o jogador emite luz dourada, não recua com golpes
	/// e carrega a serenidade do Buda — dano ampliado e regen forte.
	/// </summary>
	public class IluminacaoPlayer : ModPlayer
	{
		/// <summary>O set completo da Iluminação está ativo?</summary>
		public bool IluminacaoSetBonus;

		public override void ResetEffects() {
			IluminacaoSetBonus = false;
		}

		public override void PostUpdateEquips() {
			if (!IluminacaoSetBonus)
				return;

			// +15% de dano geral e recuo zero — serenidade inabalável.
			Player.GetDamage(DamageClass.Generic) += 0.15f;
			Player.noKnockback = true;

			// Aura de luz dourada ao redor do jogador.
			Lighting.AddLight(Player.Center, 0.8f, 0.65f, 0.3f);

			if (Main.netMode == NetmodeID.Server)
				return;

			// Partículas de poeira dourada subindo (a luz que o Buda espalha).
			if (Main.rand.NextBool(6)) {
				Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height,
					DustID.GoldCoin, 0f, -1.2f, 110, default, 1.1f);
				d.noGravity = true;
			}
		}
	}
}