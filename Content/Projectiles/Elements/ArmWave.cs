using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>
	/// The slash that flies out of a cut with an elemental sword or greatsword. It carries the same <see cref="ElementShot"/>
	/// as the cut and shares its list of enemies hit, so one cut never hits the same enemy twice.
	/// </summary>
	public class ArmWave : ModProjectile
	{
		/// <summary>Its damage, as a share of the cut's. Below 1, so getting close still pays.</summary>
		public const float Share = 0.8f;
		/// <summary>Half the height of the sprite.</summary>
		const float Half = 56f;

		/// <summary>Enemies this cut has hit, by blade or by slash.</summary>
		public bool[] struck = new bool[Main.maxNPCs];
		/// <summary>Enemies closer to you than this are left to the blade, which hits harder.</summary>
		public float near;
		int life;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.timeLeft = 20;
		}

		Element Element => Projectile.GetGlobalProjectile<ElementShot>().element;

		public override void AI() {
			if (life == 0) life = Projectile.timeLeft;
			Projectile.rotation = Projectile.velocity.ToRotation();
			Color c = Tint();
			Lighting.AddLight(Projectile.Center, c.ToVector3() * 0.5f);
			if (!Main.rand.NextBool(3)) return;
			Vector2 side = Projectile.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2);
			Dust.NewDustPerfect(Projectile.Center + side * Half * Projectile.scale * Main.rand.NextFloat(-0.9f, 0.9f), W5.DustOf(ElementInfo.StyleOf(Element)), Projectile.velocity * 0.2f, 100, Element == Element.None ? c : default, 0.9f).noGravity = true;
		}

		Color Tint() => ArmSwing.Tint(Projectile.GetGlobalProjectile<ElementShot>());

		public override bool? CanHitNPC(NPC target) {
			if (struck[target.whoAmI]) return false;
			Vector2 from = Main.player[Projectile.owner].MountedCenter;
			return from.Distance(target.Hitbox.ClosestPointInRect(from)) < near ? false : null;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => struck[target.whoAmI] = true;

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = Projectile.velocity.X >= 0f ? 1 : -1;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * Half * Projectile.scale * 0.9f;
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - side, Projectile.Center + side, 26f, ref _)
				&& Collision.CanHitLine(Projectile.Center, 1, 1, targetHitbox.TopLeft(), targetHitbox.Width, targetHitbox.Height);
		}

		public override void OnKill(int timeLeft) {
			if (timeLeft <= 0) return;
			for (int i = 0; i < 8; i++) Dust.NewDustPerfect(Projectile.Center, W5.DustOf(ElementInfo.StyleOf(Element)), Main.rand.NextVector2Circular(3f, 3f), 100).noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float fade = Math.Min(1f, Projectile.timeLeft / 7f);
			Color solid = Tint(), c = solid;
			c.A = 0;
			for (int i = Projectile.oldPos.Length - 1; i > 0; i--) {
				if (Projectile.oldPos[i] == Vector2.Zero) continue;
				Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, c * (0.3f * (1f - i / 5f) * fade), Projectile.rotation, tex.Size() / 2f, Projectile.scale * (1f - i * 0.05f), SpriteEffects.None);
			}
			Vector2 at = Projectile.Center - Main.screenPosition;
			// Solid first: glow alone turns white against a bright sky.
			Main.EntitySpriteDraw(tex, at, null, solid * (0.85f * fade), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None);
			Main.EntitySpriteDraw(tex, at, null, c * (0.45f * fade), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None);
			// A thin bright edge at the front.
			Main.EntitySpriteDraw(tex, at + Projectile.rotation.ToRotationVector2() * 8f, null, new Color(255, 255, 255, 0) * (0.5f * fade), Projectile.rotation, tex.Size() / 2f, new Vector2(0.35f, 0.85f) * Projectile.scale, SpriteEffects.None);
			return false;
		}
	}
}
