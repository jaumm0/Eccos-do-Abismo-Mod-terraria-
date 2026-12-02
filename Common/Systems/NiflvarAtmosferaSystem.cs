using EcosDoAbismo.Content.Subworlds;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Systems
{
	/// <summary>
	/// Atmosfera de Niflvar: enquanto o jogador estiver no reino, o mundo fica
	/// sob penumbra mortiça (luz do "sol" tingida de cinza-azulado) e uma
	/// névoa lenta flutua ao redor (partículas de fumaça fria, sem luz própria).
	/// Sem isso, Niflvar é só um bioma de neve qualquer.
	/// </summary>
	public class NiflvarAtmosferaSystem : ModSystem
	{
		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
			if (!SubworldSystem.IsActive<NiflvarSubworld>())
				return;

			// O sol de Niflvar não ilumina: apenas lembra que existiu.
			tileColor = Color.Lerp(tileColor, new Color(74, 88, 118), 0.55f);
			backgroundColor = Color.Lerp(backgroundColor, new Color(36, 44, 64), 0.75f);
		}

		public override void PostUpdateWorld() {
			if (!SubworldSystem.IsActive<NiflvarSubworld>())
				return;

			// O reino não conhece chuva — só névoa.
			Main.maxRaining = 0f;

			if (Main.netMode == Terraria.ID.NetmodeID.Server)
				return;

			Player p = Main.LocalPlayer;

			// Névoa: fumaça fria nascendo ao redor do jogador, deriva lenta.
			for (int k = 0; k < 2; k++) {
				Vector2 pos = p.Center + new Vector2(
					Main.rand.NextFloat(-360f, 360f),
					Main.rand.NextFloat(-220f, 220f));

				Dust d = Dust.NewDustPerfect(pos, DustID.Cloud,
					new Vector2(Main.rand.NextFloat(-0.25f, 0.25f), Main.rand.NextFloat(-0.06f, 0.06f)),
					190, default(Color), Main.rand.NextFloat(1.6f, 3.1f));
				d.noGravity = true;
				d.noLight = true;
			}
		}
	}
}