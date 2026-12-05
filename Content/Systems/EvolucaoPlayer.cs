using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EcosDoAbismo.Content.Systems
{
    /// <summary>
    /// Progressão do personagem: experiência por inimigos derrotados, pontos de
    /// evolução acumulados e o bônus de defesa escolhido. Vida e mana guardam os
    /// bônus aqui e entram via ModPlayer.ModifyMaxStats — o jogo zera
    /// statLifeMax/statManaMax a cada quadro e reconstrói esses valores a partir
    /// deste hook, então somar direto neles é apagado na hora.
    /// </summary>
    public class EvolucaoPlayer : ModPlayer
    {
        public int Experiencia;     // XP acumulado em direção ao próximo ponto
        public int PontosPendentes; // pontos de evolução disponíveis para gastar
        public int PontosGastos;    // quantos pontos já foram evoluídos (define a curva)
        public int VidaBonus;       // vida máxima extra escolhida nas evoluções
        public int ManaBonus;       // mana máxima extra escolhida nas evoluções
        public int DefesaBonus;     // defesa extra escolhida nas evoluções

        // Ganho de cada ponto de evolução — o comparativo da mini tela usa estes
        // valores (ex.: "100 » 110"). Ajuste aqui para rebalancear tudo de uma vez.
        public const int VidaPorPonto = 10;
        public const int ManaPorPonto = 10;
        public const int DefesaPorPonto = 2;

        // Curva gentil: 10 mortes para o primeiro ponto, +5 mortes por ponto ganho.
        public static int ExperienciaNecessaria(int pontosGanhos) => 10 + 5 * pontosGanhos;

        public int ExperienciaNecessaria() => ExperienciaNecessaria(PontosPendentes + PontosGastos);

        public void GanharExperiencia(int quantidade) => Experiencia += quantidade;

        public void EvoluirVida() {
            if (PontosPendentes <= 0)
                return;
            PontosPendentes--;
            PontosGastos++;
            VidaBonus += VidaPorPonto;
            // O novo máximo vale a partir do próximo quadro (quando o jogo
            // reconstrói statLifeMax via ModifyMaxStats), por isso o teto aqui
            // é o máximo atual + o ganho.
            Player.statLife = Math.Min(Player.statLife + VidaPorPonto, Player.statLifeMax + VidaPorPonto);
        }

        public void EvoluirMana() {
            if (PontosPendentes <= 0)
                return;
            PontosPendentes--;
            PontosGastos++;
            ManaBonus += ManaPorPonto;
            Player.statMana = Math.Min(Player.statMana + ManaPorPonto, Player.statManaMax + ManaPorPonto);
        }

        public void EvoluirDefesa() {
            if (PontosPendentes <= 0)
                return;
            PontosPendentes--;
            PontosGastos++;
            DefesaBonus += DefesaPorPonto;
        }

        // Vida e mana máximas: o jogo zera statLifeMax/statManaMax e chama este
        // hook a cada quadro (ResetEffects), somando o resultado de volta. Somar
        // direto nesses campos é sobrescrito por esse processo — o bônus tem de
        // ser declarado aqui.
        public override void ModifyMaxStats(out StatModifier health, out StatModifier mana) {
            base.ModifyMaxStats(out health, out mana);
            health.Flat += VidaBonus;
            mana.Flat += ManaBonus;
        }

        public override void PostUpdateMiscEffects() {
            // Converte XP em pontos disponíveis (a barra guarda o restante).
            while (Experiencia >= ExperienciaNecessaria()) {
                Experiencia -= ExperienciaNecessaria();
                PontosPendentes++;
                if (Player.whoAmI == Main.myPlayer && !Main.dedServ) {
                    SoundEngine.PlaySound(SoundID.Item4, Player.Center);
                    CombatText.NewText(Player.Hitbox, Color.Gold,
                        Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI.PontoDisponivel"));
                }
            }
            // Defesa não persiste no vanilla: reaplica o bônus escolhido a cada quadro.
            Player.statDefense += DefesaBonus;
        }

        public override void SaveData(TagCompound tag) {
            tag["experiencia"] = Experiencia;
            tag["pontosPendentes"] = PontosPendentes;
            tag["pontosGastos"] = PontosGastos;
            tag["vidaBonus"] = VidaBonus;
            tag["manaBonus"] = ManaBonus;
            tag["defesaBonus"] = DefesaBonus;
        }

        public override void LoadData(TagCompound tag) {
            Experiencia = tag.Get<int>("experiencia");
            PontosPendentes = tag.Get<int>("pontosPendentes");
            PontosGastos = tag.Get<int>("pontosGastos");
            VidaBonus = tag.Get<int>("vidaBonus");
            ManaBonus = tag.Get<int>("manaBonus");
            DefesaBonus = tag.Get<int>("defesaBonus");
        }
    }
}