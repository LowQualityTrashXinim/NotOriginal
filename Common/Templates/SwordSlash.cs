using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
    /// <summary>
    /// Terra Blade / Excalibur style energy slash that follows a sword swing. Code and sprite (Content/Projectiles/SwordSlash.png)
    /// by the mod's author, from the Everlasting/Roguelike mod's SlashProjectile, which follows vanilla's Main.DrawProj_Excalibur.
    /// Made into a template so any sword can use it: a subclass names its sword (<see cref="Sword"/>) and sets the colours, size
    /// and hit count. <see cref="Common.GlobalItems.SwordSlashGlobalItem"/> then spawns it at the start of every normal swing
    /// (not right-click specials). A slash hit runs the sword's own ModifyHitNPC/OnHitNPC, so on-hit mechanics keep working:
    /// the slash shares the owner's melee hit cooldown (like vanilla's), so it can take the blade's hit.
    /// ai[0] = direction (times gravity), ai[1] = swing length in ticks, ai[2] = item scale; localAI[0] = ticks alive.
    /// </summary>
    public abstract class SwordSlash : ModProjectile
    {
        public override string Texture => "NotOriginal/Content/Projectiles/SwordSlash";

        private static readonly Dictionary<int, int> slashOf = new();

        /// <summary>The sword that makes this slash.</summary>
        public abstract int Sword { get; }

        /// <summary>The slash projectile type for a sword, or 0 if it has none.</summary>
        public static int For(int itemType) => slashOf.TryGetValue(itemType, out int t) ? t : 0;

        public override void Unload() => slashOf.Clear();

        protected virtual Color BackColor => new Color(160, 60, 180);
        protected virtual Color MiddleColor => new Color(255, 80, 255);
        protected virtual Color FrontColor => new Color(240, 150, 255);

        /// <summary>How much the slash grows over its life. Excalibur, Terra Blade and Horseman's Blade 0.6; True Excalibur 1.</summary>
        protected virtual float ScaleMulti => 0.6f;

        /// <summary>The slash's starting size. Excalibur, Terra Blade and Horseman's Blade 1; True Excalibur 1.2.</summary>
        protected virtual float ScaleAdder => 1f;

        /// <summary>How many enemies one slash can hit (-1 for no limit).</summary>
        protected virtual int MaxHits => 4;

        /// <summary>Which vanilla hit particle to burst on enemies it hits.</summary>
        protected virtual ParticleOrchestraType? HitParticle => null;

        /// <summary>Spawns a slash of this type that follows <paramref name="player"/>'s current swing.</summary>
        public static Projectile Spawn(IEntitySource source, Player player, Item item, int type, int damage, float knockback)
        {
            Projectile p = Projectile.NewProjectileDirect(source, player.MountedCenter, new Vector2(player.direction, 0f), type, damage, knockback, player.whoAmI,
                player.direction * player.gravDir, player.itemAnimationMax, player.GetAdjustedItemScale(item));
            NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, player.whoAmI);
            return p;
        }

        public override void SetStaticDefaults()
        {
            slashOf[Sword] = Type;
            ProjectileID.Sets.AllowsContactDamageFromJellyfish[Type] = true;
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            // The size doesn't matter: collision is custom.
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = MaxHits;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;
            Projectile.usesOwnerMeleeHitCD = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.noEnchantmentVisuals = true;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            Player player = Main.player[Projectile.owner];
            float percentageOfLife = Projectile.localAI[0] / Projectile.ai[1];
            float direction = Projectile.ai[0];
            float velocityRotation = Projectile.velocity.ToRotation();
            Projectile.rotation = MathHelper.Pi * direction * percentageOfLife + velocityRotation + direction * MathHelper.Pi + player.fullRotation;

            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter) - Projectile.velocity;
            Projectile.scale = ScaleAdder + percentageOfLife * ScaleMulti;

            float dustRotation = Projectile.rotation + Main.rand.NextFloatDirection() * MathHelper.PiOver2 * 0.7f;
            Vector2 dustPosition = Projectile.Center + dustRotation.ToRotationVector2() * 84f * Projectile.scale;
            Vector2 dustVelocity = (dustRotation + Projectile.ai[0] * MathHelper.PiOver2).ToRotationVector2();
            if (Main.rand.NextFloat() * 2f < Projectile.Opacity)
            {
                Color dustColor = Color.Lerp(MiddleColor, Color.White, Main.rand.NextFloat() * 0.3f);
                Dust coloredDust = Dust.NewDustPerfect(Projectile.Center + dustRotation.ToRotationVector2() * (Main.rand.NextFloat() * 80f * Projectile.scale + 20f * Projectile.scale),
                    DustID.FireworksRGB, dustVelocity, 100, dustColor, 0.4f);
                coloredDust.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                coloredDust.noGravity = true;
            }
            if (Main.rand.NextFloat() * 1.5f < Projectile.Opacity)
            {
                Dust.NewDustPerfect(dustPosition, DustID.TintableDustLighted, dustVelocity, 100, MiddleColor * Projectile.Opacity, 1.2f * Projectile.Opacity);
            }

            Projectile.scale *= Projectile.ai[2];
            if (Projectile.localAI[0] >= Projectile.ai[1])
            {
                Projectile.Kill();
            }

            for (float i = -MathHelper.PiOver4; i <= MathHelper.PiOver4; i += MathHelper.PiOver2)
            {
                Rectangle rectangle = Terraria.Utils.CenteredRectangle(Projectile.Center + (Projectile.rotation + i).ToRotationVector2() * 70f * Projectile.scale, new Vector2(60f * Projectile.scale, 60f * Projectile.scale));
                Projectile.EmitEnchantmentVisualsAt(rectangle.TopLeft(), rectangle.Width, rectangle.Height);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            // Vanilla uses 94 to match the texture. The swing is two cones: the front, and (early in the swing) the back of the arc.
            float coneLength = 94f * Projectile.scale;
            float collisionRotation = MathHelper.Pi * 2f / 25f * Projectile.ai[0];
            float maximumAngle = MathHelper.PiOver4;
            float coneRotation = Projectile.rotation + collisionRotation;
            if (targetHitbox.IntersectsConeSlowMoreAccurate(Projectile.Center, coneLength, coneRotation, maximumAngle))
            {
                return true;
            }
            float backOfTheSwing = Terraria.Utils.Remap(Projectile.localAI[0], Projectile.ai[1] * 0.3f, Projectile.ai[1] * 0.5f, 1f, 0f);
            if (backOfTheSwing > 0f)
            {
                float coneRotation2 = coneRotation - MathHelper.PiOver4 * Projectile.ai[0] * backOfTheSwing;
                if (targetHitbox.IntersectsConeSlowMoreAccurate(Projectile.Center, coneLength, coneRotation2, maximumAngle))
                {
                    return true;
                }
            }
            return false;
        }

        public override void CutTiles()
        {
            Vector2 starting = (Projectile.rotation - MathHelper.PiOver4).ToRotationVector2() * 60f * Projectile.scale;
            Vector2 ending = (Projectile.rotation + MathHelper.PiOver4).ToRotationVector2() * 60f * Projectile.scale;
            Terraria.Utils.PlotTileLine(Projectile.Center + starting, Projectile.Center + ending, 60f * Projectile.scale, DelegateMethods.CutTiles);
        }

        private ModItem SwordItem
        {
            get
            {
                Item held = Main.player[Projectile.owner].HeldItem;
                return held.type == Sword ? held.ModItem : null;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => SwordItem?.ModifyHitNPC(Main.player[Projectile.owner], target, ref modifiers);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SwordItem?.OnHitNPC(Main.player[Projectile.owner], target, hit, damageDone);
            if (HitParticle != null)
            {
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, (ParticleOrchestraType)HitParticle,
                    new ParticleOrchestraSettings { PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox) }, Projectile.owner);
            }
            hit.HitDirection = Main.player[Projectile.owner].Center.X < target.Center.X ? 1 : -1;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (HitParticle != null)
            {
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, (ParticleOrchestraType)HitParticle,
                    new ParticleOrchestraSettings { PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox) }, Projectile.owner);
            }
            info.HitDirection = Main.player[Projectile.owner].Center.X < target.Center.X ? 1 : -1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 position = Projectile.Center - Main.screenPosition;
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle sourceRectangle = texture.Frame(1, 4);
            Vector2 origin = sourceRectangle.Size() / 2f;
            float scale = Projectile.scale * 1.1f;
            SpriteEffects spriteEffects = !(Projectile.ai[0] >= 0f) ? SpriteEffects.FlipVertically : SpriteEffects.None;
            float percentageOfLife = Projectile.localAI[0] / Projectile.ai[1];
            float lerpTime = Terraria.Utils.Remap(percentageOfLife, 0f, 0.6f, 0f, 1f) * Terraria.Utils.Remap(percentageOfLife, 0.6f, 1f, 1f, 0f);
            float lightingColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates()).ToVector3().Length() / (float)Math.Sqrt(3.0);
            lightingColor = Terraria.Utils.Remap(lightingColor, 0.2f, 1f, 0f, 1f);

            Color back = BackColor;
            Color middle = MiddleColor;
            Color front = FrontColor;

            Color whiteTimesLerpTime = Color.White * lerpTime * 0.5f;
            whiteTimesLerpTime.A = (byte)(whiteTimesLerpTime.A * (1f - lightingColor));
            Color faintLightingColor = whiteTimesLerpTime * lightingColor * 0.5f;
            faintLightingColor.G = (byte)(faintLightingColor.G * lightingColor);
            faintLightingColor.B = (byte)(faintLightingColor.R * (0.25f + lightingColor * 0.75f));

            // Back part
            Main.EntitySpriteDraw(texture, position, sourceRectangle, back * lightingColor * lerpTime, Projectile.rotation + Projectile.ai[0] * MathHelper.PiOver4 * -1f * (1f - percentageOfLife), origin, scale, spriteEffects, 0f);
            // Very faint part affected by the light colour
            Main.EntitySpriteDraw(texture, position, sourceRectangle, faintLightingColor * 0.15f, Projectile.rotation + Projectile.ai[0] * 0.01f, origin, scale, spriteEffects, 0f);
            // Middle part
            Main.EntitySpriteDraw(texture, position, sourceRectangle, middle * lightingColor * lerpTime * 0.3f, Projectile.rotation, origin, scale, spriteEffects, 0f);
            // Front part
            Main.EntitySpriteDraw(texture, position, sourceRectangle, front * lightingColor * lerpTime * 0.5f, Projectile.rotation, origin, scale * 0.975f, spriteEffects, 0f);
            // Thin lines (final frame)
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.6f * lerpTime, Projectile.rotation + Projectile.ai[0] * 0.01f, origin, scale, spriteEffects, 0f);
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.5f * lerpTime, Projectile.rotation + Projectile.ai[0] * -0.05f, origin, scale * 0.8f, spriteEffects, 0f);
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.4f * lerpTime, Projectile.rotation + Projectile.ai[0] * -0.1f, origin, scale * 0.6f, spriteEffects, 0f);

            // Sparkles round the edge of the swing, and a big one at the front.
            for (float i = 0f; i < 8f; i += 1f)
            {
                float edgeRotation = Projectile.rotation + Projectile.ai[0] * i * (MathHelper.Pi * -2f) * 0.025f + Terraria.Utils.Remap(percentageOfLife, 0f, 1f, 0f, MathHelper.PiOver4) * Projectile.ai[0];
                Vector2 drawpos = position + edgeRotation.ToRotationVector2() * (texture.Width * 0.5f - 6f) * scale;
                DrawPrettyStarSparkle(Projectile.Opacity, SpriteEffects.None, drawpos, new Color(255, 255, 255, 0) * lerpTime * (i / 9f), middle, percentageOfLife, 0f, 0.5f, 0.5f, 1f, edgeRotation,
                    new Vector2(0f, Terraria.Utils.Remap(percentageOfLife, 0f, 1f, 3f, 0f)) * scale, Vector2.One * scale);
            }
            Vector2 drawpos2 = position + (Projectile.rotation + Terraria.Utils.Remap(percentageOfLife, 0f, 1f, 0f, MathHelper.PiOver4) * Projectile.ai[0]).ToRotationVector2() * (texture.Width * 0.5f - 4f) * scale;
            DrawPrettyStarSparkle(Projectile.Opacity, SpriteEffects.None, drawpos2, new Color(255, 255, 255, 0) * lerpTime * 0.5f, middle, percentageOfLife, 0f, 0.5f, 0.5f, 1f, 0f,
                new Vector2(2f, Terraria.Utils.Remap(percentageOfLife, 0f, 1f, 4f, 1f)) * scale, Vector2.One * scale);
            return false;
        }

        /// <summary>Copied from Main.DrawPrettyStarSparkle(), which is private.</summary>
        private static void DrawPrettyStarSparkle(float opacity, SpriteEffects dir, Vector2 drawpos, Color drawColor, Color shineColor, float flareCounter, float fadeInStart, float fadeInEnd,
            float fadeOutStart, float fadeOutEnd, float rotation, Vector2 scale, Vector2 fatness)
        {
            Texture2D sparkleTexture = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Color bigColor = shineColor * opacity * 0.5f;
            bigColor.A = 0;
            Vector2 origin = sparkleTexture.Size() / 2f;
            Color smallColor = drawColor * 0.5f;
            float lerpValue = Terraria.Utils.GetLerpValue(fadeInStart, fadeInEnd, flareCounter, clamped: true) * Terraria.Utils.GetLerpValue(fadeOutEnd, fadeOutStart, flareCounter, clamped: true);
            Vector2 scaleLeftRight = new Vector2(fatness.X * 0.5f, scale.X) * lerpValue;
            Vector2 scaleUpDown = new Vector2(fatness.Y * 0.5f, scale.Y) * lerpValue;
            bigColor *= lerpValue;
            smallColor *= lerpValue;
            Main.EntitySpriteDraw(sparkleTexture, drawpos, null, bigColor, MathHelper.PiOver2 + rotation, origin, scaleLeftRight, dir);
            Main.EntitySpriteDraw(sparkleTexture, drawpos, null, bigColor, rotation, origin, scaleUpDown, dir);
            Main.EntitySpriteDraw(sparkleTexture, drawpos, null, smallColor, MathHelper.PiOver2 + rotation, origin, scaleLeftRight * 0.6f, dir);
            Main.EntitySpriteDraw(sparkleTexture, drawpos, null, smallColor, rotation, origin, scaleUpDown * 0.6f, dir);
        }
    }
}
