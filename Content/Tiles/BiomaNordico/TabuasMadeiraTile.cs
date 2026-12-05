using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.BiomaNordico
{
	/// <summary>
	/// Tábuas de Madeira: tábuas claras em fiadas horizontais — a versão
	/// clara da Madeira Viking. Textura 16×16 feita na grade certa
	/// (o GPT salvou com alpha parcial; aqui forçamos opacidade total).
	/// </summary>
	public class TabuasMadeiraTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;          // transição suave vs Terra/Pedra vanilla
			TileID.Sets.ChecksForMerge[Type] = true;  // framing vanilla com tabela de merge

			MineResist = 1f;
			MinPick = 0;

			RegisterItemDrop(ModContent.ItemType<Items.Placeable.BiomaNordico.TabuasMadeira>());
			AddMapEntry(new Color(198, 172, 148), Language.GetText("Mods.EcosDoAbismo.Tiles.TabuasMadeira"));

			DustType = DustID.t_LivingWood;
			HitSound = SoundID.Dig;
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}