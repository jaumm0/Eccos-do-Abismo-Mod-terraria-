using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Tools
{
    // Picareta de gelo do conjunto Frostbite, feita com o minerio do Bioma Nordico.
    public class PicaretaFrostbite : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.pick = 55;          // tier entre ouro (55) e pesadelo (65)
            Item.axe = 0;            // sem poder de machado
            Item.damage = 9;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 40);
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<Placeable.BiomaNordico.Frostbite>(10)
                .AddIngredient(ItemID.IceBlock, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}