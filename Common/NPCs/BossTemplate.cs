using EcosDoAbismo.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Common.NPCs
{
	/// <summary>
	/// Base de todos os chefes do mod (MOD_ROADMAP §9). Deduplica o padrão
	/// estabelecido pelo Guardião Esquecido: máquina de estados em NPC.ai[],
	/// fail-safe contra trava, telegraphs em três estágios (charge → release →
	/// impact). Chefes novos herdam daqui; utilitários não impõem a estrutura —
	/// podem ser adotados por partes.
	/// </summary>
	public abstract class BossTemplate : ModNPC
	{
		// Slots de estado canônicos. Subclasses podem aumentar; nunca reuse um
		// slot ai[] para duas coisas no mesmo chefe.
		protected ref float BState => ref NPC.ai[0];
		protected ref float BTimer => ref NPC.ai[1];
		protected ref float BCounter => ref NPC.ai[2];
		protected ref float BSubTimer => ref NPC.ai[3];

		/// <summary>
		/// Troca de estado com reset de timers e sync de rede — o único caminho
		/// corruption-free para mudar de ataque.
		/// </summary>
		protected void ChangeState(float newState) {
			BState = newState;
			BTimer = 0f;
			BSubTimer = 0f;
			NPC.netUpdate = true;
		}

		/// <summary>
		/// Telegraph padrão: anel de energia + coluna ascendente por alguns
		/// segundos. Todo ataque de chefe começa com isto (§4.4).
		/// </summary>
		protected void TelegraphCharge(int dustType = DustID.Demonite, int ringCount = 18, float radius = 70f) {
			Fx.Ring(NPC.Center, radius, ringCount, dustType);
			if (Main.rand.NextBool(2))
				Fx.Telegraph(NPC.Bottom, NPC.width * 0.4f, 3, dustType);
		}

		/// <summary>Impacto padrão: burst + shake proporcional ao tamanho do chefe.</summary>
		protected void TelegraphImpact(int dustType = DustID.Demonite, int count = 20) {
			Fx.Burst(NPC.Center, NPC.width * 0.6f, count, dustType, 6f);
			Fx.Shake(MathHelper.Clamp(NPC.width * 0.06f, 2f, 8f));
		}

		/// <summary>
		/// Fail-safe universal: se um estado durar além de <paramref name="ticks"/>,
		/// volta a <paramref name="fallback"/>. Chamar no fim de cada estado.
		/// </summary>
		protected void GuardStall(float fallback, int ticks) {
			if (BTimer > ticks)
				ChangeState(fallback);
		}

		/// <summary>
		/// Comportamento comum quando o alvo está morto: aquieta e desaparece.
		/// Chamar no início do AI(); retorna true se o chefe deve sair.
		/// </summary>
		protected bool TryRetreatWhenTargetDead(Player player) {
			if (player.active && !player.dead)
				return false;

			NPC.velocity.X *= 0.95f;
			NPC.velocity.Y += 0.3f;
			NPC.timeLeft = 10;
			return true;
		}
	}
}