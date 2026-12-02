using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.Frostbite
{
    // Calca do conjunto Frostbite: perneiras de gelo com botas forradas de pelo.
    [AutoloadEquip(EquipType.Legs)]
    public class CalcaFrostbite : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            // As perneiras cobrem as pernas: esconde a pele inferior vanilla.
            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.defense = 3;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 35);
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<Placeable.BiomaNordico.Frostbite>(12)
                .AddIngredient(ItemID.IceBlock, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}