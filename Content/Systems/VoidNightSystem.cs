using System.Collections.Generic;
using EcosDoAbismo.Common.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Evento "Noite do Vazio": cada noite tem uma chance de virar uma Noite do
	/// Vazio (Hardmode), ou pode ser INVOCADA com o Sininho do Silêncio desde
	/// o pré-hardmode. Durante o evento, criaturas do Abismo invadem a
	/// superfície (as regras de spawn dos inimigos consultam
	/// <see cref="voidNightActive"/>). Abates na superfície rendem recompensa
	/// ao amanhecer.
	/// </summary>
	public class VoidNightSystem : ModSystem
	{
		/// <summary>O evento esta acontecendo agora neste mundo?</summary>
		public static bool voidNightActive;

		/// <summary>Abates na superfície nesta noite (progresso do evento).</summary>
		public static int SurfaceKills;

		private static readonly HashSet<int> Participants = new HashSet<int>();
		private bool _wasDay;

		public override void OnWorldLoad() {
			voidNightActive = false;
			SurfaceKills = 0;
			Participants.Clear();
			_wasDay = false;
		}

		public override void OnWorldUnload() {
			voidNightActive = false;
		}

		/// <summary>Tenta iniciar o evento agora (usado pelo item convocador e pelo dado noturno).</summary>
		public static bool TryStart() {
			if (voidNightActive || Main.dayTime)
				return false;

			voidNightActive = true;
			SurfaceKills = 0;
			Participants.Clear();
			Announce("Mods.EcosDoAbismo.Misc.VoidNightStart", Palette.EventStart);
			return true;
		}

		/// <summary>Credita um abate de superfície durante o evento (só autor local).</summary>
		public static void CreditSurfaceKill(Player killer) {
			if (!voidNightActive || killer == null || !killer.active)
				return;

			Participants.Add(killer.whoAmI);
			SurfaceKills++;

			if (SurfaceKills == 15)
				Announce("Mods.EcosDoAbismo.Misc.VoidNightMilestone15", Palette.EventStart);

			if (SurfaceKills == 30)
				Announce("Mods.EcosDoAbismo.Misc.VoidNightMilestone30", Palette.EventStart);
		}

		public override void PostUpdateTime() {
			// A logica do evento roda apenas no servidor/singleplayer.
			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			if (Main.dayTime) {
				_wasDay = true;

				if (voidNightActive) {
					voidNightActive = false;
					Announce("Mods.EcosDoAbismo.Misc.VoidNightEnd", Palette.EventEnd);

					// Recompensa do amanhecer: ecoas por ter sustentado a noite.
					if (SurfaceKills > 0) {
						int rewardPer = SurfaceKills >= 30 ? 3 : 1;
						foreach (int i in Participants) {
							Player p = Main.player[i];
							if (p.active) {
								Item.NewItem(p.GetSource_FromThis(), p.getRect(),
									ModContent.ItemType<Items.Materials.FragmentoDoVazio>(), rewardPer);
							}
						}

						Participants.Clear();
						SurfaceKills = 0;
					}
					return;
				}
			}
			else {
				// Caiu a noite: rola a chance de comecar o evento.
				if (_wasDay) {
					_wasDay = false;

					if (Main.hardMode && Main.rand.NextFloat() < Tunables.VoidNightStartChance)
						TryStart();
				}
			}
		}

		private static void Announce(string key, Color color) {
			string text = Language.GetTextValue(key);
			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
			else
				Main.NewText(text, color);
		}
	}
}