using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Weapons;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Weapons.Ranged;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Spore Mortar bomb: bounces twice, then bursts into a spore cloud and spores.</summary>
	public class MushroomBomb : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.rotation += Projectile.velocity.X * 0.06f;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.5f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 2) {
				return true;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y * 0.6f;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X * 0.8f;
			}
			return false;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			for (int i = 0; i < 12; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom, 0, 0, 100, default, 1.3f).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Projectile cloud = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<FriendlySporeCloud>(),
				Projectile.damage / 3, 0f, Projectile.owner, 1.1f);
			cloud.DamageType = DamageClass.Ranged;
			for (int i = 0; i < 3; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-6f, -3f)),
					ModContent.ProjectileType<FriendlySpore>(), Projectile.damage / 2, 0f, Projectile.owner);
			}
		}
	}

	/// <summary>Sidewinder arrow: a sand serpent that weaves as it flies.</summary>
	public class SandSerpent : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Vector2 forward = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Vector2 side = forward.RotatedBy(MathHelper.PiOver2);
			float wave = (float)Math.Cos(Projectile.localAI[0] * 0.3f) * 3.2f;
			Projectile.position += side * wave;
			Projectile.rotation = (forward + side * wave * 0.25f).ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}

		// Three serpent bites on one enemy within 3 seconds constrict it: slowed, with a crushing burst of sand.
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			r.serpentHits++;
			r.serpentTime = 180;
			if (r.serpentHits >= 3) {
				r.serpentHits = 0;
				target.AddBuff(BuffID.Slow, 180);
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 60f, Projectile.damage * 2, 1f, Projectile.owner, W5Style.Sand, DamageClass.Ranged);
				SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = -0.3f }, target.Center);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, lightColor, 0.35f, 0.08f);
			return false;
		}
	}

	/// <summary>Cinderspitter ember: falls, sticks to the ground and keeps burning.</summary>
	public class StickyEmber : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HostileEmber";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 140;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 10f);
				Projectile.velocity.X *= 0.98f;
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			Lighting.AddLight(Projectile.Center, 0.7f * Projectile.Opacity, 0.35f * Projectile.Opacity, 0.05f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, -1f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.ai[0] = 1f;
			Projectile.velocity = Vector2.Zero;
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

		public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 120, 100) * Projectile.Opacity;
	}

	/// <summary>
	/// Leviathan Harpoon. ai[0] = stuck NPC + 1, ai[1] = mode (0 flying, 1 stuck, 2 ripping back).
	/// </summary>
	public class LeviathanHarpoonProj : ModProjectile
	{
		private int StuckNPC => (int)Projectile.ai[0] - 1;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanHitNPC(NPC target) {
			if (Projectile.ai[1] == 1f) {
				return false;
			}
			if (Projectile.ai[1] == 2f) {
				return target.whoAmI == StuckNPC ? null : false;
			}
			return null;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (owner.dead || !owner.active || Vector2.Distance(owner.Center, Projectile.Center) > 1400f) {
				Projectile.Kill();
				return;
			}
			switch ((int)Projectile.ai[1]) {
				case 0:
					Projectile.rotation = Projectile.velocity.ToRotation();
					Projectile.velocity.Y += 0.08f;
					break;
				case 1: {
					Projectile.tileCollide = false;
					int i = StuckNPC;
					if (i < 0 || !Main.npc[i].active) {
						Projectile.ai[1] = 2f;
						break;
					}
					Projectile.Center = Main.npc[i].Center + Projectile.velocity;
					Projectile.localAI[0]++;
					if (Projectile.localAI[0] >= 60 && Projectile.owner == Main.myPlayer) {
						Projectile.ai[1] = 2f;
						Projectile.localNPCImmunity[i] = 0;
						Projectile.netUpdate = true;
					}
					break;
				}
				case 2: {
					Projectile.tileCollide = false;
					Vector2 to = owner.Center - Projectile.Center;
					if (to.Length() < 24f) {
						Projectile.Kill();
						return;
					}
					Projectile.Center += to.SafeNormalize(Vector2.Zero) * 22f;
					Projectile.rotation = (-to).ToRotation();
					break;
				}
			}
		}

		public override bool ShouldUpdatePosition() => Projectile.ai[1] == 0f;

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (Projectile.ai[1] == 2f) {
				Player owner = Main.player[Projectile.owner];
				modifiers.HitDirectionOverride = owner.Center.X < target.Center.X ? -1 : 1;
				modifiers.Knockback.Base = 10f;
				modifiers.SourceDamage *= 1.25f;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[1] == 0f) {
				Projectile.ai[0] = target.whoAmI + 1;
				Projectile.ai[1] = 1f;
				Projectile.velocity = Projectile.Center - target.Center; // remembered offset while stuck
				Projectile.netUpdate = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.ai[1] = 2f;
			Projectile.netUpdate = true;
			return false;
		}

		public override bool PreDraw(ref Color lightColor) {
			Player owner = Main.player[Projectile.owner];
			W5.DrawLine(owner.MountedCenter, Projectile.Center, Lighting.GetColor(Projectile.Center.ToTileCoordinates(), new Color(200, 190, 160)), 2f);
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Frostbore Rifle trail segment: a patch of frozen air that chills.</summary>
	public class FrostTrail : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/FrostPatch";

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Projectile.timeLeft / 90f;
			if (Main.rand.NextBool(6)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Chilled>(), 120);

		public override Color? GetAlpha(Color lightColor) => new Color(200, 240, 255, 60) * Projectile.Opacity * 0.7f;
	}

	/// <summary>Typesetter glyph. ai[0] picks one of three letters.</summary>
	public class TypeGlyph : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.frame = (int)Projectile.ai[0] % 3;
			Projectile.rotation = Projectile.velocity.X * 0.02f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame).noGravity = true;
			}
		}
	}

	/// <summary>Typesetter's full stop: heavy, explodes on impact.</summary>
	public class FullStop : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.1f;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 90f, Projectile.damage, 4f, Projectile.owner, W5Style.Ink, DamageClass.Ranged);
			}
		}
	}

	/// <summary>Comet Caller comet: falls from the sky onto ai[0], ai[1] and bursts.</summary>
	public class CometShot : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Projectile.Center.Y > Projectile.ai[1] - 40f) {
				Projectile.tileCollide = true;
			}
			Lighting.AddLight(Projectile.Center, 0.9f, 0.8f, 0.4f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.YellowStarDust, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		// Comets that land near the last impact within 2 s chain: each link widens the crater, and the fourth calls three more comets.
		public override void OnKill(int timeLeft) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Wave6WeaponPlayer w = Main.player[Projectile.owner].GetModPlayer<Wave6WeaponPlayer>();
			if (w.cometTime > 0 && Vector2.Distance(w.cometLast, Projectile.Center) < 130f) {
				w.cometChain++;
			}
			else {
				w.cometChain = 0;
			}
			w.cometLast = Projectile.Center;
			w.cometTime = 120;
			float radius = 60f + w.cometChain * 25f;
			W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, radius, Projectile.damage / 2 * (1 + w.cometChain / 2), 2f, Projectile.owner, W5Style.Star, DamageClass.Ranged);
			if (w.cometChain >= 3 && Projectile.ai[2] == 0) {
				w.cometChain = 0;
				SoundEngine.PlaySound(SoundID.Item88, Projectile.Center);
				for (int k = -1; k <= 1; k++) {
					Vector2 to = Projectile.Center + new Vector2(k * 140f, 0);
					Vector2 from = to + new Vector2(Main.rand.NextFloat(-120f, 120f), -720f);
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, (to - from).SafeNormalize(Vector2.UnitY) * 20f, Type, Projectile.damage, Projectile.knockBack,
						Projectile.owner, to.X, to.Y, 1);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 240, 190, 150), 0.5f, 0.07f);
			return false;
		}
	}

	/// <summary>Overture's opening blast: large, piercing, fast.</summary>
	public class OvertureBlast : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 2;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.9f, 0.5f, 0.8f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 200, 240, 120), 0.5f, 0.06f);
			return false;
		}
	}

	/// <summary>Seven Years shard: a mirror sliver that seeks enemies.</summary>
	public class SeekerShard : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/ParadoxShard";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 400f);
			if (target != null && Projectile.timeLeft < 80) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 14f, 0.12f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override Color? GetAlpha(Color lightColor) => new Color(230, 235, 255, 160);
	}

	/// <summary>Firstlight arrow: speeds up and grows, dealing more damage the farther it has flown.</summary>
	public class FirstlightArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 150;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.localAI[0] += Projectile.velocity.Length();
			if (Projectile.velocity.Length() < 28f) {
				Projectile.velocity *= 1.025f;
			}
			Projectile.scale = MathHelper.Clamp(1f + Projectile.localAI[0] / 900f, 1f, 2.5f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, Projectile.scale * 0.5f, Projectile.scale * 0.5f, Projectile.scale * 0.4f);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= MathHelper.Clamp(1f + Projectile.localAI[0] / 800f, 1f, 2.5f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			for (int i = 0; i < 10; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame).noGravity = true;
			}
			return true;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 250, 230, 120), 0.5f, 0.06f);
			return false;
		}
	}

	/// <summary>
	/// Wave 5 per-projectile flags for weapons that keep their ammo but add an effect (Woodpecker, Frostbore, Echo Chamber, Seven Years),
	/// and for the Errata Slip accessory. Flags are set on the owner's client, where hits are decided.
	/// </summary>
	public class Wave5GlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public bool woodpecker;
		public bool frostbore;
		public int echoGeneration; // 0 = not from Echo Chamber, 1 = fired, 2+ = copies
		public bool sevenYears;
		public bool rewritten;
		private bool hitSomething;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_ItemUse_WithAmmo use && use.Item != null) {
				int t = use.Item.type;
				woodpecker = t == ModContent.ItemType<WoodpeckerRepeater>();
				frostbore = t == ModContent.ItemType<FrostboreRifle>();
				echoGeneration = t == ModContent.ItemType<EchoChamber>() ? 1 : 0;
				sevenYears = t == ModContent.ItemType<SevenYears>();
			}
		}

		public override void AI(Projectile projectile) {
			if (frostbore && projectile.owner == Main.myPlayer && ++trailTimer % 5 == 0) {
				Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Vector2.Zero, ModContent.ProjectileType<FrostTrail>(),
					Math.Max(1, projectile.damage / 4), 0f, projectile.owner, projectile.identity);
			}
			// A Frostbore bullet that crosses another bullet's frozen trail is frostbitten: +35% damage, and it freezes what it hits.
			if (frostbore && !frostBoost && projectile.owner == Main.myPlayer && trailTimer % 2 == 0) {
				int trail = ModContent.ProjectileType<FrostTrail>();
				foreach (Projectile t in Main.ActiveProjectiles) {
					if (t.type == trail && t.owner == projectile.owner && (int)t.ai[0] != projectile.identity && t.Hitbox.Intersects(projectile.Hitbox)) {
						frostBoost = true;
						for (int k = 0; k < 10; k++) {
							Dust.NewDustPerfect(projectile.Center, DustID.IceTorch, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.4f).noGravity = true;
						}
						break;
					}
				}
			}
			if (frostBoost && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(projectile.Center, DustID.IceTorch, Vector2.Zero, 100, default, 1.1f).noGravity = true;
			}
		}

		public bool frostBoost;
		public int kaleidoVolley;
		/// <summary>Bellmouth Blunderbuss: where this pellet was fired (zero if not from the blunderbuss).</summary>
		public Vector2 pointBlankFrom;

		private int trailTimer;

		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
			if (frostBoost) {
				modifiers.SourceDamage *= 1.35f;
			}
			if (pointBlankFrom != Vector2.Zero && Vector2.Distance(pointBlankFrom, target.Hitbox.ClosestPointInRect(pointBlankFrom)) < 140f) {
				modifiers.SourceDamage *= 1.5f;
			}
			if (!woodpecker) {
				return;
			}
			Wave5Player p = Main.player[projectile.owner].GetModPlayer<Wave5Player>();
			if (p.woodpeckerTarget == target.whoAmI) {
				p.woodpeckerStacks = Math.Min(5, p.woodpeckerStacks + 1);
			}
			else {
				p.woodpeckerTarget = target.whoAmI;
				p.woodpeckerStacks = 0;
			}
			modifiers.FlatBonusDamage += 2 * p.woodpeckerStacks;
		}

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
			hitSomething = true;
			if (frostBoost) {
				target.AddBuff(BuffID.Frostburn2, 180);
				target.AddBuff(ModContent.BuffType<Chilled>(), 180);
			}
			// Kaleidoscope: all three bullets of one volley on the same enemy burst into a prism.
			if (kaleidoVolley > 0 && projectile.owner == Main.myPlayer) {
				ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
				if (r.kaleidoId != kaleidoVolley) {
					r.kaleidoId = kaleidoVolley;
					r.kaleidoHits = 0;
				}
				if (++r.kaleidoHits >= 3) {
					r.kaleidoHits = 0;
					r.kaleidoId = -1;
					W5.Burst(projectile.GetSource_FromThis(), target.Center, 90f, projectile.damage * 3, 3f, projectile.owner, W5Style.Light, DamageClass.Ranged);
					for (int k = 0; k < 18; k++) {
						Dust.NewDustPerfect(target.Center, DustID.RainbowMk2, Main.rand.NextVector2CircularEdge(6f, 6f), 0, Main.hslToRgb(k / 18f, 1f, 0.7f), 1.2f).noGravity = true;
					}
				}
			}
			if (echoGeneration > 0 && echoGeneration < 3 && target.life <= 0 && projectile.owner == Main.myPlayer) {
				NPC next = W5.ClosestExcept(target.Center, 600f, target.whoAmI);
				if (next != null) {
					float speed = Math.Max(10f, projectile.velocity.Length());
					Projectile copy = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), target.Center,
						(next.Center - target.Center).SafeNormalize(Vector2.UnitX) * speed, projectile.type, projectile.damage, projectile.knockBack, projectile.owner);
					copy.GetGlobalProjectile<Wave5GlobalProjectile>().echoGeneration = echoGeneration + 1;
					for (int i = 0; i < 10; i++) {
						Dust.NewDustPerfect(target.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.2f).noGravity = true;
					}
				}
			}
		}

		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
			if (sevenYears && projectile.owner == Main.myPlayer) {
				sevenYears = false;
				for (int i = 0; i < 3; i++) {
					Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center - oldVelocity.SafeNormalize(Vector2.Zero) * 4f,
						-oldVelocity.SafeNormalize(Vector2.UnitY).RotatedByRandom(1.1f) * 9f, ModContent.ProjectileType<SeekerShard>(),
						Math.Max(1, projectile.damage / 2), 1f, projectile.owner);
				}
				SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.3f }, projectile.Center);
			}
			return true;
		}

		public override void OnKill(Projectile projectile, int timeLeft) {
			if (projectile.owner != Main.myPlayer || timeLeft > 1 || hitSomething || rewritten || !projectile.friendly || projectile.damage <= 0) {
				return;
			}
			Player owner = Main.player[projectile.owner];
			Wave5Player w5 = owner.GetModPlayer<Wave5Player>();
			if (!w5.errata || w5.errataCooldown > 0 || !Rewritable(projectile)) {
				return;
			}
			NPC target = TargetingHelper.ClosestTarget(owner.Center, 800f, true);
			if (target == null) {
				return;
			}
			w5.errataCooldown = 10;
			float speed = Math.Clamp(projectile.velocity.Length(), 8f, 20f);
			Projectile p = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), owner.Center, (target.Center - owner.Center).SafeNormalize(Vector2.UnitX) * speed,
				projectile.type, projectile.damage, projectile.knockBack, projectile.owner);
			p.GetGlobalProjectile<Wave5GlobalProjectile>().rewritten = true;
			for (int i = 0; i < 6; i++) {
				Dust.NewDustPerfect(owner.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1f).noGravity = true;
			}
		}

		/// <summary>Only plain shots are rewritten: no minions, held weapons, whips, yoyos, boomerangs, or this wave's effect projectiles.</summary>
		private static bool Rewritable(Projectile p) {
			if (p.minion || p.sentry || p.IsMinionOrSentryRelated || ProjectileID.Sets.IsAWhip[p.type] || p.aiStyle == ProjAIStyleID.Yoyo
				|| p.aiStyle == ProjAIStyleID.Boomerang || p.aiStyle == ProjAIStyleID.Spear || p.aiStyle == ProjAIStyleID.ShortSword
				|| p.aiStyle == ProjAIStyleID.HeldProjectile || Main.projPet[p.type] || p.npcProj || p.trap || Wave5Player.IsEffectProjectile(p)) {
				return false;
			}
			if (p.velocity.LengthSquared() < 4f) {
				return false; // zones, puddles, trails and other stationary effects
			}
			ModProjectile mp = p.ModProjectile;
			if (mp == null || mp.Mod.Name != "NotOriginal") {
				return true;
			}
			return mp is not (PixieMote or MeteorMaul or StormShard or LeviathanHarpoonProj or HangingIcicle or CometShot or SandGrain)
				&& !mp.GetType().Name.StartsWith("W5");
		}
	}
}
