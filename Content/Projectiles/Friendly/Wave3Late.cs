using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Hailstorm Repeater arrow: frostburns and splits into 3 ice shards on hit.</summary>
	public class HailArrow : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.arrow = true;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.04f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Frostburn, 180);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = -1; i <= 1; i++) {
				Vector2 vel = Projectile.velocity.RotatedBy(i * 0.5f) * 0.45f;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, vel, ModContent.ProjectileType<FriendlyIceShard>(),
					(int)(Projectile.damage * 0.35f), 0f, Projectile.owner);
				p.DamageType = DamageClass.Ranged;
			}
		}
	}

	/// <summary>Shatterglass Wand crystal: double damage on a direct hit, bursts into 5 shards on walls.</summary>
	public class IceCrystalBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.35f, 0.5f);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= 2f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(ModContent.BuffType<Chilled>(), 180);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
			if (Projectile.owner == Main.myPlayer) {
				Vector2 back = -oldVelocity.SafeNormalize(Vector2.UnitY) * 7f;
				for (int i = -2; i <= 2; i++) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, back.RotatedBy(i * 0.35f),
						ModContent.ProjectileType<FriendlyIceShard>(), (int)(Projectile.damage * 0.6f), 0f, Projectile.owner);
					p.DamageType = DamageClass.Magic;
				}
			}
			return true;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f);
	}

	/// <summary>Frostling Staff minion: an ice wisp that dashes through enemies and chills them.</summary>
	public class Frostling : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<FrostlingBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 3;
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 60f, 28f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 800f);
			Projectile.ai[1]++;
			if (target == null) {
				Projectile.ai[0] = 0;
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle, dist > 600 ? 16f : 8f, 18f);
			}
			else if (Projectile.ai[0] == 0) {
				MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 160f, 14f, 10f);
				if (Projectile.ai[1] > 24) {
					Projectile.ai[0] = 1;
					Projectile.ai[1] = 0;
					Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 20f;
					Projectile.netUpdate = true;
				}
			}
			else if (Projectile.ai[1] > 16) {
				Projectile.ai[0] = 0;
				Projectile.ai[1] = 0;
				Projectile.velocity *= 0.3f;
			}
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.55f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(ModContent.BuffType<Chilled>(), 120);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(220, 245, 255, 160), Projectile.ai[0] == 1 ? 0.5f : 0.2f, 0.08f);
			return false;
		}
	}

	/// <summary>Astrolabe Rifle bullet. Hits leave a star point.</summary>
	public class AstrolabeShot : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.extraUpdates = 2;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<StarPoint>(),
					(int)(Projectile.damage * 0.4f), 0f, Projectile.owner);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 235, 160, 100), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>
	/// A star point left by the Astrolabe Rifle. It links to the previous point (ai[0] = that projectile's index + 1),
	/// and the line between them damages enemies. At most 5 points per player.
	/// </summary>
	public class StarPoint : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
			// Find the newest other point of the same owner and link to it; remove the oldest if there are too many.
			Projectile newest = null;
			Projectile oldest = null;
			int count = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.whoAmI == Projectile.whoAmI || p.type != Type || p.owner != Projectile.owner) {
					continue;
				}
				count++;
				if (newest == null || p.timeLeft > newest.timeLeft) {
					newest = p;
				}
				if (oldest == null || p.timeLeft < oldest.timeLeft) {
					oldest = p;
				}
			}
			if (newest != null) {
				Projectile.ai[0] = newest.whoAmI + 1;
			}
			if (count >= 5 && oldest != null) {
				oldest.Kill();
			}
		}

		private Projectile Linked {
			get {
				int i = (int)Projectile.ai[0] - 1;
				if (i < 0 || i >= Main.maxProjectiles) {
					return null;
				}
				Projectile p = Main.projectile[i];
				return p.active && p.type == Type && p.owner == Projectile.owner ? p : null;
			}
		}

		public override void AI() {
			Projectile.rotation += 0.05f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.45f, 0.2f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (projHitbox.Intersects(targetHitbox)) {
				return true;
			}
			Projectile other = Linked;
			if (other == null) {
				return false;
			}
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, other.Center, 8f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			Projectile other = Linked;
			float fade = Projectile.timeLeft < 30 ? Projectile.timeLeft / 30f : 1f;
			if (other != null) {
				Texture2D line = TextureAssets.Projectile[ModContent.ProjectileType<Hostile.InkLine>()].Value;
				Vector2 diff = other.Center - Projectile.Center;
				Main.EntitySpriteDraw(line, Projectile.Center - Main.screenPosition, null, new Color(255, 230, 150, 0) * 0.7f * fade, diff.ToRotation(),
					new Vector2(0, line.Height / 2f), new Vector2(diff.Length() / line.Width, 4f / line.Height), SpriteEffects.None, 0);
			}
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White * fade, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Orrery Staff planet: orbits the point where it was cast, grinding enemies. (ai[0], ai[1]) = centre.</summary>
	public class OrreryPlanet : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Vector2 centre = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			float radius = MathHelper.Min(70f, Projectile.localAI[0] * 4f);
			float angle = Projectile.localAI[0] * 0.12f;
			Projectile.Center = centre + angle.ToRotationVector2() * radius;
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.1f;
			Projectile.Opacity = Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 1f;
			Lighting.AddLight(Projectile.Center, 0.45f, 0.4f, 0.3f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

	public class StarlaceWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<StarlaceTag>();
		protected override Color LineColor => new Color(255, 230, 150);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 22;
			Projectile.WhipSettings.RangeMultiplier = 1.4f;
		}
	}

	/// <summary>Requiem note: flies straight to where the cursor was, piercing once.</summary>
	public class RequiemNote : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/SonicNote";

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = (float)System.Math.Sin(Projectile.timeLeft * 0.3f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 0.45f, 0.35f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 230, 255);
	}

	/// <summary>
	/// Grand Pendulum sentry: a weight on a chain that swings through enemies below the anchor.
	/// Only the weight deals damage.
	/// </summary>
	public class GrandPendulum : ModProjectile
	{
		private const float ChainLength = 170f;
		private Vector2 Weight => Projectile.Center + new Vector2((float)System.Math.Sin(SwingAngle), (float)System.Math.Cos(SwingAngle)) * ChainLength;
		private float SwingAngle => (float)System.Math.Sin(Projectile.localAI[0] * 0.045f) * 1.25f;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.localAI[0]++;
			Lighting.AddLight(Weight, 0.5f, 0.45f, 0.6f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 w = Weight;
			Rectangle weight = new Rectangle((int)w.X - 26, (int)w.Y - 26, 52, 52);
			return weight.Intersects(targetHitbox);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Texture2D line = TextureAssets.Projectile[ModContent.ProjectileType<Hostile.InkLine>()].Value;
			Vector2 diff = Weight - Projectile.Center;
			Main.EntitySpriteDraw(line, Projectile.Center - Main.screenPosition, null, new Color(200, 190, 230), diff.ToRotation(),
				new Vector2(0, line.Height / 2f), new Vector2(diff.Length() / line.Width, 3f / line.Height), SpriteEffects.None, 0);
			// Anchor gem, then the weight (the texture is the weight).
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, 0f, tex.Size() / 2f, 0.4f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, Weight - Main.screenPosition, null, Color.White, -SwingAngle, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			return false;
		}
	}
}
