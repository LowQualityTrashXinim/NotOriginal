using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>Fast bolt for Echo of the Twins.</summary>
	public class MirrorBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 200;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.6f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 180, 255, 60), 0.6f, 0.08f);
			return false;
		}
	}

	/// <summary>Accelerating orb for Echo of the Moon.</summary>
	public class PhantasmOrb : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			if (Projectile.velocity.Length() < 13f) {
				Projectile.velocity *= 1.03f;
			}
			Projectile.rotation += 0.1f;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.6f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(160, 255, 240, 60), 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>One shard of a Shatter Wall. Creeps in slowly while fading in (the warning), then speeds up.</summary>
	public class WallShard : ModProjectile
	{
		public const int WarningTicks = 40;

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.alpha = 255;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] < WarningTicks) {
				Projectile.alpha = (int)MathHelper.Lerp(255, 80, Projectile.ai[0] / WarningTicks);
			}
			else if (Projectile.ai[0] == WarningTicks) {
				Projectile.alpha = 0;
				Projectile.velocity *= 8f;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool CanHitPlayer(Player target) => Projectile.ai[0] >= WarningTicks;

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f) * Projectile.Opacity;
	}

	/// <summary>Homing shard released after attacks in the final phase. Homing stops after a while so it can be outrun.</summary>
	public class HomingShard : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/WallShard";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = false;
			Projectile.scale = 0.8f;
		}

		public override void AI() {
			Projectile.ai[0]++;
			int target = (int)Projectile.ai[1];
			if (Projectile.ai[0] > 20 && Projectile.ai[0] < 90 && target >= 0 && target < Main.maxPlayers && Main.player[target].active && !Main.player[target].dead) {
				Vector2 desired = (Main.player[target].Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 10f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.04f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 160, 200, 80), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>
	/// Invisible hitbox that follows Mimesis' reflection (the point mirrored across the target player) during dashes.
	/// ai[0] = Mimesis NPC index, ai[1] = target player index.
	/// </summary>
	public class ReflectionHitbox : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/WallShard";

		public override void SetDefaults() {
			Projectile.width = 80;
			Projectile.height = 80;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.hide = true;
		}

		public override void AI() {
			int npcIndex = (int)Projectile.ai[0];
			int playerIndex = (int)Projectile.ai[1];
			if (npcIndex < 0 || npcIndex >= Main.maxNPCs || !Main.npc[npcIndex].active || playerIndex < 0 || playerIndex >= Main.maxPlayers) {
				Projectile.Kill();
				return;
			}
			Projectile.Center = 2f * Main.player[playerIndex].Center - Main.npc[npcIndex].Center;
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
