using System;
using EcosDoAbismo.Content.Subworlds;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Systems
{
	/// <summary>
	/// Arena Rúnica: desenha a pintura do João no mundo (logo depois das paredes, antes dos blocos, NPCs e jogador,
	/// então tudo acontece na frente dela e ela acompanha o zoom), dá a luz azulada da aurora, faz as chamas azuis
	/// dos braseiros soltarem brilho e faíscas e não deixa monstros comuns aparecerem.
	/// </summary>
	public class ArenaRunicaSystem : ModSystem
	{
		private static Asset<Texture2D> pintura;

		public static bool Ativa => SubworldSystem.IsActive<ArenaRunicaSubworld>();

		// centro das chamas dos braseiros, em pixels da imagem
		private static readonly Vector2[] Chamas = {
			new(45, 240), new(330, 305), new(222, 566), new(395, 452), new(572, 452),
			new(1100, 452), new(1277, 452), new(1342, 305), new(1452, 566), new(1627, 240),
		};
		// pingos d'água / brilho das cachoeiras de gelo e dos cristais
		private static readonly Vector2[] Cristais = { new(120, 660), new(200, 850), new(1440, 850), new(1585, 660), new(836, 750) };

		public override void Load() {
			if (Main.dedServ) return;
			pintura = ModContent.Request<Texture2D>("EcosDoAbismo/Content/Subworlds/ArenaRunica");
			Terraria.On_Main.DoDraw_WallsAndBlacks += DesenhaArena;
		}

		public override void Unload() {
			pintura = null;
		}

		private static void DesenhaArena(Terraria.On_Main.orig_DoDraw_WallsAndBlacks orig, Main self) {
			orig(self);
			if (!Ativa || pintura == null) return;
			SpriteBatch sb = Main.spriteBatch;
			sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
			Vector2 onde = ArenaRunicaSubworld.Origem - Main.screenPosition;
			sb.Draw(pintura.Value, onde, null, Color.White, 0f, Vector2.Zero, ArenaRunicaSubworld.Escala, SpriteEffects.None, 0f);
			// as chamas pulsam: um brilho aditivo por cima de cada braseiro
			sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
			Texture2D brilho = Terraria.GameContent.TextureAssets.Extra[ExtrasID.SharpTears].Value;
			float t = Main.GlobalTimeWrappedHourly;
			for (int i = 0; i < Chamas.Length; i++) {
				Vector2 p = ArenaRunicaSubworld.Mundo(Chamas[i].X, Chamas[i].Y) - Main.screenPosition;
				float pulso = 0.55f + 0.25f * (float)System.Math.Sin(t * 7f + i * 1.7f) + 0.1f * (float)System.Math.Sin(t * 19f + i);
				Texture2D bola = Terraria.GameContent.TextureAssets.Extra[ExtrasID.ThePerfectGlow].Value;
				sb.Draw(bola, p, null, new Color(60, 140, 255) * (0.35f * pulso), 0f, bola.Size() / 2f, 1.6f + 0.2f * pulso, SpriteEffects.None, 0f);
				sb.Draw(brilho, p + new Vector2(0, -8), null, new Color(120, 200, 255) * (0.25f * pulso), 0f, brilho.Size() / 2f, new Vector2(0.5f, 0.9f + 0.3f * pulso), SpriteEffects.None, 0f);
			}
			sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
		}

		/// <summary>A câmera nunca sai da pintura (nem com zoom).</summary>
		public override void ModifyScreenPosition() {
			if (!Ativa) return;
			Vector2 tela = new(Main.screenWidth, Main.screenHeight);
			float z = Math.Max(0.1f, Main.GameViewMatrix.Zoom.X);
			Vector2 meia = tela / (2f * z);
			Vector2 centro = Main.screenPosition + tela / 2f;
			Vector2 ini = ArenaRunicaSubworld.Origem, fim = ArenaRunicaSubworld.Origem + ArenaRunicaSubworld.Tamanho;
			centro.X = ini.X + meia.X > fim.X - meia.X ? (ini.X + fim.X) / 2f : MathHelper.Clamp(centro.X, ini.X + meia.X, fim.X - meia.X);
			centro.Y = ini.Y + meia.Y > fim.Y - meia.Y ? (ini.Y + fim.Y) / 2f : MathHelper.Clamp(centro.Y, ini.Y + meia.Y, fim.Y - meia.Y);
			Main.screenPosition = centro - tela / 2f;
		}

		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
			if (!Ativa) return;
			tileColor = new Color(165, 180, 235);
			backgroundColor = new Color(60, 80, 150);
		}

		public override void PostUpdateEverything() {
			if (!Ativa) return;
			Main.raining = false; Main.maxRaining = 0f; Main.cloudAlpha = 0f;
			if (Main.dedServ) return;
			for (int i = 0; i < Chamas.Length; i++) {
				Vector2 p = ArenaRunicaSubworld.Mundo(Chamas[i].X, Chamas[i].Y);
				Lighting.AddLight(p, 0.25f, 0.55f, 1.1f);
				if (Main.rand.NextBool(5)) {
					Dust d = Dust.NewDustDirect(p - new Vector2(14, 10), 28, 16, DustID.IceTorch, 0f, -2.2f, 0, default, 1.4f);
					d.noGravity = true; d.velocity.X *= 0.3f;
				}
			}
			foreach (Vector2 c in Cristais) {
				Vector2 p = ArenaRunicaSubworld.Mundo(c.X, c.Y);
				Lighting.AddLight(p, 0.1f, 0.3f, 0.6f);
				if (Main.rand.NextBool(40)) {
					Dust d = Dust.NewDustDirect(p - new Vector2(30, 20), 60, 40, DustID.BlueCrystalShard, 0f, -0.4f, 0, default, 0.9f);
					d.noGravity = true; d.velocity *= 0.2f;
				}
			}
			// neve leve caindo
			if (Main.rand.NextBool(3)) {
				Vector2 p = Main.screenPosition + new Vector2(Main.rand.Next(Main.screenWidth), -10);
				Dust d = Dust.NewDustDirect(p, 4, 4, DustID.Snow, Main.windSpeedCurrent * 2f, 1.2f, 0, default, 0.8f);
				d.noGravity = true; d.velocity.Y = Main.rand.NextFloat(0.8f, 1.6f);
			}
		}
	}

	/// <summary>Nada de monstros comuns na arena: só o Pai de Todos.</summary>
	public class ArenaRunicaSpawns : GlobalNPC
	{
		public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
			if (ArenaRunicaSystem.Ativa) { spawnRate = int.MaxValue; maxSpawns = 0; }
		}
	}

	/// <summary>Música da arena enquanto o Odin não aparece.</summary>
	public class ArenaRunicaCena : ModSceneEffect
	{
		public override int Music => MusicID.Ice;
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
		public override bool IsSceneEffectActive(Player player) => ArenaRunicaSystem.Ativa;
	}
}
