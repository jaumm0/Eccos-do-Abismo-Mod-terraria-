using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.BossItems
{
	/// <summary>
	/// Oferenda Celestial: uma mandala de oração condensada. Girá-la acima da
	/// cabeça chama o Buda Celestial — a serenidade que julga o mérito da fé.
	/// </summary>
	public class OferendaCelestial : ModItem
	{
		public override void SetStaticDefaults() {
			// Spawner não-consumível (convenção de chefes): pesquisa pede 1 cópia.
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 28;
			Item.maxStack = 1;
			Item.consumable = false;

			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 30;
			Item.useAnimation = 30;

			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(gold: 3);
			Item.UseSound = SoundID.Item4;
		}

		public override bool CanUseItem(Player player) {
			return true; // a validação acontece em UseItem — com FEEDBACK do que falta
		}

		public override bool? UseItem(Player player) {
			// Invocável em qualquer progresso (também em ambiente de teste).
			// O único bloqueio é o chefe já estar vivo — e nesse caso o jogo avisa.
			if (NPC.AnyNPCs(ModContent.NPCType<BudaCelestial>())) {
				SayBlocked(player, Language.GetTextValue("Mods.EcosDoAbismo.Misc.OferendaJaAtivo"));
				return false;
			}

			if (Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<BudaCelestial>());
			}
			// Cerimônia visual: luz dourada — a assinatura do Buda.
			Fx.SummonRitual(player.Center, new Color(255, 220, 120), DustID.GoldCoin);
			return true;
		}

		private static void SayBlocked(Player player, string text) {
			// O item só é usado pelo jogador local (single ou cliente MP) —
			// Main.NewText mostra a mensagem para quem tentou invocar.
			Main.NewText(text, Palette.BossDowned);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(12)
				.AddIngredient<SedaDoVazio>(8)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}