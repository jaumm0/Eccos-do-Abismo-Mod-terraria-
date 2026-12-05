using System;
using EcosDoAbismo.Content.Projectiles.Lich;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Elementais
{
	// Efeitos dos itens elementais, desenhados no pixelfx (src/fx/elementos): corte da espada, flecha do arco,
	// tiro do cajado, explosão do escudo, aura do anel e aura da poção. O elemento vai em ai[0].

	public abstract class FxElemental : ModProjectile
	{
		protected abstract string Nome { get; }          // "Corte", "Flecha", ...
		protected abstract LichSheet[] Folhas { get; }
		protected virtual float Escala => 1f;              // as folhas já vêm no tamanho de pixel do Terraria
		protected virtual bool Gira => true;              // gira na direção da velocidade

		public Elemento El => (Elemento)Math.Clamp((int)Projectile.ai[0], 0, 2);
		public LichSheet Folha => Folhas[(int)El];
		public override string Texture => "EcosDoAbismo/Content/Items/Elementais/Efeitos/" + Nome + "Fogo";
		protected ref float Idade => ref Projectile.localAI[0];

		Texture2D Tex(string sufixo = "") =>
			ModContent.Request<Texture2D>("EcosDoAbismo/Content/Items/Elementais/Efeitos/" + Nome + El + sufixo).Value;

		public static Color Cor(Elemento e) => e switch {
			Elemento.Fogo => new Color(255, 140, 50),
			Elemento.Gelo => new Color(120, 200, 255),
			_ => new Color(130, 230, 70),
		};

		public override void PostAI() {
			Idade++;
			Lighting.AddLight(Projectile.Center, Cor(El).ToVector3() * 0.7f);
		}

		protected virtual float Opacidade => 1f;
		protected virtual SpriteEffects Efeitos => SpriteEffects.None;
		protected virtual Vector2 PosicaoDesenho => Projectile.Center;

		public override bool PreDraw(ref Color lightColor) {
			var f = Folha; var fx = Efeitos;
			Vector2 piv = f.Pivot;
			if ((fx & SpriteEffects.FlipHorizontally) != 0) piv.X = f.FW - piv.X;
			Vector2 pos = PosicaoDesenho - Main.screenPosition;
			Rectangle src = f.Source(f.FrameAt(Idade));
			float rot = Gira ? Projectile.rotation : 0f, op = Opacidade;
			Main.EntitySpriteDraw(Tex(), pos, src, Color.White * op, rot, piv, Escala, fx);
			// o brilho soma luz por cima (alfa 0 = aditivo no blend pré-multiplicado)
			Main.EntitySpriteDraw(Tex("_Luz"), pos, src, new Color(op, op, op, 0f), rot, piv, Escala, fx);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(Elem.Debuff(El), 240);

		protected void Poeira(int n, float vel) {
			for (int i = 0; i < n; i++) {
				var d = Dust.NewDustPerfect(Projectile.Center, Elem.Poeira(El), Main.rand.NextVector2Circular(vel, vel), 100, default, 1.3f);
				d.noGravity = true;
			}
		}
	}

	// ------------------------------------------------------------------ espada: meia-lua que atravessa
	public class CorteElemental : FxElemental
	{
		protected override string Nome => "Corte";
		protected override LichSheet[] Folhas => FxElementais.Corte;
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 84;
			Projectile.friendly = true; Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1; Projectile.timeLeft = 34;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = -1;
		}
		protected override float Opacidade => Math.Min(1f, Projectile.timeLeft / 10f);
		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity *= 0.97f;
			if (Main.rand.NextBool(3)) Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Elem.Poeira(El), 0, 0, 100, default, 1.1f).noGravity = true;
		}
	}

	// ------------------------------------------------------------------ arco: flecha brilhante com rastro
	public class FlechaElemental : FxElemental
	{
		protected override string Nome => "Flecha";
		protected override LichSheet[] Folhas => FxElementais.Flecha;
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 0;
		}
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 12;
			Projectile.friendly = true; Projectile.DamageType = DamageClass.Ranged; Projectile.arrow = true;
			Projectile.penetrate = 2; Projectile.timeLeft = 600; Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = -1;
		}
		public override void AI() {
			if (Idade > 30) Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.06f, 14f);
			Projectile.rotation = Projectile.velocity.ToRotation();
			// a flecha de natureza persegue de leve, como clorofita
			if (El == Elemento.Natureza) Perseguir(0.06f, 500f);
		}
		void Perseguir(float forca, float alcance) {
			NPC alvo = null; float melhor = alcance;
			foreach (var n in Main.ActiveNPCs) {
				if (!n.CanBeChasedBy(Projectile)) continue;
				float d = n.Distance(Projectile.Center);
				if (d < melhor && Collision.CanHitLine(Projectile.Center, 1, 1, n.Center, 1, 1)) { melhor = d; alvo = n; }
			}
			if (alvo == null) return;
			float vel = Projectile.velocity.Length();
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(alvo.Center) * vel, forca);
		}
		public override void OnKill(int timeLeft) {
			Poeira(10, 3f);
			SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
		}
	}

	// ------------------------------------------------------------------ cajado: bola de fogo / lança de gelo / orbe de vinhas
	public class OrbeElemental : FxElemental
	{
		protected override string Nome => "Orbe";
		protected override LichSheet[] Folhas => FxElementais.Orbe;
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 20;
			Projectile.friendly = true; Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1; Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = -1;
		}
		public override void AI() {
			if (Idade == 0 && El == Elemento.Gelo) Projectile.penetrate = 4;   // a lança de gelo atravessa
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (El == Elemento.Natureza) {
				NPC alvo = null; float melhor = 600f;
				foreach (var n in Main.ActiveNPCs) {
					if (!n.CanBeChasedBy(Projectile)) continue;
					float d = n.Distance(Projectile.Center);
					if (d < melhor) { melhor = d; alvo = n; }
				}
				if (alvo != null) Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(alvo.Center) * 11f, 0.07f);
			}
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center, Elem.Poeira(El), -Projectile.velocity * 0.2f, 100, default, 1.1f).noGravity = true;
		}
		public override void OnKill(int timeLeft) {
			if (El == Elemento.Fogo) {
				// a bola de fogo explode em área
				SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					Projectile.Resize(96, 96);
					Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = -1;
					Projectile.Damage();
				}
				Poeira(30, 6f);
			}
			else {
				SoundEngine.PlaySound(El == Elemento.Gelo ? SoundID.Item27 : SoundID.Grass, Projectile.Center);
				Poeira(16, 4f);
			}
		}
	}

	// ------------------------------------------------------------------ escudo: estoura ao ser atingido
	public class EscudoExplosao : FxElemental
	{
		protected override string Nome => "Escudo";
		protected override LichSheet[] Folhas => FxElementais.Escudo;
		protected override bool Gira => false;
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 180;
			Projectile.friendly = true; Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1; Projectile.timeLeft = 45;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true; Projectile.localNPCHitCooldown = -1;
		}
		Player Dono => Main.player[Projectile.owner];
		public override void AI() {
			if (!Dono.active || Dono.dead) { Projectile.Kill(); return; }
			Projectile.Center = Dono.MountedCenter;
			Projectile.direction = Dono.direction;
			if (Idade == 0) SoundEngine.PlaySound(El == Elemento.Gelo ? SoundID.Item28 : El == Elemento.Fogo ? SoundID.Item74 : SoundID.Item29, Projectile.Center);
		}
		// só fere nos primeiros instantes, num círculo que cresce
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Idade > 20) return false;
			float r = 30f + Idade * 3f;
			return targetHitbox.Distance(Projectile.Center) < r;
		}
		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
			modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
	}

	// ------------------------------------------------------------------ anel: aura no chão enquanto equipado
	public class AnelAura : FxElemental
	{
		protected override string Nome => "Anel";
		protected override LichSheet[] Folhas => FxElementais.Anel;
		protected override bool Gira => false;
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 8;
			Projectile.friendly = false; Projectile.hostile = false;
			Projectile.penetrate = -1; Projectile.timeLeft = 2;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
		}
		public override bool? CanDamage() => false;
		protected override float Opacidade => Math.Min(1f, Idade / 15f) * 0.9f;
		protected override Vector2 PosicaoDesenho => Projectile.Center + new Vector2(0, Main.player[Projectile.owner].gfxOffY);
		public override void AI() {
			Player p = Main.player[Projectile.owner];
			var mp = p.GetModPlayer<EfeitosElementaisPlayer>();
			if (!p.active || p.dead || mp.anel != (int)Projectile.ai[0]) { Projectile.Kill(); return; }
			Projectile.timeLeft = 2;
			Projectile.Center = p.Bottom + new Vector2(0, -6);
		}
	}

	// ------------------------------------------------------------------ poção: espiral ao beber
	public class PocaoAura : FxElemental
	{
		protected override string Nome => "Pocao";
		protected override LichSheet[] Folhas => FxElementais.Pocao;
		protected override bool Gira => false;
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 8;
			Projectile.friendly = false; Projectile.hostile = false;
			Projectile.penetrate = -1; Projectile.timeLeft = 57;
			Projectile.tileCollide = false; Projectile.ignoreWater = true;
		}
		public override bool? CanDamage() => false;
		public override void AI() {
			Player p = Main.player[Projectile.owner];
			if (!p.active) { Projectile.Kill(); return; }
			Projectile.Center = p.MountedCenter + new Vector2(0, p.gfxOffY);
		}
	}

	// ------------------------------------------------------------------ jogador: escudo e anel
	public class EfeitosElementaisPlayer : ModPlayer
	{
		public int escudo = -1, anel = -1, recargaEscudo;

		public override void ResetEffects() { escudo = -1; anel = -1; }

		public override void PostUpdate() {
			if (recargaEscudo > 0) recargaEscudo--;
			if (Player.whoAmI != Main.myPlayer || anel < 0) return;
			int tipo = ModContent.ProjectileType<AnelAura>();
			foreach (var pr in Main.ActiveProjectiles)
				if (pr.owner == Player.whoAmI && pr.type == tipo && (int)pr.ai[0] == anel) return;
			Projectile.NewProjectile(Player.GetSource_Misc("AnelElemental"), Player.Bottom, Vector2.Zero, tipo, 0, 0, Player.whoAmI, anel);
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (escudo < 0 || recargaEscudo > 0 || Player.whoAmI != Main.myPlayer) return;
			recargaEscudo = 90;
			int dano = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(40);
			Projectile.NewProjectile(Player.GetSource_Misc("EscudoElemental"), Player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<EscudoExplosao>(), dano, 9f, Player.whoAmI, escudo);
		}
	}
}
