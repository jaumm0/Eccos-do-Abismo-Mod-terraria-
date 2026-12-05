using EcosDoAbismo.Content.Buffs;
using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
    public class NevoaRubraPlayer : ModPlayer
    {
        public bool ConjuntoAtivo;
        private int recarga;

        public override void ResetEffects() => ConjuntoAtivo = false;

        public override void PostUpdate() {
            // Retirar e recolocar a armadura não reinicia o intervalo.
            if (recarga > 0)
                recarga--;
            if (!ConjuntoAtivo)
                Player.ClearBuff(ModContent.BuffType<NevoaProtetora>());
        }

        public override void UpdateDead() => recarga = 0;

        public override void OnHurt(Player.HurtInfo info) {
            if (!ConjuntoAtivo || recarga > 0 || Player.whoAmI != Main.myPlayer || info.Damage <= 0)
                return;
            recarga = 20 * 60;
            Player.AddBuff(ModContent.BuffType<NevoaProtetora>(), 4 * 60);
        }
    }
}
