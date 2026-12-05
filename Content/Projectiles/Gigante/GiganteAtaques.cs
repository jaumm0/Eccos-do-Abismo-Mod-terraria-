using System;
using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Content.NPCs.Bosses;
using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles.Gigante
{
	// Golpes do Gigante Nórdico. Toda a arte foi desenhada no pixelfx (src/fx/gelo3), no mesmo pixel 2x2 do corpo:
	// cristais facetados nítidos, sem fumaça. Cada folha tem a sua metade de brilho (_Luz), somada por cima do mundo.

	/// <summary>Base: toca uma folha do Gigante (pixels + brilho), com espera opcional antes de nascer.</summary>
	public abstract class GigVfx : ModProjectile
	{
		protected abstract LichSheet Folha { get; }
		/// <summary>Nome da PNG em Content/Projectiles/Gigante (sem _Luz).</summary>
		protected abstract string Arte { get; }
		public override string Texture => "EcosDoAbismo/Content/Projectiles/Gigante/" + Arte;

		/// <summary>Ticks desde que o efeito apareceu (depois da espera em ai[0]).</summary>
		protected float Age => Projectile.localAI[0];
		protected int Espera => (int)Projectile.ai[0];
		protected bool Visivel => Projectile.localAI[1] >= Espera;
		protected virtual bool Gira => false;
		protected virtual float Opacidade => 1f;
		protected virtual bool Hurts => false;
		protected virtual Rectangle HurtBox => Projectile.Hitbox;
		protected virtual Vector3 Luz => new Vector3(0.25f, 0.55f, 0.95f);
		protected virtual bool MorreNoFim => !Folha.Loop;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.hostile = true; Projectile.friendly = false;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.penetrate = -1; Projectile.timeLeft = 600;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Projectile.localAI[1]++;
			if (!Visivel) return;
			Projectile.localAI[0]++;
			if (Age == 1) Nasce();
			OnTick();
			if (MorreNoFim && Age >= Folha.LengthTicks) Projectile.Kill();
			if (!Main.dedServ) Lighting.AddLight(Projectile.Center, Luz * Opacidade);
		}
		protected virtual void Nasce() { }
		protected virtual void OnTick() { }

		public override bool CanHitPlayer(Player target) => Visivel && Hurts;
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Visivel && Hurts && HurtBox.Intersects(targetHitbox);
		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Frostburn2, 180);

		public static Texture2D Tex(string nome) => ModContent.Request<Texture2D>("EcosDoAbismo/Content/Projectiles/Gigante/" + nome).Value;

		/// <summary>Desenha uma folha do Gigante (pixels e brilho) em <paramref name="pos"/> (mundo).</summary>
		public static void Desenhar(string nome, LichSheet s, float age, Vector2 pos, float rot, float escala, float op, SpriteEffects fx = SpriteEffects.None) {
			Vector2 piv = s.Pivot;
			if ((fx & SpriteEffects.FlipHorizontally) != 0) piv.X = s.FW - piv.X;
			Rectangle src = s.Source(s.FrameAt(age));
			Main.EntitySpriteDraw(Tex(nome), pos - Main.screenPosition, src, Color.White * op, rot, piv, escala, fx);
			Main.EntitySpriteDraw(Tex(nome + "_Luz"), pos - Main.screenPosition, src, new Color(op, op, op, 0f), rot, piv, escala, fx);
		}

		public override bool PreDraw(ref Color lightColor) {
			if (!Visivel) return false;
			var fx = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Desenhar(Arte, Folha, Age, Projectile.Center, Gira ? Projectile.rotation : 0f, Projectile.scale, Opacidade, fx);
			return false;
		}

		/// <summary>Lascas de gelo (pó vanilla curto, sem névoa).</summary>
		protected void Lascas(int n, float vel, float escala = 1.1f) {
			for (int i = 0; i < n; i++) {
				var d = Dust.NewDustPerfect(Projectile.Center, DustID.Ice, Main.rand.NextVector2Circular(vel, vel) - new Vector2(0, 1.5f), 0, default, escala);
				d.noGravity = false;
			}
		}
	}

	// ------------------------------------------------------------------ Golpe Horizontal
	/// <summary>Meia-lua de gelo que voa reto. ai[0] = espera.</summary>
	public class Corte : GigVfx
	{
		protected override LichSheet Folha => GiganteSheets.MeiaLua;
		protected override string Arte => "GigMeiaLua";
		protected override bool Gira => true;
		protected override bool Hurts => Projectile.timeLeft > 8;
		protected override float Opacidade => Math.Min(1f, Projectile.timeLeft / 14f) * Math.Min(1f, Age / 3f);
		public override void SetDefaults() { base.SetDefaults(); Projectile.timeLeft = 130; }
		protected override Rectangle HurtBox {
			get {
				Vector2 c = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitX) * 20f * Projectile.scale;
				bool deitado = Math.Abs(Projectile.velocity.X) >= Math.Abs(Projectile.velocity.Y);
				int a = (int)(140 * Projectile.scale), l = (int)(50 * Projectile.scale);
				int w = deitado ? l : a, h = deitado ? a : l;
				return new Rectangle((int)c.X - w / 2, (int)c.Y - h / 2, w, h);
			}
		}
		protected override void Nasce() { if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.6f, Volume = 1.2f }, Projectile.Center); }
		protected override void OnTick() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity *= 1.012f;
		}
	}

	// ------------------------------------------------------------------ espinhos (Vertical, Investida, Salto, Invocação, Cataclismo)
	/// <summary>Espinhos de gelo. A folha já traz o aviso: uma rachadura acesa no chão por 21 ticks, depois os cristais
	/// sobem e quebram. Center = ponto do chão. ai[0] = espera em ticks.</summary>
	public class Espinho : GigVfx
	{
		protected override LichSheet Folha => GiganteSheets.Espinhos;
		protected override string Arte => "GigEspinhos";
		protected const int Sobe = 21, Quebra = 49;
		protected virtual int Altura => 100;
		protected virtual int Largura => 56;
		protected override bool Hurts => Projectile.damage > 0 && Age >= Sobe + 1 && Age < Quebra;
		protected override Rectangle HurtBox => new Rectangle((int)Projectile.Center.X - Largura / 2, (int)Projectile.Center.Y - Altura, Largura, Altura);
		protected override void Nasce() {
			if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item50 with { Pitch = -0.5f, Volume = 0.45f }, Projectile.Center);
		}
		protected override void OnTick() {
			if (Main.dedServ) return;
			if ((int)Age == Sobe) {
				SoundEngine.PlaySound(SoundID.Item28 with { Pitch = -0.3f, Volume = 0.8f }, Projectile.Center);
				Rompe();
			}
			if ((int)Age == Quebra) SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.6f }, Projectile.Center);
		}
		protected virtual void Rompe() { for (int i = 0; i < 6; i++) Dust.NewDustDirect(Projectile.Center - new Vector2(20, 6), 40, 8, DustID.Snow, Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-4, -1), 0, default, 1.2f); }
	}
	public class EspinhoGrande : Espinho
	{
		protected override LichSheet Folha => GiganteSheets.EspinhosG;
		protected override string Arte => "GigEspinhosG";
		protected override int Altura => 124;
		protected override int Largura => 66;
		protected override void Rompe() { base.Rompe(); Fx.Shake(2.5f); }
	}

	// ------------------------------------------------------------------ Rajada de Gelo
	/// <summary>Estilhaço de gelo que voa reto e acelera um pouco.</summary>
	public class Estilhaco : GigVfx
	{
		protected override LichSheet Folha => GiganteSheets.Estilhaco;
		protected override string Arte => "GigEstilhaco";
		protected override bool Gira => true;
		protected override bool Hurts => true;
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 18; Projectile.timeLeft = 220; }
		protected override void OnTick() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (Projectile.velocity.Length() < 15f) Projectile.velocity *= 1.02f;
		}
		public override void OnKill(int timeLeft) { if (!Main.dedServ) { Lascas(6, 3f); SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.4f }, Projectile.Center); } }
	}

	/// <summary>Nevasca: estilhaço que gira em volta do Gigante e depois é disparado no jogador.
	/// ai[1] = índice do Gigante, ai[2] = ângulo inicial.</summary>
	public class EstilhacoOrbital : Estilhaco
	{
		const int Orbita = 170;
		public override void SetDefaults() { base.SetDefaults(); Projectile.timeLeft = 400; }
		protected override void OnTick() {
			NPC dono = Main.npc[(int)Projectile.ai[1]];
			if (Age < Orbita) {
				if (!dono.active || dono.type != ModContent.NPCType<GiganteNordico>()) { Projectile.Kill(); return; }
				float a = Projectile.ai[2] + Age * 0.06f, r = 160f + (float)Math.Sin(Age * 0.05f) * 20f;
				Vector2 alvo = dono.Center + new Vector2((float)Math.Cos(a) * r, (float)Math.Sin(a) * r * 0.7f - 20f);
				Projectile.velocity = alvo - Projectile.Center;
				Projectile.rotation = a + MathHelper.PiOver2;
				if (Age == Orbita - 1 && Main.netMode != NetmodeID.MultiplayerClient) {
					Player p = Main.player[dono.target];
					Projectile.velocity = Projectile.DirectionTo(p.Center) * 7f;
					Projectile.netUpdate = true;
				}
				return;
			}
			if (Age == Orbita && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item28 with { Pitch = 0.3f, Volume = 0.5f }, Projectile.Center);
			base.OnTick();
		}
	}

	// ------------------------------------------------------------------ Nevasca
	/// <summary>Floco de gelo grande que cai em diagonal, balançando, e se parte no chão.</summary>
	public class FlocoDoGigante : GigVfx
	{
		protected override LichSheet Folha => GiganteSheets.Floco;
		protected override string Arte => "GigFloco";
		protected override bool Hurts => true;
		public override void SetDefaults() { base.SetDefaults(); Projectile.width = Projectile.height = 22; Projectile.timeLeft = 260; Projectile.tileCollide = true; }
		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) { fallThrough = true; return true; }
		protected override void OnTick() {
			Projectile.tileCollide = Age > 40; // nasce acima do jogador; só quebra no chão depois de cair um pouco
			Projectile.position.X += (float)Math.Sin(Age * 0.08f + Projectile.whoAmI) * 0.9f;
		}
		public override void OnKill(int timeLeft) { if (!Main.dedServ) { Lascas(5, 2.5f); SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.3f, Pitch = 0.4f }, Projectile.Center); } }
	}

	// ------------------------------------------------------------------ Salto e quedas
	/// <summary>Impacto no chão: fere numa faixa larga do chão nos primeiros instantes.</summary>
	public class Impacto : GigVfx
	{
		protected override LichSheet Folha => GiganteSheets.Impacto;
		protected override string Arte => "GigImpacto";
		protected override bool Hurts => Projectile.damage > 0 && Age < 9;
		protected override Rectangle HurtBox => new Rectangle((int)Projectile.Center.X - 140, (int)Projectile.Center.Y - 54, 280, 58);
		protected override void Nasce() {
			if (Main.dedServ) return;
			Fx.Shake(12f);
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.7f, Volume = 1.3f }, Projectile.Center);
			SoundEngine.PlaySound(SoundID.Item27 with { Pitch = -0.6f }, Projectile.Center);
		}
	}

	// ------------------------------------------------------------------ só visuais
	/// <summary>Gelo se juntando no machado: o aviso de que um golpe vem aí. Center = ponta do machado.</summary>
	public class GeloNoMachado : GigVfx
	{
		protected override LichSheet Folha => GiganteSheets.Formacao;
		protected override string Arte => "GigFormacao";
		public override void SetDefaults() { base.SetDefaults(); Projectile.hostile = false; }
		protected override void Nasce() { if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item30 with { Pitch = 0.2f, Volume = 0.6f }, Projectile.Center); }
	}

	/// <summary>Visual que segue o Gigante (ai[1] = índice).</summary>
	public abstract class GigSegue : GigVfx
	{
		protected NPC Dono => Main.npc[(int)Projectile.ai[1]];
		protected virtual Vector2 Ancora => Dono.Center;
		public override void SetDefaults() { base.SetDefaults(); Projectile.hostile = false; }
		protected override void OnTick() {
			if (!Dono.active || Dono.type != ModContent.NPCType<GiganteNordico>()) { Projectile.Kill(); return; }
			Projectile.Center = Ancora;
		}
	}
	/// <summary>Anel do grito, no peito do Gigante.</summary>
	public class Grito : GigSegue
	{
		protected override LichSheet Folha => GiganteSheets.Grito;
		protected override string Arte => "GigGrito";
		protected override Vector2 Ancora => Dono.Bottom + new Vector2(0, -130);
	}

	// ------------------------------------------------------------------ do jogador (loot)
	/// <summary>Machado do Gelo Eterno: meia-lua menor, amiga, que atravessa.</summary>
	public class CorteDoMachado : GigVfx
	{
		protected override LichSheet Folha => GiganteSheets.MeiaLua;
		protected override string Arte => "GigMeiaLua";
		protected override bool Gira => true;
		protected override float Opacidade => Math.Min(1f, Projectile.timeLeft / 12f);
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.hostile = false; Projectile.friendly = true; Projectile.DamageType = DamageClass.Melee;
			Projectile.width = Projectile.height = 70; Projectile.timeLeft = 40; Projectile.scale = 0.5f;
			Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = -1;
		}
		protected override void OnTick() { Projectile.rotation = Projectile.velocity.ToRotation(); Projectile.velocity *= 0.97f; }
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn2, 300);
	}
	/// <summary>Coração Glacial: estilhaços amigos soltos quando o portador é atingido.</summary>
	public class EstilhacoAmigo : GigVfx
	{
		protected override LichSheet Folha => GiganteSheets.Estilhaco;
		protected override string Arte => "GigEstilhaco";
		protected override bool Gira => true;
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.hostile = false; Projectile.friendly = true; Projectile.DamageType = DamageClass.Generic;
			Projectile.width = Projectile.height = 14; Projectile.timeLeft = 90; Projectile.penetrate = 2; Projectile.scale = 0.75f;
			Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = -1;
		}
		protected override void OnTick() => Projectile.rotation = Projectile.velocity.ToRotation();
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn2, 180);
		public override void OnKill(int timeLeft) { if (!Main.dedServ) Lascas(4, 2f, 0.9f); }
	}
}
