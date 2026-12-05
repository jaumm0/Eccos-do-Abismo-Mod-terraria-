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
	/// Chamado da Rainha: ninho instável feito de fragmentos e pedra abissal.
	/// As larvas ao redor berram pela mãe — a Rainha do Vazio atende.
	/// </summary>
	public class ChamadoDaRainha : ModItem
	{
		public override void SetStaticDefaults() {
			// Spawner não-consumível (convenção de chefes): pesquisa pede 1 cópia.
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 28;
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
			return Main.hardMode && !NPC.AnyNPCs(ModContent.NPCType<RainhaDoVazio>());
		}

		public override bool? UseItem(Player player) {
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<RainhaDoVazio>());
			}
			// Cerimônia visual: seda pálida — a Rainha tece a própria chegada.
			Fx.SummonRitual(player.Center, Palette.RainhaIvory, DustID.Web);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(10)
				.AddIngredient<PedraAbissal>(8)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}