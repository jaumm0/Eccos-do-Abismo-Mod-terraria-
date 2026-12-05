using EcosDoAbismo.Content.Projectiles.Hrodvitnir;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Hrodvitnir
{
    public class QuebraGeada : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
        public override void SetDefaults() {
            Item.width = Item.height = 48;
            Item.damage = 30;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 6;
            Item.useTime = Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.axe = 14;
            Item.shoot = ModContent.ProjectileType<LascaRunica>();
            Item.shootSpeed = 11;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold:1);
        }
    }
}
