using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.NevoaRubra
{
    [AutoloadEquip(EquipType.Body)]
    public class PeitoralDaNevoaRubra : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ArmorIDs.Body.Sets.HidesTopSkin[Item.bodySlot] = true;
            ArmorIDs.Body.Sets.HidesArms[Item.bodySlot] = true;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.defense = 15;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 3);
        }

        public override void UpdateEquip(Player player) {
            player.GetDamage(DamageClass.Magic) += 0.12f;
            player.manaCost -= 0.08f;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<Placeable.BiomaNordico.Frostbite>(20)
                .AddIngredient(ItemID.Ruby, 5).AddIngredient(ItemID.SoulofNight, 8)
                .AddIngredient(ItemID.Silk, 10).AddTile(TileID.Anvils).Register();
        }
    }
}
