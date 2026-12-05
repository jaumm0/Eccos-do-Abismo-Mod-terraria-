using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.NPCs.Bosses;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Lich
{
	/// <summary>Faísca de impacto azul (míssil e estrela). Só visual.</summary>
	public class ImpactoArcano : LichVfx
	{
		protected override LichSheet Sheet => LichSheets.ImpactoArcano;
	}

	/// <summary>Explosão de runas da passagem para a fase 2. Só visual.</summary>
	public class ExplosaoRunica : LichVfx
	{
		protected override LichSheet Sheet => LichSheets.ExplosaoRunica;
		protected override Vector3 LightColor => new Vector3(0.3f, 0.6f, 1.2f);
	}

	/// <summary>Morte do Lich: um buraco negro engole o corpo e estoura. Só visual.</summary>
	public class MorteDoLich : LichVfx
	{
		protected override LichSheet Sheet => LichSheets.MorteDoLich;
		protected override Vector3 LightColor => new Vector3(0.3f, 0.55f, 1.2f);

		protected override void OnTick() {
			// 0,52 s: a esfera negra surge (REL do dark-explosion); 1,84 s: ela estoura.
			if (Main.dedServ) return;
			if ((int)Age == 31) { Fx.Shake(10f); SoundEngine.PlaySound(SoundID.Item14, Projectile.Center); }
			if ((int)Age == 110) { Fx.Shake(6f); SoundEngine.PlaySound(SoundID.Item62, Projectile.Center); }
		}
	}

	/// <summary>
	/// Mãos sombrias: braços saem de uma poça no chão (centro = chão). Machucam só enquanto
	/// estão erguidos (0,35 s a 2,0 s); a poça que abre antes é o aviso.
	/// </summary>
	public class MaosSombrias : LichVfx
	{
		protected override LichSheet Sheet => LichSheets.MaosSombrias;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.hostile = true;
		}

		protected override bool Hurts => Age >= 21 && Age <= 120;
		protected override Rectangle HurtBox => new Rectangle((int)Projectile.Center.X - 84, (int)Projectile.Center.Y - 130, 168, 130);

		protected override void OnTick() {
			if (!Main.dedServ && (int)Age == 18) SoundEngine.PlaySound(SoundID.NPCDeath13, Projectile.Center);
		}
	}

	/// <summary>
	/// Raio arcano: um selo carrega no chão por 0,76 s (o aviso) e o raio cai nele. Machuca numa
	/// coluna estreita enquanto os três golpes do raio estão no ar (0,76 s a 1,45 s).
	/// </summary>
	public class RaioArcano : LichVfx
	{
		protected override LichSheet Sheet => LichSheets.RaioArcano;
		protected override Vector3 LightColor => Age >= 45 && Age <= 90 ? new Vector3(0.6f, 1f, 1.6f) : new Vector3(0.1f, 0.25f, 0.6f);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.hostile = true;
		}

		protected override bool Hurts => Age >= 46 && Age <= 87;
		protected override Rectangle HurtBox => new Rectangle((int)Projectile.Center.X - 30, (int)Projectile.Center.Y - 460, 60, 470);

		protected override void OnTick() {
			if (Main.dedServ) return;
			if ((int)Age == 2) SoundEngine.PlaySound(SoundID.Item8, Projectile.Center);
			if ((int)Age == 46) { SoundEngine.PlaySound(SoundID.Item122, Projectile.Center); Fx.Shake(6f); }
		}
	}

	/// <summary>
	/// Portal de invocação no chão: abre, arrota fumaça e, no estouro (1,0 s), cospe duas
	/// Caveiras Arcanas. O portal em si não machuca.
	/// </summary>
	public class PortalArcano : LichVfx
	{
		protected override LichSheet Sheet => LichSheets.PortalArcano;
		public const int MaxCaveiras = 5;

		protected override void OnTick() {
			if ((int)Age == 1 && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item113, Projectile.Center);
			if ((int)Age != 60 || Main.netMode == NetmodeID.MultiplayerClient) return;
			int type = ModContent.NPCType<CaveiraArcana>();
			for (int i = 0; i < 2 && NPC.CountNPCS(type) < MaxCaveiras; i++) {
				int idx = NPC.NewNPC(Projectile.GetSource_FromAI(), (int)Projectile.Center.X + (i == 0 ? -20 : 24), (int)Projectile.Center.Y - 40, type);
				if (idx < Main.maxNPCs) {
					Main.npc[idx].velocity = new Vector2(i == 0 ? -2f : 2f, -6f);
					if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: idx);
				}
			}
		}
	}
}
