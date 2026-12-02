using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;

namespace EcosDoAbismo.Common.Effects
{
	/// <summary>
	/// Facade de efeitos do mod. Todo efeito "de clique" (impacto, telegraph,
	/// morte, portal) nasce aqui — assim o tuning e pooling centralizam num só
	/// lugar. Usa Dust vanilla (já pooled) sob orçamento: o chamador decide quanto.
	/// </summary>
	public static class Fx
	{
		/// <summary>Shake de tela (pass-through para <see cref="ScreenShaker"/> no lado cliente).</summary>
		public static void Shake(float amount) {
			if (Main.netMode != Terraria.ID.NetmodeID.Server)
				ScreenShaker.Shake(amount);
		}

		/// <summary>
		/// Explosão radial de poeira — impacto padrão (tiro, morte, colisão).
		/// </summary>
		/// <param name="center">Centro do efeito.</param>
		/// <param name="radius">Raio em pixels da área de spawn.</param>
		/// <param name="count">Quantidade de partículas (orçamento).</param>
		/// <param name="dustType">Tipo de Dust (default: energia do Vazio).</param>
		/// <param name="speed">Velocidade máxima de espalhamento.</param>
		public static void Burst(Vector2 center, float radius, int count,
			int dustType = Terraria.ID.DustID.Demonite, float speed = 4f) {

			int half = (int)radius;
			for (int i = 0; i < count; i++) {
				Dust d = Dust.NewDustPerfect(center, dustType,
					Main.rand.NextVector2Circular(speed, speed), 120, default, Main.rand.NextFloat(0.8f, 1.6f));
				d.noGravity = true;
			}
		}

		/// <summary>
		/// Anel de partículas (expande ao redor de um ponto) — o telegraph característico
		/// de ataques de chefe (MOD_ROADMAP §4.4: charge → release → impact).
		/// </summary>
		/// <param name="center">Centro do anel.</param>
		/// <param name="radius">Raio do anel em pixels.</param>
		/// <param name="count">Partículas no anel.</param>
		/// <param name="dustType">Tipo de Dust.</param>
		/// <param name="outwardSpeed">Velocidade de expansão (0 = anel estático).</param>
		public static void Ring(Vector2 center, float radius, int count,
			int dustType = Terraria.ID.DustID.Demonite, float outwardSpeed = 0f) {

			for (int i = 0; i < count; i++) {
				Vector2 dir = ((float)i / count * MathHelper.TwoPi).ToRotationVector2();
				Vector2 offset = dir * radius;
				Dust d = Dust.NewDustPerfect(center + offset, dustType, dir * outwardSpeed, 120, default, 1.2f);
				d.noGravity = true;
			}
		}

		/// <summary>
		/// Coluna de partículas subindo — "carregando energia" antes de um golpe.
		/// </summary>
		public static void Telegraph(Vector2 bottom, float width, int count,
			int dustType = Terraria.ID.DustID.Demonite) {

			for (int i = 0; i < count; i++) {
				Vector2 pos = bottom + new Vector2(Main.rand.NextFloat(-width, width), Main.rand.NextFloat(-4f, 0f));
				Dust d = Dust.NewDustPerfect(pos, dustType,
					new Vector2(0f, Main.rand.NextFloat(-3f, -1.2f)), 150, default, Main.rand.NextFloat(0.9f, 1.5f));
				d.noGravity = true;
			}
		}

		/// <summary>
		/// FX de morte escalonado pelo tamanho do NPC (usado por <see cref="Common.Globals.EcosGlobalNPC"/>).
		/// </summary>
		/// <summary>
	/// Destruição leve de terreno no impacto de um golpe pesado: mata os tiles
	/// sólidos de um DISCO pequeno (cratera de borda irregular, nunca um
	/// quadrado cheio) e solta poeira de pedra. Autoridade de mundo: não roda
	/// no cliente (em servidor, a área alterada é sincronizada).
	/// </summary>
	/// <param name="center">Ponto do impacto, em pixels de mundo.</param>
	/// <param name="radiusTiles">Raio da cratera, em tiles.</param>
	public static void CraterDamage(Vector2 center, int radiusTiles) {
		if (Main.netMode == Terraria.ID.NetmodeID.MultiplayerClient)
			return;

		int cx = (int)(center.X / 16f);
		int cy = (int)(center.Y / 16f);
		int r = radiusTiles;
		int r2 = r * r;

		for (int x = cx - r; x <= cx + r; x++) {
			for (int y = cy - r; y <= cy + r; y++) {
				if (!WorldGen.InWorld(x, y, 15))
					continue;

				int dx = x - cx;
				int dy = y - cy;
				float dist2 = dx * dx + dy * dy;
				if (dist2 > r2)
					continue; // disco, não quadrado — borda irregular

				Tile tile = Main.tile[x, y];
				if (tile == null || !tile.HasTile || !Main.tileSolid[tile.TileType])
					continue;

				// "Leve": a borda do disco cede só às vezes — o centro sempre.
				bool borda = dist2 > (r - 1) * (r - 1);
				if (borda && !Main.rand.NextBool(2))
					continue;

				WorldGen.KillTile(x, y, false, false, Main.rand.NextBool(3)); // 1/3 não dropa item
				if (tile.HasTile)
					WorldGen.KillTile(x, y); // segunda passada: tiles duros cedem
			}
		}

		if (Main.netMode == Terraria.ID.NetmodeID.Server)
			Terraria.NetMessage.SendTileSquare(-1, cx - r, cy - r, r * 2 + 1, r * 2 + 1, Terraria.ID.TileChangeType.None);

		// Feedback: poeira de pedra erguendo do chão que cedeu.
		Vector2 basePos = new Vector2(cx * 16f, cy * 16f);
		int side = r * 16;
		for (int i = 0; i < 10; i++) {
			Dust.NewDust(basePos - new Vector2(side, side), side * 2, side * 2, Terraria.ID.DustID.Stone,
				Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-2.5f, -0.5f));
		}
	}

	public static void DeathCloud(Vector2 center, int width, int height, int dustType = Terraria.ID.DustID.Demonite) {
			int budget = System.Math.Min(30, 8 + (width + height) / 8);
			Burst(center, System.Math.Max(width, height) * 0.5f, budget, dustType, 5f);
			Shake(System.Math.Min(10f, 2f + (width + height) / 30f));
		}

		/// <summary>
		/// Cerimônia de invocação de chefe: flash vertical, duplo anel, burst
		/// elemental e o rugido padrão. Recebe a cor-identidade do boss para a
		/// "assinatura" visual da chamada (uma cor por facção, nunca roxo padrão).
		/// </summary>
		/// <param name="center">Posição do jogador (origem da chamada).</param>
		/// <param name="identity">Cor de identidade visual do boss.</param>
		/// <param name="dustType">Dust elementário do tema do boss.</param>
		public static void SummonRitual(Vector2 center, Color identity, int dustType = Terraria.ID.DustID.Demonite) {
			// Leitura de "algo está subindo": colunas de energia no chão.
			Telegraph(center + new Vector2(0f, 20f), 30f, 16, dustType);

			// Duplo anel: expande e depois fecha — o mundo responde à chamada.
			Ring(center, 90f, 18, dustType, 2.5f);
			Ring(center, 46f, 14, dustType, -1.2f);
			Burst(center, 40f, 14, dustType, 3.5f);

			Shake(6f);
			SoundEngine.PlaySound(Terraria.ID.SoundID.Roar, center); // rugido padrão de invocação
		}
	}
}