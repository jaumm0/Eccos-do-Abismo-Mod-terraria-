using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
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
	/// Fragmento Psíquico: invoca ZHYROS, O DRAGÃO PSIÔNICO. Um estilhaço do
	/// próprio psi do dragão — quebrá-lo grita um nome na Corrupção Profunda,
	/// e o Vazio responde.
	/// </summary>
	public class FragmentoPsiquico : ModItem
	{
		public override void SetStaticDefaults() {
			// Spawner não-consumível (convenção de chefes): pesquisa pede 1 cópia.
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = 1;
			Item.consumable = false;

			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 30;
			Item.useAnimation = 30;

			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
			Item.UseSound = SoundID.Item4;
		}

		public override bool CanUseItem(Player player) {
			// Apenas um Zhyros por vez.
			return !NPC.AnyNPCs(ModContent.NPCType<Zhyros>());
		}

		public override bool? UseItem(Player player) {
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Zhyros>());
			}
			// Cerimônia visual: psi do dragão — a assinatura é o MAGENTA do núcleo.
			Fx.SummonRitual(player.Center, new Color(200, 100, 255), DustID.PurpleCrystalShard);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(12)
				.AddIngredient<VidroVivo>(6)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}