using EcosDoAbismo.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// Eco do Jogador: a assinatura do set final. Enquanto a Armadura do Eco
	/// está completa, todo golpe pode ecoar — um Eco Golpe fantasma persegue
	/// o alvo com dano reduzido.
	/// </summary>
	public class EcoPlayer : ModPlayer
	{
		/// <summary>O set completo da Armadura do Eco está ativo?</summary>
		public bool EchoSetBonus;

		public override void ResetEffects() {
			EchoSetBonus = false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (!EchoSetBonus)
				return;

			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			// 20% de chance: o golpe ecoa, fantasma do golpe anterior.
			if (Main.rand.NextBool(5) && damageDone > 0) {
				int echoDamage = (int)(damageDone * 0.45f);
				if (echoDamage < 1)
					return;

				Vector2 echoVel = new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-2.5f, -0.5f));
				Projectile.NewProjectile(Player.GetSource_FromThis(), target.Center, echoVel,
					ModContent.ProjectileType<EcoGolpe>(), echoDamage, 0f, Player.whoAmI);

				Dust.NewDustPerfect(target.Center, DustID.Shadowflame, Vector2.Zero, 90, default, 1.3f);
			}
		}
	}
}