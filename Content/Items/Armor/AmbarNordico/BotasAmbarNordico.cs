using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.AmbarNordico
{
    // Botas de Ambar Nordico: ACESSORIO separado (nao faz parte do conjunto
    // de equip). Resina dourada nas solas — os passos ficam firmes e rapidos
    // mesmo no inverno nordico; nao tem sprite de equip (acessorio invisivel).
    public class BotasAmbarNordico : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.defense = 1;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 45);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.moveSpeed += 0.05f;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<Placeable.BiomaNordico.AmbarNordico>(10)
                .AddIngredient(ItemID.IceBlock, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}