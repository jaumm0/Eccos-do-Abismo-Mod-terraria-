using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Effects
{
	/// <summary>
	/// Screen shake central do mod. Qualquer sistema chama <see cref="Fx.Shake"/>,
	/// que realça a intensidade e decai aqui. Implementado via ModifyScreenPosition
	/// (compatível com qualquer versão, sem depender de camera modifiers).
	/// </summary>
	public class ScreenShaker : ModSystem
	{
		/// <summary>Intensidade atual do shake, em pixels. Decai por frame.</summary>
		internal static float Intensity;

		private const float Decay = 0.88f;
		private const float Cutoff = 0.5f;

		/// <summary>Dispara um shake do tamanho pedido (em px). Mantém o maior valor.</summary>
		public static void Shake(float amount) {
			if (amount > Intensity)
				Intensity = amount;
		}

		public override void OnWorldLoad() => Intensity = 0f;

		public override void ModifyScreenPosition() {
			if (Intensity < Cutoff)
				return;

			Main.screenPosition += Main.rand.NextVector2Circular(Intensity, Intensity);
			Intensity *= Decay;
		}
	}
}