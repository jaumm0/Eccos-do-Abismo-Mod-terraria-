using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.AmbarNordico
{
    // Peitoral do conjunto Ambar Nordico: couraca de resina dourada com
    // ombreiras de ouro e o emblema em V no peito.
    [AutoloadEquip(EquipType.Body)]
    public class PeitoralAmbarNordico : ModItem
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
            Item.defense = 6;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 80);
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<Placeable.BiomaNordico.AmbarNordico>(18)
                .AddIngredient(ItemID.IceBlock, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}