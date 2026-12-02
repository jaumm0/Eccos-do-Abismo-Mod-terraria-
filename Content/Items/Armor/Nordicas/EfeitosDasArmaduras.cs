using EcosDoAbismo.Content.Items.Lich.Armadura;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Graphics.Shaders;

namespace EcosDoAbismo.Content.Items.Armor.Nordicas
{
	// Efeitos das armaduras, no espírito das Chamas do Sol: as partes que brilham (olhos, crista, faixas das
	// pernas) ficam acesas mesmo no escuro (glowmask), o conjunto completo solta partículas do seu elemento,
	// ilumina em volta e deixa rastro quando você corre.

	/// <summary>Tabela: capacete/pernas (slot de equipamento) para a textura de brilho e a cor do elemento.</summary>
	public class BrilhoDasArmaduras : ModSystem
	{
		public static readonly Dictionary<int, Asset<Texture2D>> Cabeca = new(), Pernas = new();
		private static readonly (string pasta, string capacete, string pernas)[] Lista = {
			("Armor/Nordicas", "ElmoDeRubi", "GrevasDeRubi"), ("Armor/Nordicas", "DiademaGlacial", "BotasGlaciais"),
			("Armor/Nordicas", "ElmoDeEsmeralda", "PerneirasDeEsmeralda"), ("Armor/Nordicas", "ElmoRunico", "GrevasRunicas"),
			("Lich/Armadura", "CapuzDoLich", "CalcasDoLich"),
		};

		public override void PostSetupContent() {
			if (Main.dedServ) return;
			foreach (var (pasta, cap, per) in Lista) {
				Cabeca[EquipLoader.GetEquipSlot(Mod, cap, EquipType.Head)] = ModContent.Request<Texture2D>($"EcosDoAbismo/Content/Items/{pasta}/{cap}_Head_Glow");
				Pernas[EquipLoader.GetEquipSlot(Mod, per, EquipType.Legs)] = ModContent.Request<Texture2D>($"EcosDoAbismo/Content/Items/{pasta}/{per}_Legs_Glow");
			}
		}

		public override void Unload() { Cabeca.Clear(); Pernas.Clear(); }

		/// <summary>O brilho pulsa devagar, sempre aceso.</summary>
		public static Color Cor(PlayerDrawSet info) {
			float pulso = 0.85f + 0.15f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
			return Color.White * pulso * (1f - info.shadow);
		}
	}

	public class BrilhoCabeca : PlayerDrawLayer
	{
		public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Head);
		public override bool GetDefaultVisibility(PlayerDrawSet info) => BrilhoDasArmaduras.Cabeca.ContainsKey(info.drawPlayer.head);

		protected override void Draw(ref PlayerDrawSet info) {
			Player p = info.drawPlayer;
			Texture2D tex = BrilhoDasArmaduras.Cabeca[p.head].Value;
			Vector2 pos = info.helmetOffset + new Vector2((int)(info.Position.X - Main.screenPosition.X - p.bodyFrame.Width / 2 + p.width / 2),
				(int)(info.Position.Y - Main.screenPosition.Y + p.height - p.bodyFrame.Height + 4f)) + p.headPosition + info.headVect;
			info.DrawDataCache.Add(new DrawData(tex, pos, p.bodyFrame, BrilhoDasArmaduras.Cor(info), p.headRotation, info.headVect, 1f, info.playerEffect, 0) { shader = info.cHead });
		}
	}

	public class BrilhoPernas : PlayerDrawLayer
	{
		public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Leggings);
		public override bool GetDefaultVisibility(PlayerDrawSet info) => BrilhoDasArmaduras.Pernas.ContainsKey(info.drawPlayer.legs);

		protected override void Draw(ref PlayerDrawSet info) {
			Player p = info.drawPlayer;
			Texture2D tex = BrilhoDasArmaduras.Pernas[p.legs].Value;
			Vector2 pos = new Vector2((int)(info.Position.X - Main.screenPosition.X - p.legFrame.Width / 2 + p.width / 2),
				(int)(info.Position.Y - Main.screenPosition.Y + p.height - p.legFrame.Height + 4f)) + p.legPosition + info.legVect;
			info.DrawDataCache.Add(new DrawData(tex, pos, p.legFrame, BrilhoDasArmaduras.Cor(info), p.legRotation, info.legVect, 1f, info.playerEffect, 0) { shader = info.cLegs });
		}
	}

	/// <summary>Partículas, luz e rastro do conjunto completo.</summary>
	public class AuraDasArmaduras : ModPlayer
	{
		public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright) {
			if (drawInfo.shadow != 0f || Main.gamePaused) return;
			var mp = Player.GetModPlayer<ArmadurasNordicasPlayer>();
			bool lich = Player.GetModPlayer<FilacterioPlayer>().ativo;
			int d1, d2; Vector3 luz;
			if (mp.melee) { d1 = DustID.Torch; d2 = DustID.Torch; luz = new Vector3(0.9f, 0.4f, 0.1f); }
			else if (mp.mago) { d1 = DustID.IceTorch; d2 = DustID.Frost; luz = new Vector3(0.3f, 0.7f, 1f); }
			else if (mp.invocador) { d1 = DustID.GreenFairy; d2 = DustID.JungleSpore; luz = new Vector3(0.3f, 0.9f, 0.4f); }
			else if (mp.runico) { d1 = DustID.PurpleTorch; d2 = DustID.Shadowflame; luz = new Vector3(0.7f, 0.3f, 1f); }
			else if (lich) { d1 = DustID.BlueTorch; d2 = DustID.DungeonSpirit; luz = new Vector3(0.3f, 0.5f, 1.1f); }
			else return;

			Lighting.AddLight(Player.Center, luz * 0.5f);
			bool correndo = Player.velocity.Length() > 3f;
			// algumas fagulhas subindo do corpo, um pouco mais quando você corre
			if (Main.rand.NextBool(correndo ? 6 : 14)) {
				Vector2 at = Player.position + new Vector2(Main.rand.Next(Player.width), Main.rand.Next(Player.height));
				Dust d = Dust.NewDustPerfect(at, d1, new Vector2(-Player.velocity.X * 0.2f, -Main.rand.NextFloat(0.8f, 2.2f)), 100, default, Main.rand.NextFloat(0.7f, 1.05f));
				d.noGravity = true; d.shader = GameShaders.Armor.GetSecondaryShader(Player.cBody, Player);
			}
			// fiapos saindo da capa, atrás de você (só correndo)
			if (correndo && Main.rand.NextBool(9)) {
				Vector2 costas = Player.Center + new Vector2(-Player.direction * 10, Main.rand.Next(-10, 16));
				Dust d = Dust.NewDustPerfect(costas, d2, new Vector2(-Player.direction * Main.rand.NextFloat(0.5f, 2f), Main.rand.NextFloat(-1f, 0.2f)), 100, default, 0.85f);
				d.noGravity = true;
			}
		}

		public override void PostUpdateEquips() {
			var mp = Player.GetModPlayer<ArmadurasNordicasPlayer>();
			if (mp.melee || mp.mago || mp.invocador || mp.runico || Player.GetModPlayer<FilacterioPlayer>().ativo) {
				// rastro de sombras ao correr, como as armaduras do fim do jogo
				if (Player.velocity.Length() > 4f) Player.armorEffectDrawShadow = true;
				Player.armorEffectDrawOutlines = true;
			}
		}
	}
}
