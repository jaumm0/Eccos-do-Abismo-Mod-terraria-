using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
    /// <summary>
    /// Experiência por abate, proporcional à força do inimigo: quanto mais vida
    /// ele tem, mais XP rende — chefes pagam ainda mais. Alvos de treino,
    /// moradores e NPCs amigáveis não contam.
    /// </summary>
    public class EvolucaoGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc) {
            if (npc.type == NPCID.TargetDummy || npc.townNPC || npc.friendly)
                return;
            if (npc.lastInteraction < 0 || npc.lastInteraction >= Main.maxPlayers)
                return;
            Player jogador = Main.player[npc.lastInteraction];
            if (jogador.active)
                jogador.GetModPlayer<EvolucaoPlayer>().GanharExperiencia(ExperienciaPorNPC(npc));
        }

        /// <summary>
        /// XP pela força do inimigo (vida máxima). A raiz quadrada mantém os
        /// saltos suaves entre "eras" — limo 14 de vida → 1 XP, zumbi 45 → 2,
        /// esqueleto 80 → 3, Olho 2800 → 14, Carnificina 8000 → 23,
        /// Plantera 30000 → 44. Chefes rendem 50% a mais.
        /// </summary>
        public static int ExperienciaPorNPC(NPC npc) {
            int xp = 1 + (int)Math.Sqrt(npc.lifeMax) / 4;
            if (npc.boss)
                xp += xp / 2;
            return xp;
        }
    }
}