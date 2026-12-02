using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.Globals
{
	/// <summary>
	/// FX de morte compartilhados: qualquer NPC do mod morre com uma nuvem
	/// de partícula proporcional ao próprio tamanho + shake leve. Categorias
	/// de material pedem flavor próprio — sobrescrita pontual em cada ModNPC via
	/// <see cref="DeathFXDustType"/>.
	/// </summary>
	public class EcosGlobalNPC : GlobalNPC
	{
		/// <summary>Dust usado na morte de cada NPC (default: energia do Vazio).</summary>
		public override bool InstancePerEntity => true;

		/// <summary>Substitua para mudar o FX de morte deste NPC (ex.: pedra para o Guardião).</summary>
		public int DeathFXDustType { get; set; } = DustID.Demonite;

		public override void OnKill(NPC npc) {
			// Identidade por facção (revisão visual v1.0): NPC do mod com facção
			// registrada morre na cor da própria facção; resto usa o dust local
			// (o mesmo comportamento de antes para vanilla e inimigos comuns).
			int dust = (npc.ModNPC != null) ? Faction.NpcDust(npc) : DeathFXDustType;
			Fx.DeathCloud(npc.Center, npc.width, npc.height, dust);

			// Linha evolutiva das quests: abates creditáveis.
			QuestSystem.NotifyKill(npc);

			// Noite do Vazio: abates de superficie alimentam o progresso do evento.
			if (VoidNightSystem.voidNightActive
				&& npc.Center.Y / 16f < Main.worldSurface
				&& Main.player[Main.myPlayer].active) {
				VoidNightSystem.CreditSurfaceKill(Main.player[Main.myPlayer]);
			}
		}
	}
}