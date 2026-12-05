using System;
using EcosDoAbismo.Content.Buffs;
using EcosDoAbismo.Content.Items.Weapons.Magic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Projectiles
{
    // A single held projectile owns the portal, wave and hit cooldowns.
    // ai[0] is channel age; ai[1] is release state, both synchronized by tML.
    public class PortalDoTormento : ModProjectile
    {
        private const int OpeningTime = 24;
        private const int FadeTime = 14;
        private const float Reach = 560f;
        private const float Step = 5f;
        private float visibleLength;

        public override string Texture => "EcosDoAbismo/Content/Items/Weapons/Magic/LanternaDoTormento";
        private Vector2 Aim => Projectile.velocity.SafeNormalize(Vector2.UnitX);
        private Vector2 Normal => new Vector2(-Aim.Y, Aim.X);
        private float Opacity => Projectile.ai[1] == 0 ? 1f : Projectile.timeLeft / (float)FadeTime;
        private float Opening => MathHelper.Clamp(Projectile.ai[0] / OpeningTime, 0f, 1f);
        private float Charge => MathHelper.Clamp((Projectile.ai[0] - OpeningTime) / 150f, 0f, 1f);

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 700;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = FadeTime;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
            Projectile.netImportant = true;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.ai[1] == 0)
            {
                if (Projectile.owner == Main.myPlayer)
                {
                    bool holding = player.channel && !player.noItems && !player.CCed
                        && player.HeldItem.type == ModContent.ItemType<LanternaDoTormento>();
                    if (holding && Projectile.ai[0] > 0 && (int)Projectile.ai[0] % 24 == 0)
                        holding = player.CheckMana(player.HeldItem, -1, true);
                    if (!holding)
                    {
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    else
                    {
                        Vector2 nextAim = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Aim);
                        if (Vector2.DistanceSquared(nextAim, Aim) > 0.0004f || (int)Projectile.ai[0] % 20 == 0)
                            Projectile.netUpdate = true;
                        Projectile.velocity = nextAim;
                    }
                }

                if (Projectile.ai[1] == 0)
                {
                    Projectile.timeLeft = FadeTime;
                    player.ChangeDir(Aim.X >= 0 ? 1 : -1);
                    player.heldProj = Projectile.whoAmI;
                    player.itemTime = player.itemAnimation = 2;
                    player.itemRotation = (Aim * player.direction).ToRotation();
                    player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Aim.ToRotation() - MathHelper.PiOver2);
                    player.manaRegenDelay = Math.Max(player.manaRegenDelay, 30);
                    Projectile.Center = player.MountedCenter + Aim * 52f;
                }
            }

            Projectile.ai[0]++;
            visibleLength = Math.Min(Reach, Math.Max(0f, Projectile.ai[0] - OpeningTime) * 18f);
            // The wave stops at solid terrain; its exact visible curve is also used for damage.
            // Both rays of the braid are walked: whichever meets terrain first
            // cuts the length for the pair.
            Vector2 previousA = Projectile.Center;
            Vector2 previousB = Projectile.Center;
            for (float x = Step; x <= visibleLength; x += Step)
            {
                Vector2 pointA = WavePoint(x);
                Vector2 pointB = WavePoint(x, 0f, -1f);
                if (!Collision.CanHitLine(previousA, 1, 1, pointA, 1, 1)
                    || !Collision.CanHitLine(previousB, 1, 1, pointB, 1, 1))
                {
                    visibleLength = x - Step;
                    break;
                }
                previousA = pointA;
                previousB = pointB;
            }

            // Subtle recoil while channeling; its rhythm follows the wave's rising frequency.
            // Punches can overlap at high frequency, which reads as the torment building up.
            if (Projectile.ai[1] == 0 && Projectile.owner == Main.myPlayer && !Main.dedServ && visibleLength > 0)
            {
                int interval = (int)MathHelper.Lerp(24f, 8f, Charge);
                if ((int)Projectile.ai[0] % interval == 0)
                    Main.instance.CameraModifiers.Add(new PunchCameraModifier(Projectile.Center, -Aim, 1.8f, 5f, 16));
            }

            if (Main.dedServ)
                return;
            if (Projectile.ai[0] == OpeningTime)
                SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.45f }, Projectile.Center);
            Lighting.AddLight(Projectile.Center, new Vector3(0.1f, 0.65f, 0.8f) * Opacity);
            for (float x = 0; x < visibleLength; x += 80f)
            {
                Lighting.AddLight(WavePoint(x), new Vector3(0.08f, 0.3f, 0.38f) * Opacity);
                Lighting.AddLight(WavePoint(x, 0f, -1f), new Vector3(0.08f, 0.3f, 0.38f) * Opacity);
            }
            if (visibleLength > 0 && Main.rand.NextBool(2))
            {
                Vector2 point = WavePoint(Main.rand.NextFloat(visibleLength), 0f, Main.rand.NextBool() ? 1f : -1f);
                Dust dust = Dust.NewDustPerfect(point, DustID.BlueTorch,
                    Normal * Main.rand.NextFloat(-0.5f, 1f), 160, default, 0.65f);
                dust.noGravity = true;
            }
        }

        private Vector2 WavePoint(float distance, float lag = 0f, float side = 1f)
        {
            float wavelength = MathHelper.Lerp(190f, 68f, Charge);
            float envelope = MathHelper.Clamp(distance / 36f, 0f, 1f);
            float phase = distance / wavelength * MathHelper.TwoPi - (Projectile.ai[0] - lag) * 0.19f;
            return Projectile.Center + Aim * distance + Normal * (float)Math.Sin(phase) * 34f * envelope * side;
        }

        public override bool? CanDamage() => visibleLength > 0 && Projectile.ai[1] == 0 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 previousA = Projectile.Center;
            Vector2 previousB = Projectile.Center;
            for (float x = Step; x <= visibleLength; x += Step)
            {
                Vector2 pointA = WavePoint(x);
                Vector2 pointB = WavePoint(x, 0f, -1f);
                float collisionPoint = 0;
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                    previousA, pointA, 10f, ref collisionPoint))
                    return true;
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                    previousB, pointB, 10f, ref collisionPoint))
                    return true;
                previousA = pointA;
                previousB = pointB;
            }
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // The wave's touch sets the target ablaze with the lantern's blue torment flames.
            target.AddBuff(ModContent.BuffType<ChamasAzuisDoTormento>(), 180);

            // Impact sparks: a short spectral burst biased along the wave direction.
            for (int i = 0; i < 12; i++)
            {
                Vector2 speed = Aim * Main.rand.NextFloat(0.5f, 4.5f)
                    + Normal * Main.rand.NextFloat(-2.5f, 2.5f);
                Dust dust = Dust.NewDustDirect(target.position, target.width, target.height,
                    DustID.BlueTorch, speed.X, speed.Y, 150, default, Main.rand.NextFloat(0.8f, 1.4f));
                dust.noGravity = true;
            }
        }

        // Premultiplied colors with zero alpha add light without changing SpriteBatch state.
        private static void Spark(Vector2 world, Color color, float size)
        {
            Vector2 screen = world - Main.screenPosition;
            screen.X = (float)Math.Round(screen.X);
            screen.Y = (float)Math.Round(screen.Y);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, screen, new Rectangle(0, 0, 1, 1),
                color, 0f, new Vector2(0.5f), size, SpriteEffects.None);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float opacity = Opacity;
            // Two mirrored rays weave through the same portal: each ray keeps the
            // three particle threads, and the offset seed keeps their shimmer
            // independent so the braid reads as two rays, not one thick one.
            for (int side = 1; side >= -1; side -= 2)
            {
                for (int trail = 2; trail >= 0; trail--)
                {
                    for (float x = 0; x <= visibleLength && visibleLength > 0; x += 3f)
                    {
                        float seed = x * 1.73f + trail * 11f + (side < 0 ? 13.7f : 0f);
                        float flicker = 0.55f + 0.45f * (float)Math.Sin(seed + Projectile.ai[0] * 0.47f);
                        Vector2 point = WavePoint(x, trail * 2f, side);
                        point += Normal * (float)Math.Sin(seed * 3.1f) * (trail + 1) * 2f;
                        float fade = opacity * MathHelper.Clamp((visibleLength - x) / 24f, 0f, 1f);
                        Color color = trail == 0 ? new Color(120, 255, 247, 0) : new Color(102, 92, 185, 0);
                        Spark(point, color * fade * flicker * (trail == 0 ? 0.8f : 0.23f), trail == 0 ? 2f : 4f);
                        if (trail == 0 && (int)x % 9 == 0)
                            Spark(point, new Color(28, 112, 135, 0) * fade * 0.15f, 9f);
                    }
                }
            }

            for (int i = 0; i < 100; i++)
            {
                float angle = i * MathHelper.TwoPi / 100f;
                float shimmer = 0.8f + 0.2f * (float)Math.Sin(angle * 7f + Projectile.ai[0] * 0.16f);
                Vector2 ring = Projectile.Center + Aim * (float)Math.Cos(angle) * 11f * Opening
                    + Normal * (float)Math.Sin(angle) * 33f * Opening;
                Spark(ring, new Color(30, 135, 161, 0) * opacity * 0.16f, 8f);
                Spark(ring, new Color(115, 255, 247, 0) * opacity * shimmer * Opening, 2f);
                if (i % 4 == 0)
                {
                    Vector2 halo = Projectile.Center + (ring - Projectile.Center) * 1.12f;
                    Spark(halo, new Color(65, 168, 199, 0) * opacity * 0.5f, 2f);
                }
            }

            if (Projectile.ai[1] == 0)
            {
                Player player = Main.player[Projectile.owner];
                Texture2D lantern = TextureAssets.Item[ModContent.ItemType<LanternaDoTormento>()].Value;
                Vector2 hand = player.MountedCenter + Aim * 22f + new Vector2(0, 8);
                Main.EntitySpriteDraw(lantern, hand - Main.screenPosition, null, Color.White,
                    (float)Math.Sin(Projectile.ai[0] * 0.05f) * 0.06f, lantern.Size() * 0.5f,
                    0.8f, player.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            }
            return false;
        }
    }
}
