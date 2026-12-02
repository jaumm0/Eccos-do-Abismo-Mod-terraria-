using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.NevoaRubra
{
    [AutoloadEquip(EquipType.Legs)]
    public class GrevasDaNevoaRubra : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.defense = 10;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void UpdateEquip(Player player) => player.moveSpeed += 0.10f;

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<Placeable.BiomaNordico.Frostbite>(16)
                .AddIngredient(ItemID.Ruby, 4).AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.Anvils).Register();
        }
    }
}
