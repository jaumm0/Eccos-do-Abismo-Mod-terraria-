using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.NPCs.Bosses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Selo do Guardião: invoca o Guardião Esquecido. Quebrado com pedaços de
	/// energia do Vazio — os Guardiões respondem a essa chamada.
	/// </summary>
	public class SeloDoGuardiao : ModItem
	{
		public override void SetStaticDefaults() {
			// Spawner não-consumível (convenção de chefes): pesquisa pede 1 cópia.
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 30;
			Item.maxStack = 1;
			Item.consumable = false;

			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 30;
			Item.useAnimation = 30;

			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 1);
			Item.UseSound = SoundID.Item4;
		}

		public override bool CanUseItem(Player player) {
			// O Guardiao é o PRIMEIRO chefe do mod: sem exigência de hardmode.
			// Apenas um por vez.
			return !NPC.AnyNPCs(ModContent.NPCType<GuardiaoEsquecido>());
		}

		public override bool? UseItem(Player player) {
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<GuardiaoEsquecido>());
			}
			// Cerimônia visual: cristal frio — a assinatura do sentinela.
			Fx.SummonRitual(player.Center, Palette.Crystal, DustID.BlueCrystalShard);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(6)
				.AddIngredient<PedraAbissal>(4)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}