using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.NevoaRubra
{
    [AutoloadEquip(EquipType.Head)]
    public class ElmoDaNevoaRubra : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.defense = 9;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void UpdateEquip(Player player) {
            player.statManaMax2 += 40;
            player.GetCritChance(DamageClass.Magic) += 6f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<PeitoralDaNevoaRubra>() &&
            legs.type == ModContent.ItemType<GrevasDaNevoaRubra>();

        public override void UpdateArmorSet(Player player) {
            player.setBonus = Language.GetTextValue("Mods.EcosDoAbismo.ArmorSetBonuses.NevoaRubra");
            player.GetModPlayer<NevoaRubraPlayer>().ConjuntoAtivo = true;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<Placeable.BiomaNordico.Frostbite>(12)
                .AddIngredient(ItemID.Ruby, 3).AddIngredient(ItemID.SoulofNight, 5)
                .AddTile(TileID.Anvils).Register();
        }
    }
}
