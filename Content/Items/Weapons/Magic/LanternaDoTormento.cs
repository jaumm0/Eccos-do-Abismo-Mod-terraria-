using EcosDoAbismo.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Magic
{
    public class LanternaDoTormento : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 44;
            Item.damage = 32;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 6;
            Item.knockBack = 2f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = Item.useAnimation = 24;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<PortalDoTormento>();
            Item.shootSpeed = 1f;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 2);
            Item.UseSound = SoundID.Item8;
        }

        public override bool CanUseItem(Player player) =>
            player.ownedProjectileCounts[Item.shoot] == 0;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.WaterCandle)
                .AddIngredient(ItemID.Bone, 30)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
