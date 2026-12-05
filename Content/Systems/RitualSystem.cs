using System.Collections.Generic;
using Microsoft.Xna.Framework;
using EcosDoAbismo.Content.UI;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// ModSystem que hospeda a UI do Rito da Primeira Voz. Aberta ao interagir
	/// com a Estátua Quebrada; renderizada na camada pós-inventário.
	/// </summary>
	public class RitualSystem : ModSystem
	{
		private static RitualUIState _state;
		private static UserInterface _interface;
		private static bool _visible;
		private static GameTime _lastGameTime;

		public static bool Visible => _visible;

		public override void Load() {
			if (Main.dedServ)
				return;

			_state = new RitualUIState();
			_state.Activate();

			_interface = new UserInterface();
			_interface.SetState(_state);
		}

		/// <summary>Abre o painel do rito frente à Estátua.</summary>
		public static void Open() {
			if (Main.dedServ)
				return;

			_state.Refresh();
			_interface.SetState(_state);
			_visible = true;
		}

		public static void Close() {
			_visible = false;
			 _interface?.SetState(null);
		}

		public override void UpdateUI(GameTime gameTime) {
			if (!_visible || Main.dedServ)
				return;

			// Fecha se qualquer interface vanilla de conflito abriu.
			if (Main.playerInventory || Main.editChest) {
				Close();
				return;
			}

			_lastGameTime = gameTime;
			_interface.Update(gameTime);
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			if (!_visible || Main.dedServ)
				return;

			int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
			if (index == -1)
				return;

			layers.Insert(index + 1, new LegacyGameInterfaceLayer(
				"EcosDoAbismo: Rito",
				() => {
					_interface.Draw(Main.spriteBatch, _lastGameTime);
					return true;
				},
				InterfaceScaleType.UI));
		}
	}
}