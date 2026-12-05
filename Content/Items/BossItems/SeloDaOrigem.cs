using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Selo Da Origem: o último chamado. Só acende quando os três sentinelas
	/// caem — o Guardião, a Rainha e o Colosso mantinham a ferida fechada.
	/// </summary>
	public class SeloDaOrigem : ModItem
	{
		public override void SetStaticDefaults() {
			// Spawner não-consumível (convenção de chefes): pesquisa pede 1 cópia.
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 30;
			Item.maxStack = 1;
			Item.consumable = false;

			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 30;
			Item.useAnimation = 30;

			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(gold: 5);
			Item.UseSound = SoundID.Item4;
		}

		public override bool CanUseItem(Player player) {
			return Main.hardMode
				&& DownedBossSystem.downedGuardiao
				&& DownedBossSystem.downedRainha
				&& DownedBossSystem.downedColosso
				&& !NPC.AnyNPCs(ModContent.NPCType<AOrigem>());
		}

		public override bool? UseItem(Player player) {
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<AOrigem>());
			}
			// Cerimônia visual: a ferida antiga se abre — Vazio puro.
			Fx.SummonRitual(player.Center, Palette.VoidCore, DustID.Shadowflame);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDaOrigem>(12)
				.AddIngredient<PoDaChegada>(20)
				.AddIngredient<SedaDoVazio>(8)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}