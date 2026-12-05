using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EcosDoAbismo.Content.Tiles.Forjas
{
	/// <summary>
	/// Forjas nórdicas: estações de 4x4 blocos com fogo e runas animados (arte no pixelfx, itens/forja3, traçada do desenho do João). Só elas derretem os
	/// minérios nórdicos; cada uma conta também como as de nível abaixo, então a Forja de Odin derrete tudo.
	/// </summary>
	public abstract class ForjaTile : ModTile
	{
		protected abstract int[] Abaixo { get; }
		protected abstract Color Mapa { get; }
		protected abstract Vector3 Luz { get; }
		protected abstract int Poeira { get; }
		protected virtual int Faisca => DustID.Torch;
		private Asset<Texture2D> luz;

		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileLighted[Type] = true;
			Main.tileSolidTop[Type] = false;
			TileID.Sets.DisableSmartCursor[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.Width = 4;
			TileObjectData.newTile.Height = 4;
			TileObjectData.newTile.Origin = new Point16(1, 3);
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16 };
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.Table, 4, 0);
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.addTile(Type);
			AdjTiles = Abaixo;
			AnimationFrameHeight = 72;
			if (!Main.dedServ) luz = ModContent.Request<Texture2D>(Texture + "_Luz");
			DustType = Poeira;
			AddMapEntry(Mapa, CreateMapEntryName());
		}

		public override void AnimateTile(ref int frame, ref int frameCounter) {
			if (++frameCounter >= 6) { frameCounter = 0; frame = (frame + 1) % 6; }
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = Luz.X; g = Luz.Y; b = Luz.Z;
		}

		public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
			if (luz == null) return;
			Tile t = Main.tile[i, j];
			Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
			float op = 0.8f + 0.2f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + i * 0.3f);
			spriteBatch.Draw(luz.Value, new Vector2(i * 16, j * 16) - Main.screenPosition + zero,
				new Rectangle(t.TileFrameX, t.TileFrameY + Main.tileFrame[Type] * AnimationFrameHeight, 16, 16), new Color(op, op, op, 0f));
		}

		public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData) {
			if (Main.gamePaused || !Main.instance.IsActive) return;
			Tile t = Main.tile[i, j];
			// fumaça saindo da boca da chaminé (bloco da coluna 2, linha 0)
			if (t.TileFrameX == 36 && t.TileFrameY == 0 && Main.rand.NextBool(6)) {
				Dust d = Dust.NewDustDirect(new Vector2(i * 16 - 8, j * 16 - 6), 14, 4, DustID.Smoke, 0f, -1.2f, 120, default, 1.3f);
				d.velocity.X *= 0.3f; d.velocity.Y = -Main.rand.NextFloat(0.8f, 1.6f);
			}
			// faíscas subindo do fogo (bloco da coluna 1, linha 2)
			if (t.TileFrameX == 18 && t.TileFrameY == 36 && Main.rand.NextBool(14)) {
				Dust d = Dust.NewDustDirect(new Vector2(i * 16 + 4, j * 16 + 8), 24, 8, Faisca, 0f, -1.5f, 0, default, 1.1f);
				d.noGravity = true; d.velocity *= 0.5f; d.velocity.Y -= 0.8f;
			}
		}

		public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
	}

	public class ForjaNordicaTile : ForjaTile
	{
		protected override int[] Abaixo => System.Array.Empty<int>();
		protected override Color Mapa => new Color(110, 125, 160);
		protected override Vector3 Luz => new Vector3(0.8f, 0.45f, 0.15f);
		protected override int Poeira => DustID.Stone;
	}

	public class ForjaRunicaTile : ForjaTile
	{
		protected override int[] Abaixo => new[] { ModContent.TileType<ForjaNordicaTile>() };
		protected override Color Mapa => new Color(70, 90, 150);
		protected override Vector3 Luz => new Vector3(0.7f, 0.45f, 0.4f);
		protected override int Poeira => DustID.BlueTorch;
		protected override int Faisca => DustID.Torch;
	}

	public class ForjaGlacialTile : ForjaTile
	{
		protected override int[] Abaixo => new[] { ModContent.TileType<ForjaNordicaTile>(), ModContent.TileType<ForjaRunicaTile>() };
		protected override Color Mapa => new Color(130, 210, 240);
		protected override Vector3 Luz => new Vector3(0.35f, 0.65f, 0.9f);
		protected override int Poeira => DustID.IceTorch;
		protected override int Faisca => DustID.IceTorch;
	}

	public class ForjaDeOdinTile : ForjaTile
	{
		protected override int[] Abaixo => new[] { ModContent.TileType<ForjaNordicaTile>(), ModContent.TileType<ForjaRunicaTile>(), ModContent.TileType<ForjaGlacialTile>() };
		protected override Color Mapa => new Color(230, 185, 60);
		protected override Vector3 Luz => new Vector3(0.95f, 0.8f, 0.4f);
		protected override int Poeira => DustID.GoldCoin;
		protected override int Faisca => DustID.YellowTorch;
	}
}
