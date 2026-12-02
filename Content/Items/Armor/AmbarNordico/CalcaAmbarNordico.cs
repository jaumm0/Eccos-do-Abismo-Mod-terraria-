using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.AmbarNordico
{
    // Calca do conjunto Ambar Nordico: perneiras com cinto em V de ouro.
    [AutoloadEquip(EquipType.Legs)]
    public class CalcaAmbarNordico : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            // As perneiras cobrem as pernas: esconde a pele inferior vanilla.
            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.defense = 4;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 60);
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<Placeable.BiomaNordico.AmbarNordico>(14)
                .AddIngredient(ItemID.IceBlock, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}