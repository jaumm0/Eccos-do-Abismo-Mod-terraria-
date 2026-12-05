using System.Collections.Generic;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.TownNPCs
{
	/// <summary>
	/// O Arqueólogo — NPC de vila do mod.
	///
	/// Aparece apos a derrota do Wall of Flesh e estuda as ruínas da civilizacao
	/// desaparecida. Conforme o jogador derrota os chefes, seus diálogos revelam
	/// novas partes da historia, e sua loja passa a vender materiais do Abismo.
	/// </summary>
	[AutoloadHead]
	public class Arqueologo : ModNPC
	{
		public const string ShopName = "Shop";

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 25;
		}

		public override void SetDefaults() {
			NPC.townNPC = true;
			NPC.friendly = true;

			NPC.width = 20;
			NPC.height = 38;
			NPC.aiStyle = NPCAIStyleID.Passive; // Passive — padrão de NPC de vila

			NPC.damage = 10;
			NPC.defense = 45;
			NPC.lifeMax = 250;
			NPC.knockBackResist = 0.5f;

			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		/// <summary>So se muda para a vila apos o Wall of Flesh cair (Hardmode).</summary>
		public override bool CanTownNPCSpawn(int numTownNPCs) {
			return Main.hardMode;
		}

		public override List<string> SetNPCNameList() {
			return new List<string> {
				"Dario",
				"Ismael",
				"Baltazar",
				"Otavio",
				"Socrates",
				"Rui"
			};
		}

		public override string GetChat() {
			// Diálogos que acompanham o progresso do jogador no mod.
			if (!Main.hardMode)
				return Language.GetTextValue("Mods.EcosDoAbismo.NPCs.Arqueologo.Dialogue.PreHardmode");

			string[] pool = DownedBossSystem.downedGuardiao
				? new string[] { "PostGuardiao1", "PostGuardiao2", "PostGuardiao3", "Generic1" }
				: new string[] { "Hardmode1", "Hardmode2", "Hardmode3", "Generic1", "Generic2" };

			string key = pool[Main.rand.Next(pool.Length)];
			return Language.GetTextValue($"Mods.EcosDoAbismo.NPCs.Arqueologo.Dialogue.{key}");
		}

		public override void SetChatButtons(ref string button, ref string button2) {
			button = Language.GetTextValue("Mods.EcosDoAbismo.NPCs.Arqueologo.ShopButton");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shop) {
			if (firstButton)
				shop = ShopName;
		}

		public override void AddShops() {
			new NPCShop(Type, ShopName)
				// Equipamentos de exploracao
				.Add(ItemID.DepthMeter)
				.Add(ItemID.Compass)
				.Add(ItemID.MagicMirror)
				.Add(ItemID.Torch)
				// Poções de exploracao
				.Add(ItemID.SpelunkerPotion)
				.Add(ItemID.HunterPotion)
				.Add(ItemID.MiningPotion)
				.Add(ItemID.RecallPotion)
				// Materiais do Abismo — so apos derrotar o Guardiao Esquecido
				.Add(ModContent.ItemType<FragmentoDoVazio>(),
					new Condition("Mods.EcosDoAbismo.Conditions.DownedGuardiao", () => DownedBossSystem.downedGuardiao))
				.Register();
		}
	}
}