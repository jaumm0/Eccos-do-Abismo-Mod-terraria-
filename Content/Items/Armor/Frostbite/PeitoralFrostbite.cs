using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.Frostbite
{
    // Peitoral do conjunto Frostbite: couraca de gelo com colar de pelo e ombreiras.
    [AutoloadEquip(EquipType.Body)]
    public class PeitoralFrostbite : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            // A armadura cobre tronco e bracos: esconde a pele vanilla.
            ArmorIDs.Body.Sets.HidesTopSkin[Item.bodySlot] = true;
            ArmorIDs.Body.Sets.HidesArms[Item.bodySlot] = true;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.defense = 5;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 45);
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<Placeable.BiomaNordico.Frostbite>(16)
                .AddIngredient(ItemID.IceBlock, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}