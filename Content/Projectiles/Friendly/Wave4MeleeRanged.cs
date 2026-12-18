using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Friendly coloured prism bolt. ai[1] = colour (0 red, 1 green, 2 blue). The spawner sets DamageType.</summary>
	public class FriendlyPrismBolt : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/PrismBolt";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, PrismBolt.ColorOf(Projectile.ai[1]).ToVector3() * 0.4f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = PrismBolt.ColorOf(Projectile.ai[1]);
			c.A = 120;
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>Sickle Pair's thrown sickle: a boomerang.</summary>
	public class ThrownSickle : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 22;
			Projectile.height = 22;
		}
	}

	/// <summary>Mirage Khopesh crescent: hangs invisibly where you swung, then appears and flies.</summary>
	public class SandCrescent : ModProjectile
	{
		public const int Delay = 18;
		private ref float Timer => ref Projectile.localAI[0];

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = Delay + 40;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => Timer >= Delay;

		public override bool? CanDamage() => Timer >= Delay ? null : false;

		public override void AI() {
			Timer++;
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Timer < Delay ? Timer / Delay * 0.4f : 1f;
			if (Timer == Delay) {
				SoundEngine.PlaySound(SoundID.Item60 with { Volume = 0.4f }, Projectile.Center);
			}
			if (Timer >= Delay && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, 0, 100, default, 1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(255, 230, 170), 0.5f) * Projectile.Opacity;
	}

	/// <summary>Prism Lance thrust. Hits split into three coloured bolts.</summary>
	public class PrismLanceProjectile : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.Spear);
		}

		public override bool PreAI() {
			Player player = Main.player[Projectile.owner];
			int duration = player.itemAnimationMax;
			player.heldProj = Projectile.whoAmI;
			if (Projectile.timeLeft > duration) {
				Projectile.timeLeft = duration;
			}
			Projectile.velocity = Vector2.Normalize(Projectile.velocity);
			float half = duration * 0.5f;
			float progress = Projectile.timeLeft < half ? Projectile.timeLeft / half : (duration - Projectile.timeLeft) / half;
			Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * 28f, Projectile.velocity * 110f, progress);
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.ToRadians(45f) : MathHelper.ToRadians(135f));
			Lighting.AddLight(Projectile.Center, Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 0.7f, 0.6f).ToVector3() * 0.5f);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = -1; i <= 1; i++) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Projectile.velocity.RotatedBy(i * 0.35f) * 11f,
					ModContent.ProjectileType<FriendlyPrismBolt>(), (int)(Projectile.damage * 0.35f), 1f, Projectile.owner, 0f, i + 1);
				p.DamageType = DamageClass.Melee;
			}
		}
	}

	/// <summary>Reverberating Chakram: bounces between up to 4 enemies, then flies back to its owner.</summary>
	public class ReverbChakram : ModProjectile
	{
		private const int MaxHits = 4;
		private readonly HashSet<int> hitList = new HashSet<int>();
		private bool Returning {
			get => Projectile.ai[0] == 1f;
			set => Projectile.ai[0] = value ? 1f : 0f;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.rotation += 0.4f;
			Projectile.ai[1]++;
			if (!Returning && Projectile.ai[1] > 40) {
				Returning = true;
			}
			if (Returning) {
				Vector2 toOwner = owner.Center - Projectile.Center;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, toOwner.SafeNormalize(Vector2.Zero) * 18f, 0.15f);
				if (toOwner.Length() < 30f) {
					Projectile.Kill();
				}
			}
			Lighting.AddLight(Projectile.Center, 0.35f, 0.25f, 0.55f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			hitList.Add(target.whoAmI);
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.3f, Pitch = 0.2f + hitList.Count * 0.1f }, target.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			NPC next = null;
			if (hitList.Count < MaxHits) {
				float best = 450f;
				foreach (NPC npc in Main.ActiveNPCs) {
					float d = Vector2.Distance(npc.Center, target.Center);
					if (!hitList.Contains(npc.whoAmI) && npc.CanBeChasedBy() && d < best) {
						best = d;
						next = npc;
					}
				}
			}
			if (next != null) {
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 18f;
				Projectile.ai[1] = 0;
			}
			else {
				Returning = true;
			}
			Projectile.netUpdate = true;
		}
	}

	/// <summary>Overgrowth's vine: erupts from the ground under its target.</summary>
	public class VineEruption : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/RootSpike";
		private const int Rise = 8;
		private const int Hold = 20;
		private const int Sink = 10;

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 112;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Rise + Hold + Sink;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private float Extension {
			get {
				float t = Rise + Hold + Sink - Projectile.timeLeft;
				if (t < Rise) return t / Rise;
				if (t < Rise + Hold) return 1f;
				return MathHelper.Clamp(Projectile.timeLeft / (float)Sink, 0f, 1f);
			}
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			int visible = (int)(Projectile.height * Extension);
			return new Rectangle(projHitbox.X, projHitbox.Bottom - visible, projHitbox.Width, visible).Intersects(targetHitbox);
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			int visible = (int)(tex.Height * Extension);
			if (visible <= 0) {
				return false;
			}
			Main.EntitySpriteDraw(tex, Projectile.Bottom - Main.screenPosition, new Rectangle(0, 0, tex.Width, visible),
				Color.Lerp(lightColor, new Color(120, 220, 90), 0.5f), 0f, new Vector2(tex.Width / 2f, visible), 1f, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			r.vineHits++;
			r.vineTime = 120;
			if (r.vineHits >= 3) {
				r.vineHits = 0;
				target.AddBuff(ModContent.BuffType<Buffs.Snared>(), 60);
				for (int i = 0; i < 16; i++) {
					Dust.NewDustDirect(target.position, target.width, target.height, DustID.Grass, 0, -2f);
				}
			}
		}
	}

	/// <summary>Epilogue's final-chapter wave: a huge piercing crescent.</summary>
	public class EpilogueWave : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/MirrorbreakerBlade";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 90;
			Projectile.height = 90;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
			Projectile.scale = 2.2f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			Projectile.Opacity = Projectile.timeLeft < 12 ? Projectile.timeLeft / 12f : 1f;
			Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0.9f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 240, 220, 120), 0.35f, 0.02f);
			return false;
		}
	}

	/// <summary>Sap Flinger glob: arcs and slows what it hits.</summary>
	public class SapGlob : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.25f, 12f);
			Projectile.rotation += 0.1f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(ModContent.BuffType<Sapped>(), 180);
			hitNPC = true;
		}

		private bool hitNPC;

		public override void OnKill(int timeLeft) {
			if (!hitNPC && timeLeft > 0 && Projectile.owner == Main.myPlayer) {
				Vector2 spot = Projectile.Center;
				if (Common.Utilities.WorldHelper.TryFindGround(spot.X, spot.Y, out float g) && g - spot.Y < 80f) {
					int puddle = ModContent.ProjectileType<SapPuddle>();
					Projectile oldest = null;
					int n = 0;
					foreach (Projectile p in Main.ActiveProjectiles) {
						if (p.type == puddle && p.owner == Projectile.owner) {
							n++;
							if (oldest == null || p.timeLeft < oldest.timeLeft) {
								oldest = p;
							}
						}
					}
					if (n >= 3) {
						oldest?.Kill();
					}
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), new Vector2(spot.X, g - 6f), Vector2.Zero, puddle, Math.Max(1, Projectile.damage / 3), 0f, Projectile.owner);
				}
			}
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Honey);
			}
		}
	}

	/// <summary>Mirage Longbow arrow: splits into two extra mirage arrows after a moment (ai[0] == 1 marks a copy).</summary>
	public class MirageArrow : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.arrow = true;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Projectile.velocity.Y += 0.05f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Projectile.ai[0] == 1f) {
				Projectile.Opacity = 0.7f;
			}
			if (Projectile.ai[0] == 0f && Projectile.localAI[0] == 20 && Projectile.owner == Main.myPlayer) {
				for (int i = -1; i <= 1; i += 2) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedBy(i * 0.12f), Type,
						(int)(Projectile.damage * 0.5f), Projectile.knockBack * 0.5f, Projectile.owner, 1f);
				}
				for (int i = 0; i < 6; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, 0, 100, default, 1f).noGravity = true;
				}
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.3f) * Projectile.Opacity;
	}

	/// <summary>Spectrum Repeater bullet. ai[0] = colour: 0 red (burn), 1 green (poison), 2 blue (chill).</summary>
	public class SpectrumBullet : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/PrismBolt";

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
			Projectile.extraUpdates = 1;
			Projectile.scale = 0.75f;
		}

		public override void AI() {
			Lighting.AddLight(Projectile.Center, PrismBolt.ColorOf(Projectile.ai[0]).ToVector3() * 0.4f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			switch ((int)Projectile.ai[0]) {
				case 0: target.AddBuff(BuffID.OnFire, 180); break;
				case 1: target.AddBuff(BuffID.Poisoned, 240); break;
				default: target.AddBuff(ModContent.BuffType<Chilled>(), 180); break;
			}
			if (Projectile.owner == Main.myPlayer) {
				ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
				r.spectrumMask |= 1 << Math.Clamp((int)Projectile.ai[0], 0, 2);
				r.spectrumTime = 120;
				if (r.spectrumMask == 7) {
					r.spectrumMask = 0;
					W5.Burst(Projectile.GetSource_FromThis(), target.Center, 80f, Projectile.damage * 3, 3f, Projectile.owner, W5Style.Light, DamageClass.Ranged);
					SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.6f, Volume = 0.6f }, target.Center);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = PrismBolt.ColorOf(Projectile.ai[0]);
			c.A = 120;
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>Thunderhead Launcher cloud: drifts to (ai[0], ai[1]), then rains lightning.</summary>
	public class StormCloud : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 30;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override void AI() {
			Vector2 target = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			Vector2 to = target - Projectile.Center;
			if (to.Length() > 12f && Projectile.localAI[0] == 0f) {
				Projectile.velocity = to.SafeNormalize(Vector2.Zero) * 12f;
			}
			else {
				Projectile.localAI[0] = 1f;
				Projectile.velocity *= 0.8f;
				Projectile.localAI[1]++;
				if (Projectile.localAI[1] % 10 == 0 && Projectile.owner == Main.myPlayer) {
					Vector2 from = Projectile.Bottom + new Vector2(Main.rand.NextFloat(-26f, 26f), -4f);
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, new Vector2(0, 16f), ModContent.ProjectileType<LightningBolt>(),
						Projectile.damage, 2f, Projectile.owner);
				}
				if (Projectile.localAI[1] >= 180) {
					Projectile.Kill();
				}
			}
			Projectile.Opacity = Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 0.9f;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(150, 150, 170), 0.5f) * Projectile.Opacity;
	}

	public class LightningBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 50;
			Projectile.extraUpdates = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.8f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 0, 0, 100, default, 0.7f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Spiral Shot bullet: travels in a helix with its twin. ai[0] = +1 or -1 (which side of the helix).</summary>
	public class HelixBullet : ModProjectile
	{
		private const float Amplitude = 14f;
		private const float Frequency = 0.25f;

		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/AstrolabeShot";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			float t = Projectile.localAI[0];
			Vector2 perp = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
			float delta = (float)(System.Math.Sin(t * Frequency) - System.Math.Sin((t - 1) * Frequency)) * Amplitude * Projectile.ai[0] * (Projectile.ai[1] > 0f ? Projectile.ai[1] : 1f);
			Projectile.position += perp * delta;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override Color? GetAlpha(Color lightColor) => Projectile.ai[0] > 0 ? new Color(160, 255, 170) : new Color(255, 200, 120);
	}

	/// <summary>Crescendo bullet: hits build the owner's crescendo, a bullet that hits nothing resets it.</summary>
	public class CrescendoBullet : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoBullet";
		private bool hitSomething;

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.extraUpdates = 2;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			hitSomething = true;
			var state = Main.player[Projectile.owner].GetModPlayer<WeaponStatePlayer>();
			state.crescendoStacks = System.Math.Min(10, state.crescendoStacks + 1);
		}

		public override void OnKill(int timeLeft) {
			if (!hitSomething && Projectile.owner == Main.myPlayer) {
				Main.player[Projectile.owner].GetModPlayer<WeaponStatePlayer>().crescendoStacks = 0;
			}
		}

		public override Color? GetAlpha(Color lightColor) {
			int stacks = Main.player[Projectile.owner].GetModPlayer<WeaponStatePlayer>().crescendoStacks;
			return Color.Lerp(new Color(200, 180, 255), new Color(255, 120, 200), stacks / 10f);
		}
	}
}
