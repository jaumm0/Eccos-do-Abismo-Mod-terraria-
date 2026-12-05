using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Lich
{
    /// <summary>Filactério Arcano: invoca o Lich Arcano. Não é consumido.</summary>
    public class FilacterioArcano : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults() {
            Item.width = Item.height = 32;
            Item.maxStack = 1;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Roar;
        }

        public override bool CanUseItem(Player player) =>
            !NPC.AnyNPCs(ModContent.NPCType<NPCs.Bosses.LichArcano>());

        public override bool? UseItem(Player player) {
            if (player.whoAmI == Main.myPlayer) {
                int type = ModContent.NPCType<NPCs.Bosses.LichArcano>();
                if (Main.netMode == NetmodeID.SinglePlayer) NPC.SpawnOnPlayer(player.whoAmI, type);
                else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }
            return true;
        }

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.Bone, 20).AddIngredient(ItemID.Sapphire, 5)
            .AddIngredient(ItemID.FallenStar, 3).AddTile(TileID.Anvils).Register();
    }
}
