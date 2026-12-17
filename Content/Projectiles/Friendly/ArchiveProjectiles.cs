using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Lexicon Glaive: a boomerang whose hits echo.</summary>
	public class LexiconGlaiveProjectile : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 30;
			Projectile.height = 30;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
					(int)(hit.SourceDamage * 0.4f), 0f, Projectile.owner, target.whoAmI);
			}
		}

		public override void PostAI() {
			Lighting.AddLight(Projectile.Center, 0.35f, 0.3f, 0.15f);
		}
	}

	/// <summary>Quill Repeater arrow. Leaves an ink splash on every hit.</summary>
	public class InkQuill : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 300;
			Projectile.arrow = true;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.03f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<InkSplash>(),
					(int)(Projectile.damage * 0.5f), 0f, Projectile.owner);
			}
		}
	}

	/// <summary>Short-lived ink splash that hits everything it overlaps once.</summary>
	public class InkSplash : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 56;
			Projectile.height = 56;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.Opacity = Projectile.timeLeft / 20f;
			Projectile.scale = 1.2f - Projectile.timeLeft / 20f * 0.4f;
			if (Projectile.timeLeft == 19) {
				for (int i = 0; i < 8; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, 100, default, 1.1f).noGravity = true;
				}
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

	/// <summary>
	/// Unfinished Manuscript page. Circles the owner for a moment (ai[0] = slot 0..2), then flies to where the cursor was.
	/// </summary>
	public class ManuscriptPage : ModProjectile
	{
		private const int OrbitTime = 22;
		private ref float Slot => ref Projectile.ai[0];
		private ref float Timer => ref Projectile.ai[1];

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 140;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Timer > OrbitTime;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Timer++;
			if (Timer <= OrbitTime) {
				float angle = Timer * 0.25f + Slot * MathHelper.TwoPi / 3f;
				Projectile.Center = owner.Center + angle.ToRotationVector2() * 48f;
				Projectile.rotation = angle;
				if (Timer == OrbitTime && Projectile.owner == Main.myPlayer) {
					Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX) * 17f;
					Projectile.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.4f }, Projectile.Center);
				}
			}
			else {
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			}
			Lighting.AddLight(Projectile.Center, 0.35f, 0.3f, 0.15f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.Lerp(lightColor, Color.White, 0.5f), Timer > OrbitTime ? 0.4f : 0f, 0.06f);
			return false;
		}
	}
}
