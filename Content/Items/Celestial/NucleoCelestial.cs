using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Celestial
{
    public class NucleoCelestial : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
        public override void SetDefaults() {
            Item.width = 26;
            Item.height = 36;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
        }
        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.statDefense += 4;
            player.GetDamage(DamageClass.Generic) += 0.08f;
            player.moveSpeed += 0.08f;
        }
    }
}
