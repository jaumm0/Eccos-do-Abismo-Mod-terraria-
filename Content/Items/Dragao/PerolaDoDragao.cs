using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Dragao
{
	/// <summary>Pérola do Dragão: invoca o Dragão de Jade. Não é consumida.</summary>
	public class PerolaDoDragao : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
			ItemID.Sets.SortingPriorityBossSpawns[Type] = 13;
		}

		public override void SetDefaults() {
			Item.width = Item.height = 34;
			Item.maxStack = 1;
			Item.useTime = Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Roar;
		}

		public override bool CanUseItem(Player player) =>
			!NPC.AnyNPCs(ModContent.NPCType<NPCs.Bosses.DragaoDeJade>());

		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer) {
				int type = ModContent.NPCType<NPCs.Bosses.DragaoDeJade>();
				if (Main.netMode == NetmodeID.SinglePlayer) NPC.SpawnOnPlayer(player.whoAmI, type);
				else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
			}
			return true;
		}

		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ItemID.Emerald, 10).AddIngredient(ItemID.FallenStar, 5)
			.AddIngredient(ItemID.Feather, 3).AddTile(TileID.Anvils).Register();
	}
}
