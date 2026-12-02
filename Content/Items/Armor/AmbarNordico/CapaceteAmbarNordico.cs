using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Armor.AmbarNordico
{
    // Capacete do conjunto Ambar Nordico: coroa-helmo com chifres forjada
    // em resina dourada — o "sol guardado" das pedras de ambar do bioma.
    [AutoloadEquip(EquipType.Head)]
    public class CapaceteAmbarNordico : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            // Elmo fechado com visor: a cabeca vanilla fica escondida sob a arte.
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
        }

        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.defense = 5;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 50);
        }

        // Conjunto: Peitoral + Calca (o capacete carrega a logica do bonus).
        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<PeitoralAmbarNordico>() &&
            legs.type == ModContent.ItemType<CalcaAmbarNordico>();

        public override void UpdateArmorSet(Player player) {
            player.setBonus = Language.GetTextValue("Mods.EcosDoAbismo.ArmorSetBonuses.AmbarNordico");
            // Upgrade do conjunto Frostbite: +3 de defesa, imunidade a resfriado
            // e, na neve, +15% de velocidade — o calor do ambar vence o frio.
            player.statDefense += 3;
            player.buffImmune[BuffID.Chilled] = true;
            if (player.ZoneSnow)
                player.moveSpeed += 0.15f;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<Placeable.BiomaNordico.AmbarNordico>(12)
                .AddIngredient(ItemID.IceBlock, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}