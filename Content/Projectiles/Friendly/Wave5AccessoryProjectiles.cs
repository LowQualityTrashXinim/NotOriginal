using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Magpie Feather coin shard. ai[0] = coin tier 1-4 (copper to platinum), used for the frame.</summary>
	public class CoinShard : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 4;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
		}

		public override void AI() {
			Projectile.frame = Math.Clamp((int)Projectile.ai[0] - 1, 0, 3);
			Projectile.rotation += 0.3f;
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 300f);
			if (target != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 13f, 0.08f);
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.CoinPickup with { Volume = 0.4f }, Projectile.Center);
		}
	}

	/// <summary>Bone Rattle hand: bursts up out of the ground under an enemy.</summary>
	public class BoneHand : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity *= 0.88f;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 10f);
			if (Projectile.localAI[0]++ == 0) {
				SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = 0.5f }, Projectile.Center);
				for (int i = 0; i < 8; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone, 0, -3f).noGravity = false;
				}
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
		}
	}

	/// <summary>Meteor Anklet: follows a slammed enemy (ai[0]) and strikes it when it hits the ground.</summary>
	public class SlamTracker : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.localAI[1] == 1f ? null : false;

		public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;

		public override void AI() {
			int i = (int)Projectile.ai[0];
			if (i < 0 || i >= Main.maxNPCs || !Main.npc[i].active) {
				Projectile.Kill();
				return;
			}
			NPC npc = Main.npc[i];
			Projectile.Center = npc.Center;
			Projectile.localAI[0]++;
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(npc.position, npc.width, 4, DustID.Torch, 0, -2f, 100, default, 1.2f).noGravity = true;
			}
			bool grounded = Projectile.localAI[0] > 4 && (npc.collideY || Collision.SolidCollision(npc.BottomLeft, npc.width, 4));
			if (Projectile.localAI[1] == 0f && grounded) {
				Projectile.localAI[1] = 1f;
				Projectile.Resize(Math.Max(npc.width, 40) + 20, Math.Max(npc.height, 40) + 20);
				Projectile.Center = npc.Center;
				Projectile.timeLeft = 3;
				SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, npc.Bottom);
				for (int k = 0; k < 20; k++) {
					Dust.NewDustPerfect(npc.Bottom, DustID.Smoke, new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-3, 0)), 100, default, 1.4f);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>Puppeteer's Strings: the ghost of a killed enemy (ai[0] = NPC type) that fights for you for 5 seconds.</summary>
	public class PuppetGhost : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				int type = (int)Projectile.ai[0];
				if (type > 0 && type < NPCLoader.NPCCount && ContentSamples.NpcsByNetId.TryGetValue(type, out NPC sample)) {
					Projectile.Resize(Math.Clamp(sample.width, 16, 80), Math.Clamp(sample.height, 16, 80));
				}
				for (int i = 0; i < 12; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, -2f).noGravity = true;
				}
			}
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
			Vector2 goal = target != null ? target.Center : Main.player[Projectile.owner].Center + new Vector2(0, -60);
			Vector2 desired = (goal - Projectile.Center).SafeNormalize(Vector2.Zero) * (target != null ? 9f : 6f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.08f);
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			if (Main.rand.NextBool(5)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			int type = (int)Projectile.ai[0];
			if (type <= 0 || type >= NPCLoader.NPCCount) {
				return false;
			}
			Main.instance.LoadNPC(type);
			Texture2D tex = TextureAssets.Npc[type].Value;
			int frames = Math.Max(1, Main.npcFrameCount[type]);
			int frameHeight = tex.Height / frames;
			int frame = (int)(Main.GameUpdateCount / 6) % frames;
			Rectangle src = new Rectangle(0, frame * frameHeight, tex.Width, frameHeight);
			SpriteEffects fx = Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Color c = new Color(170, 120, 255, 60) * 0.75f * Projectile.Opacity;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, src, c, 0f, src.Size() / 2f, 1f, fx, 0);
			return false;
		}
	}

	/// <summary>Watcher's Eye: orbits you, firing at the enemy nearest the cursor while you aren't attacking.</summary>
	public class WatcherEye : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (owner.dead || !owner.active || !owner.GetModPlayer<Wave5Player>().watcherEye) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = 2;
			Projectile.ai[0]++;
			Vector2 goal = owner.Center + (Projectile.ai[0] * 0.04f).ToRotationVector2() * new Vector2(50f, 24f) - new Vector2(0, 30f);
			Projectile.Center = Vector2.Lerp(Projectile.Center, goal, 0.25f);
			Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.2f);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			NPC target = null;
			float best = 220f;
			foreach (NPC npc in Main.ActiveNPCs) {
				float d = Vector2.Distance(npc.Center, Main.MouseWorld);
				if (npc.CanBeChasedBy() && d < best && Vector2.Distance(npc.Center, owner.Center) < 700f) {
					best = d;
					target = npc;
				}
			}
			Projectile.rotation = target != null ? (target.Center - Projectile.Center).ToRotation() : 0f;
			if (target != null && owner.itemAnimation == 0 && Projectile.ai[0] % 30 == 0) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f,
					ModContent.ProjectileType<WatcherBolt>(), Projectile.damage, 1f, Projectile.owner);
			}
		}
	}

	public class WatcherBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.extraUpdates = 1;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 230, 150, 120), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>Twin Soul: your shadow, 1.5 s behind you on your own path. Damages enemies it passes through.</summary>
	public class TwinShadow : ModProjectile
	{
		public const int Delay = 90;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 1;
		}

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 42;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.netImportant = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Wave5Player w5 = owner.GetModPlayer<Wave5Player>();
			if (owner.dead || !owner.active || !w5.twinSoul) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = 2;
			Vector2 old = Projectile.Center;
			Projectile.Center = w5.CenterAgo(Delay);
			Projectile.velocity = Vector2.Zero;
			if (Projectile.Center.X != old.X) {
				Projectile.spriteDirection = Projectile.Center.X > old.X ? 1 : -1;
			}
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override bool ShouldUpdatePosition() => false;

		public override Color? GetAlpha(Color lightColor) => new Color(120, 110, 200, 80) * 0.8f;
	}

	/// <summary>Breadcrumb Potion crumb: glows for two minutes.</summary>
	public class Breadcrumb : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 7200;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			float fade = Math.Min(1f, Projectile.timeLeft / 600f);
			Lighting.AddLight(Projectile.Center, 0.45f * fade, 0.35f * fade, 0.15f * fade);
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 230, 170, 200) * Math.Min(1f, Projectile.timeLeft / 600f);
	}
}
