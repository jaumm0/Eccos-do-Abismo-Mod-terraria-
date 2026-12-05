using EcosDoAbismo.Content.Subworlds;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Hrodvitnir
{
    public class SeloDoCarcereiro : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
        public override void SetDefaults() {
            Item.width = Item.height = 32;
            Item.maxStack = 1;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Roar;
        }
        public override bool CanUseItem(Player player) =>
            (player.ZoneSnow
                || SubworldSystem.IsActive<NiflvarSubworld>()
                // IsActive é comparação de tipo exato: o Interlúnio Nórdico
                // herda de InterlunioSubworld e precisa ser checado à parte.
                || SubworldSystem.IsActive<InterlunioNordicoSubworld>())
            && !NPC.AnyNPCs(ModContent.NPCType<NPCs.Bosses.Hrodvitnir>());
        public override bool? UseItem(Player player) {
            if (player.whoAmI == Main.myPlayer) {
                int type = ModContent.NPCType<NPCs.Bosses.Hrodvitnir>();
                if (Main.netMode == NetmodeID.SinglePlayer) NPC.SpawnOnPlayer(player.whoAmI,type);
                else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }
            return true;
        }
        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ItemID.IceBlock,30).AddIngredient(ItemID.Sapphire,5)
            .AddIngredient(ItemID.Bone,15).AddTile(TileID.Anvils).Register();
    }
}
