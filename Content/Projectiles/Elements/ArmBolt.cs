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
	/// <summary>Frame of the sprite, tinted with the element.</summary>
	public enum Look { Arrow, Splash, Cracker, Icicle, Leaf, Crescent, Spike }
	public enum Fly { Straight, Arrow, Homing, Lob, Bounce }

	/// <summary>
	/// The shots of elemental weapons. ai[0] = <see cref="Look"/>, ai[1] = <see cref="Fly"/>, ai[2] = tiles of the blast where it ends (0 = none).
	/// </summary>
	public class ArmBolt : ModProjectile
	{
		/// <summary>The blast's damage, as a share of the weapon's.</summary>
		public float burstMult = 1f;
		public int bounces = 2;
		/// <summary>Runs where it ends.</summary>
		public Action<Vector2> onEnd;
		public NPC prey;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 7;
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		Element Element => Projectile.GetGlobalProjectile<ElementShot>().element;
		Look Look => (Look)(int)Projectile.ai[0];

		public override void AI() {
			int t = (int)++Projectile.localAI[0];
			switch ((Fly)(int)Projectile.ai[1]) {
				case Fly.Arrow:
					if (t > 25) Projectile.velocity.Y += 0.15f;
					break;
				case Fly.Lob:
				case Fly.Bounce:
					Projectile.velocity.Y += 0.35f;
					break;
				case Fly.Homing:
					if (prey is not { active: true }) prey = W5.ClosestExcept(Projectile.Center, 560f, -1);
					if (prey != null && t > 6) Projectile.velocity = Vector2.Lerp(Projectile.velocity, (prey.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Math.Max(9f, Projectile.velocity.Length()), 0.12f);
					break;
			}
			Projectile.rotation = Look == Look.Cracker ? Projectile.rotation + Projectile.velocity.X * 0.05f : Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, ElementInfo.ColorOf(Element).ToVector3() * 0.4f);
			if (Element != Element.None && Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center, W5.DustOf(ElementInfo.StyleOf(Element)), -Projectile.velocity * 0.15f, 100).noGravity = true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if ((Fly)(int)Projectile.ai[1] != Fly.Bounce || bounces-- <= 0) return true;
			if (Projectile.velocity.X != oldVelocity.X) Projectile.velocity.X = -oldVelocity.X * 0.8f;
			if (Projectile.velocity.Y != oldVelocity.Y) Projectile.velocity.Y = -Math.Abs(oldVelocity.Y) * 0.75f;
			return false;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[2] > 0f && Projectile.owner == Main.myPlayer) Arms.Blast(Projectile, Projectile.Center, Projectile.ai[2], burstMult);
			if (Projectile.owner == Main.myPlayer) onEnd?.Invoke(Projectile.Center);
			for (int i = 0; i < 6; i++) Dust.NewDustPerfect(Projectile.Center, W5.DustOf(ElementInfo.StyleOf(Element)), Main.rand.NextVector2Circular(2.5f, 2.5f), 100).noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Rectangle frame = tex.Frame(1, 7, 0, (int)Look);
			Color c = ElementInfo.ColorOf(Element);
			for (int i = Projectile.oldPos.Length - 1; i > 0; i--) {
				if (Projectile.oldPos[i] == Vector2.Zero) continue;
				Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, frame, new Color(c.R, c.G, c.B, 0) * (0.4f * (1f - i / 6f)), Projectile.oldRot[i], frame.Size() / 2f, Projectile.scale, SpriteEffects.None);
			}
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.Lerp(c, Color.White, 0.25f), Projectile.rotation, frame.Size() / 2f, Projectile.scale, SpriteEffects.None);
			return false;
		}
	}
}
