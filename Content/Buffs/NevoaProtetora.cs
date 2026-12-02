using EcosDoAbismo.Content.Items.Armor.NevoaRubra;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
    public class NevoaProtetora : ModBuff
    {
        public override void SetStaticDefaults() => Main.buffNoSave[Type] = true;

        public override void Update(Player player, ref int buffIndex) {
            // Buffs podem atualizar antes de UpdateArmorSet: consultar os slots
            // evita depender de uma flag que ResetEffects acabou de limpar.
            if (player.armor[0].type != ModContent.ItemType<ElmoDaNevoaRubra>() ||
                player.armor[1].type != ModContent.ItemType<PeitoralDaNevoaRubra>() ||
                player.armor[2].type != ModContent.ItemType<GrevasDaNevoaRubra>())
                return;
            player.endurance += 0.10f;
            player.moveSpeed += 0.20f;
            if (Main.dedServ)
                return;
            Lighting.AddLight(player.Center, 0.28f, 0.025f, 0.035f);
            if (Main.rand.NextBool(3)) {
                Dust mist = Dust.NewDustPerfect(player.Center + Main.rand.NextVector2Circular(19f, 26f),
                    DustID.RedTorch, new Vector2(-player.velocity.X * 0.12f, -0.8f), 130, default, 0.85f);
                mist.noGravity = true;
            }
        }
    }
}
