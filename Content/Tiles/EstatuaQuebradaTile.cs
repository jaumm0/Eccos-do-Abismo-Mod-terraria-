using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// A Estatua Quebrada no Santuario Esquecido. Interagir com botao direito
	/// faz a voz misteriosa falar com o jogador — o gatilho narrativo do mod.
	/// </summary>
	public class EstatuaQuebradaTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLavaDeath[Type] = false;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(90, 70, 110));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
			MineResist = 2f;
		}

		public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

		public override bool RightClick(int x, int y) {
			// A Voz sussurra só quando o rito ainda não aconteceu; depois, abre o
			// painel com a raça já vinculada (consulta).
			var rp = RacePlayer.Get(Main.LocalPlayer);
			if (!rp.HasRace)
				Main.NewText(Language.GetTextValue("Mods.EcosDoAbismo.Misc.StatueWhisper"), Palette.Voice);

			RitualSystem.Open();

			// Névoa de poeira do Vazio em volta da estatua.
			for (int i = 0; i < 15; i++) {
				Dust.NewDust(new Vector2(x * 16f, y * 16f), 16, 16, DustID.Demonite, Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1.5f, -0.2f));
			}

			return true;
		}

		public override void MouseOver(int i, int j) {
			Player player = Main.LocalPlayer;
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconText = Language.GetTextValue("Mods.EcosDoAbismo.Misc.StatueIcon");
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 2;
		}
	}
}