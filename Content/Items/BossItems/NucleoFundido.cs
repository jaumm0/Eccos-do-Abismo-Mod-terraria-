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
	/// Núcleo Fundido: coração de pedra e seda que imita o pulso das máquinas
	/// antigas. Acendê-lo é acordar o Colosso Abissal — e o bebê de pedra
	/// considera isso uma ofensa.
	/// </summary>
	public class NucleoFundido : ModItem
	{
		public override void SetStaticDefaults() {
			// Spawner não-consumível (convenção de chefes): pesquisa pede 1 cópia.
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 26;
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
			return Main.hardMode && !NPC.AnyNPCs(ModContent.NPCType<ColossoAbissal>());
		}

		public override bool? UseItem(Player player) {
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<ColossoAbissal>());
			}
			// Cerimônia visual: âmbar forjado — as forjas do Colosso reacendem.
			Fx.SummonRitual(player.Center, Palette.UiAmber, DustID.Stone);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<SedaDoVazio>(8)
				.AddIngredient<FragmentoDoVazio>(15)
				.AddIngredient<PedraAbissal>(5)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}