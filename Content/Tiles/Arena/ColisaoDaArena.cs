using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles.Arena
{
	/// <summary>
	/// Chão invisível da Arena Rúnica. A arena é a própria pintura do João desenhada atrás de tudo; estes blocos ficam
	/// exatamente sob a ponte, as torres e os degraus pintados, para que se pise na imagem. Não aparecem, não
	/// quebram e não explodem.
	/// </summary>
	public class ColisaoDaArena : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = false;
			Main.tileNoSunLight[Type] = false;
			Main.tileMergeDirt[Type] = false;
			TileID.Sets.DrawsWalls[Type] = true;
			MinPick = int.MaxValue;
			MineResist = 1000f;
		}
		public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
		public override bool CanExplode(int i, int j) => false;
		public override bool CanReplace(int i, int j, int tileTypeBeingPlaced) => false;
		public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) => false;
		public override bool KillSound(int i, int j, bool fail) => false;
		public override bool CreateDust(int i, int j, ref int type) => false;
	}

	/// <summary>Plataforma invisível (dá para atravessar por baixo e descer): as plataformas flutuantes e as sacadas pintadas.</summary>
	public class PlataformaDaArena : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileSolidTop[Type] = true;
			Main.tileBlockLight[Type] = false;
			Main.tileNoSunLight[Type] = false;
			TileID.Sets.Platforms[Type] = true;
			TileID.Sets.DrawsWalls[Type] = true;
			MinPick = int.MaxValue;
			MineResist = 1000f;
		}
		public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
		public override bool CanExplode(int i, int j) => false;
		public override bool CanReplace(int i, int j, int tileTypeBeingPlaced) => false;
		public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) => false;
		public override bool KillSound(int i, int j, bool fail) => false;
		public override bool CreateDust(int i, int j, ref int type) => false;
	}
}
