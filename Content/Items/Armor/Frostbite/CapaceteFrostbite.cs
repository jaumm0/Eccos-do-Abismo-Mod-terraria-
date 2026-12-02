using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.Frostbite
{
    // Capacete do conjunto Frostbite: elmo fechado de gelo eterno do Bioma Nordico.
    [AutoloadEquip(EquipType.Head)]
    public class CapaceteFrostbite : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            // Elmo fechado (visor incluso): a cabeca vanilla fica escondida sob a arte.
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.defense = 4;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 30);
        }

        // Conjunto: Peitoral + Calca (o capacete carrega a logica do bonus).
        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<PeitoralFrostbite>() &&
            legs.type == ModContent.ItemType<CalcaFrostbite>();

        public override void UpdateArmorSet(Player player) {
            player.setBonus = Language.GetTextValue("Mods.EcosDoAbismo.ArmorSetBonuses.Frostbite");
            // Bonus simples: +2 de defesa; na neve, +10% de velocidade de movimento.
            player.statDefense += 2;
            if (player.ZoneSnow)
                player.moveSpeed += 0.10f;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<Placeable.BiomaNordico.Frostbite>(10)
                .AddIngredient(ItemID.IceBlock, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}