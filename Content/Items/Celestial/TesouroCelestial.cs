using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Celestial
{
    public class TesouroCelestial : ModItem
    {
        public override void SetStaticDefaults() {
            ItemID.Sets.BossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
        }
        public override void SetDefaults() {
            Item.width = 40;
            Item.height = 42;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.expert = true;
            Item.rare = ItemRarityID.Expert;
        }
        public override bool CanRightClick() => true;
        public override void ModifyItemLoot(ItemLoot itemLoot) {
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<NucleoCelestial>()));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FragmentoDaIluminacao>(), 1, 25, 35));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<NPCs.Bosses.GuardiaoCelestial>()));
        }
    }
}
