using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>Falling ember from Cinderbell. Arcs with gravity.</summary>
	public class HostileEmber : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = true;
		}

		public override void AI() {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.16f, 11f);
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.25f, 0.05f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1f).noGravity = true;
			}
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(BuffID.OnFire, 120);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Icicle: hangs with a warning streak for <see cref="Warning"/> ticks, then drops.</summary>
	public class FallingIcicle : ModProjectile
	{
		public const int Warning = 36;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = Warning + 120;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] < Warning) {
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Projectile.ai[0] / Warning;
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
					Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(0, Main.rand.NextFloat(0, 500)), DustID.IceTorch, Vector2.Zero, 150, default, 0.8f);
					d.noGravity = true;
				}
			}
			else if (Projectile.ai[0] == Warning) {
				Projectile.velocity = new Vector2(0, 15f);
			}
			else if (Projectile.ai[0] > Warning + 40) {
				Projectile.tileCollide = true;
			}
			Projectile.rotation = 0f;
		}

		public override bool CanHitPlayer(Player target) => Projectile.ai[0] >= Warning;

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(BuffID.Frostburn, 120);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.4f }, Projectile.Center);
			for (int i = 0; i < 4; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Ice);
			}
		}
	}

	/// <summary>
	/// Rimeheart's sweeping beam, anchored to the boss. ai[0] = start angle, ai[1] = NPC index, ai[2] = turn speed (radians/tick).
	/// </summary>
	public class FrostBeam : ModProjectile
	{
		public const int Warning = 45;
		public const int Active = 150;
		private const float Length = 1500f;
		private ref float Timer => ref Projectile.localAI[0];
		private float Angle => Projectile.ai[0] + System.Math.Max(0f, Timer - Warning) * Projectile.ai[2];

		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/InkLine";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + Active;
		}

		public override void AI() {
			Timer++;
			int npc = (int)Projectile.ai[1];
			if (npc < 0 || npc >= Main.maxNPCs || !Main.npc[npc].active) {
				Projectile.Kill();
				return;
			}
			Projectile.Center = Main.npc[npc].Center;
			Projectile.velocity = Vector2.Zero;
			if (Timer == Warning) {
				SoundEngine.PlaySound(SoundID.Item72 with { Pitch = -0.4f }, Projectile.Center);
			}
		}

		public override bool CanHitPlayer(Player target) => Timer >= Warning;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			Vector2 end = Projectile.Center + Angle.ToRotationVector2() * Length;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, end, 20f, ref point);
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(BuffID.Frostburn, 180);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			bool active = Timer >= Warning;
			float width = active ? 20f : 3f;
			float alpha = active ? 0.9f : 0.2f + 0.3f * Timer / Warning;
			if (Projectile.timeLeft < 15) {
				alpha *= Projectile.timeLeft / 15f;
			}
			Vector2 scale = new Vector2(Length / tex.Width, width / tex.Height);
			Vector2 origin = new Vector2(0, tex.Height / 2f);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(140, 220, 255, 0) * alpha, Angle, origin, scale, SpriteEffects.None, 0);
			if (active) {
				Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(240, 255, 255, 0) * alpha, Angle, origin, new Vector2(scale.X, scale.Y * 0.35f), SpriteEffects.None, 0);
			}
			return false;
		}
	}

	/// <summary>
	/// Shard that orbits Rimeheart (ai[0] = NPC index, ai[1] = slot 0..11), freezes in place, then launches at the nearest player.
	/// </summary>
	public class OrbitShard : ModProjectile
	{
		public const int OrbitTime = 70;
		public const int HoldTime = 20;
		public const int LaunchSpacing = 6;
		private ref float Timer => ref Projectile.localAI[0];

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 400;
		}

		public override void AI() {
			Timer++;
			int npc = (int)Projectile.ai[0];
			int launchAt = OrbitTime + HoldTime + (int)Projectile.ai[1] * LaunchSpacing;
			if (Timer < OrbitTime) {
				if (npc < 0 || npc >= Main.maxNPCs || !Main.npc[npc].active) {
					Projectile.Kill();
					return;
				}
				float angle = Projectile.ai[1] / 12f * MathHelper.TwoPi + Timer * 0.05f;
				Projectile.Center = Main.npc[npc].Center + angle.ToRotationVector2() * 150f;
				Projectile.rotation = angle + MathHelper.PiOver2;
				Projectile.velocity = Vector2.Zero;
			}
			else if (Timer == launchAt) {
				Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
				Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 13f;
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
				SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.3f }, Projectile.Center);
				Projectile.netUpdate = true;
			}
			Lighting.AddLight(Projectile.Center, 0.2f, 0.35f, 0.45f);
		}

		public override bool CanHitPlayer(Player target) => Timer < OrbitTime || Projectile.velocity != Vector2.Zero;

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 240, 255, 150), Projectile.velocity == Vector2.Zero ? 0f : 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>Herald star. ai[0] == 0: slows down and lingers. ai[0] == 1: flies straight.</summary>
	public class HeraldStar : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity *= 0.94f;
			}
			Projectile.rotation += 0.12f;
			if (Projectile.timeLeft < 20) {
				Projectile.Opacity = Projectile.timeLeft / 20f;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.45f, 0.2f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

	/// <summary>
	/// A line between two star nodes. Center = start, (ai[0], ai[1]) = end. Shows a faint warning, then burns for a moment.
	/// </summary>
	public class StarLink : ModProjectile
	{
		public const int Warning = 50;
		private const int Active = 30;
		private ref float Timer => ref Projectile.localAI[0];
		private Vector2 End => new Vector2(Projectile.ai[0], Projectile.ai[1]);

		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/InkLine";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + Active;
		}

		public override void AI() {
			Timer++;
			Projectile.velocity = Vector2.Zero;
			if (Main.netMode != NetmodeID.Server && Timer < Warning && Timer % 10 == 1) {
				// node sparkles at both ends
				foreach (Vector2 p in new[] { Projectile.Center, End }) {
					Dust.NewDustPerfect(p, DustID.YellowStarDust, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1f).noGravity = true;
				}
			}
			if (Timer == Warning) {
				SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f }, Projectile.Center);
			}
		}

		public override bool CanHitPlayer(Player target) => Timer >= Warning;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, 16f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 diff = End - Projectile.Center;
			bool active = Timer >= Warning;
			float width = active ? 14f : 2f;
			float alpha = active ? 1f - (Timer - Warning) / Active * 0.6f : 0.3f;
			Vector2 scale = new Vector2(diff.Length() / tex.Width, width / tex.Height);
			// ai[2] == 1: the Refractor's prismatic laser (colour shifts along the beam); otherwise the Herald's gold.
			Color color = Projectile.ai[2] == 1f ? Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.5f + Projectile.whoAmI * 0.13f) % 1f, 0.8f, 0.75f) : new Color(255, 230, 140);
			color.A = 0;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, color * alpha, diff.ToRotation(),
				new Vector2(0, tex.Height / 2f), scale, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Meteor: shows a warning streak along its path for <see cref="Warning"/> ticks, then falls fast.</summary>
	public class HeraldMeteor : ModProjectile
	{
		public const int Warning = 30;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + 120;
		}

		public override bool ShouldUpdatePosition() => Projectile.ai[0] >= Warning;

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.rotation += 0.15f;
			if (Projectile.ai[0] < Warning && Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Vector2 along = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitY) * Main.rand.NextFloat(0, 900);
				Dust.NewDustPerfect(along, DustID.YellowTorch, Vector2.Zero, 150, default, 0.8f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.15f);
		}

		public override bool CanHitPlayer(Player target) => Projectile.ai[0] >= Warning;

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.ai[0] < Warning) {
				return false;
			}
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.5f, 0.05f);
			return false;
		}
	}
}
