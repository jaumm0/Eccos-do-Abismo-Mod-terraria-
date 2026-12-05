using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.Projectiles.Dragao;
using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.NPCs.Bosses
{
	/// <summary>
	/// Dragão Rubro: o irmão gêmeo do Dragão de Jade, chamado na segunda fase. É o contrário dele em tudo:
	/// escamas carmesim e barriga escura no lugar de verde e creme, chifres virados para a frente, fogo e brasa
	/// no lugar de água e vento, vem por baixo quando o irmão vem por cima e dá as voltas no sentido contrário.
	///
	/// Golpes (espelhados): jato de fogo, rajada de bolas de fogo (rápidas, onde o irmão solta bolhas lentas),
	/// lâminas de brasa que freiam (as de vento aceleram), pilares de fogo que se abrem a partir do jogador
	/// (as ondas do irmão vêm de fora para dentro) e brasas que sobem do chão e caem (a chuva do irmão desce).
	/// </summary>
	[AutoloadBossHead]
	public class DragaoRubro : DragaoDeJade
	{
		public override bool Phase2 => true;
		protected override float Mirror => -1f;
		protected override bool Brasa => true;
		protected override LichSheet HeadSheet => DragaoSheets.CabecaRubra;
		protected override LichSheet ChargeSheet => DragaoSheets.CabecaRubraCarga;
		protected override LichSheet StripSheet => DragaoSheets.FaixaRubra;
		protected override LichSheet LegSheet => DragaoSheets.PataRubra;
		protected override LichSheet TipSheet => DragaoSheets.PontaRubra;
		protected override LichSheet PearlSheet => DragaoSheets.PerolaDeFogo;
		protected override string PearlPath => "EcosDoAbismo/Content/Projectiles/Dragao/PerolaDeFogo";
		protected override Vector3 Glow => new Vector3(0.9f, 0.4f, 0.12f);
		protected override int DustA => DustID.Torch;
		protected override int DustB => DustID.SolarFlare;
		protected override int BeamType => ModContent.ProjectileType<JatoDeFogo>();
		protected override int BladeType => ModContent.ProjectileType<LaminaDeBrasa>();
		protected override int SegBody => ModContent.NPCType<DragaoRubroCorpo>();
		protected override int SegLegs => ModContent.NPCType<DragaoRubroPatas>();
		protected override int SegTail => ModContent.NPCType<DragaoRubroCauda>();
		protected override int Twin => ModContent.NPCType<DragaoDeJade>();

		public override void SetDefaults() {
			base.SetDefaults();
			NPC.lifeMax = 14000;
			NPC.defense = 18;
			NPC.damage = 75;
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry) {
			entry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky);
			entry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.EcosDoAbismo.Bestiary.DragaoRubro"));
		}

		protected override void OnSpawned() {
			NPC.velocity = new Vector2(0, 10); // chega subindo por baixo, o contrário do irmão
			if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.8f, Volume = 1.3f }, NPC.Center);
		}

		/// <summary>Bolas de fogo: leques rápidos de três, onde o irmão solta bolhas lentas.</summary>
		protected override void DoShots(Player target) {
			float side = NPC.Center.X < target.Center.X ? -1 : 1;
			Steer(target.Center + new Vector2(side * 420, 260), 10f, 0.05f);
			if (Authority && Time >= 30 && Time <= 100 && Time % 24 == 0) {
				Vector2 aim = (target.Center - PearlPosition).SafeNormalize(Vector2.UnitY);
				for (int k = -1; k <= 1; k++)
					Projectile.NewProjectile(NPC.GetSource_FromAI(), PearlPosition, aim.RotatedBy(k * 0.22f) * 11f, ModContent.ProjectileType<BolaDeFogo>(), 26, 1f, Main.myPlayer);
			}
			if (!Main.dedServ && Time >= 30 && Time <= 100 && Time % 24 == 0) SoundEngine.PlaySound(SoundID.Item20, PearlPosition);
			if (Time >= 130) ChangeState(Chase);
		}

		/// <summary>Pilares de fogo: abrem-se do jogador para fora, nos dois sentidos (as ondas vêm de fora).</summary>
		protected override void DoGround(Player target) {
			Steer(target.Center + new Vector2(0, 380), 11f, 0.05f);
			if (Authority && Time >= 20 && Time <= 92 && (Time - 20) % 12 == 0) {
				int k = (Time - 20) / 12;
				foreach (int side in k == 0 ? new[] { 1 } : new[] { -1, 1 }) {
					Vector2 floor = FindFloor(target.Center.X + side * k * 130f, target.Bottom.Y - 200);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), floor, Vector2.Zero, ModContent.ProjectileType<PilarDeFogo>(), 30, 2f, Main.myPlayer);
				}
			}
			if (Time >= 140) ChangeState(Chase);
		}

		/// <summary>Brasas que sobem do chão e caem de volta (a chuva do irmão só desce).</summary>
		protected override void Rain(Player target) {
			if (!Authority || NPC.localAI[0] % 30 != 15) return;
			Vector2 at = target.Center + new Vector2(Main.rand.NextFloat(-600, 600), 560);
			Projectile.NewProjectile(NPC.GetSource_FromAI(), at, new Vector2(Main.rand.NextFloat(-2, 2), -17), ModContent.ProjectileType<BolaDeFogo>(), 20, 1f, Main.myPlayer, 1);
		}

		protected override void DeathFx() {
			Projectile.NewProjectile(NPC.GetSource_Death(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<ExplosaoDeFogo>(), 0, 0, Main.myPlayer);
			var body = Body();
			for (int i = 0; i < body.Count; i += 3)
				Projectile.NewProjectile(NPC.GetSource_Death(), body[i].Center, Vector2.Zero, ModContent.ProjectileType<ExplosaoDeFogo>(), 0, 0, Main.myPlayer, 0.5f);
			if (!Main.dedServ) Fx.Shake(14f);
		}
	}

	public class DragaoRubroCorpo : DragaoDeJadeCorpo { }

	public class DragaoRubroCauda : DragaoDeJadeCauda { }

	public class DragaoRubroPatas : DragaoDeJadePatas { }
}
