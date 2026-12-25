using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Relics
{
	/// <summary>
	/// Melee relic. Attacks alternate between a long thrust and a wide sweep. Hits build Momentum (+2% damage a stack,
	/// up to 10, fading after 3s without a hit). Right-click dashes toward the cursor, spear first (3s cooldown).
	/// Pressing Down (S) in the air while holding it plunges you to the ground, slamming where you land.
	/// Every effect below is switched on by its trophy.
	/// </summary>
	public class SkyrendHalberd : RelicWeapon
	{
		public int momentum, momentumTimer, attacks, thrusts;
		int dashCooldown, dashTime, plungeTime, plungeCooldown, heartTimer, heraldTimer;
		bool plunging, bounced, downWas;
		Vector2 dashDir;

		const int DashLength = 14;
		/// <summary>Dashing or plunging (for the Colossus effect).</summary>
		public bool Moving => dashTime > 0 || plunging;

		public int MaxMomentum => Has(Trophy.Original) ? 20 : 10;

		public override void SetDefaults() {
			Item.width = 64;
			Item.height = 64;
			Item.damage = 16;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5f;
			Item.useTime = Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<SkyrendStrike>();
			Item.shootSpeed = 1f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (dashTime > 0 || plunging) return false;
			if (player.altFunctionUse == 2) return dashCooldown <= 0;
			return player.ownedProjectileCounts[ModContent.ProjectileType<SkyrendStrike>()] == 0;
		}

		public override float UseSpeedMultiplier(Player player) => base.UseSpeedMultiplier(player) * (Has(Trophy.Clockwork) ? 1.1f : 1f);

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			base.ModifyWeaponDamage(player, ref damage);
			damage += 0.02f * momentum;
		}

		public override void ModifyWeaponCrit(Player player, ref float crit) {
			base.ModifyWeaponCrit(player, ref crit);
			if (Has(Trophy.Lanternkeeper) && !Main.dayTime) crit += 8;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 aim = AimFrom(player);
			if (player.altFunctionUse == 2) {
				Dash(player, aim);
				Projectile.NewProjectile(source, player.MountedCenter, aim, type, damage * 5 / 4, knockback * 1.5f, player.whoAmI, 2, DashLength + 4);
				return false;
			}
			bool sweep = attacks++ % 2 == 1;
			if (!sweep) thrusts++;
			if (Has(Trophy.Rootwarden) && !sweep && player.velocity.LengthSquared() < 0.01f) damage = damage * 115 / 100;
			Projectile.NewProjectile(source, player.MountedCenter, aim, type, damage, knockback, player.whoAmI, sweep ? 1 : 0, player.itemAnimationMax);
			int dmg = WeaponDamage(player);
			Vector2 from = player.MountedCenter + aim * 30f;
			if (sweep) {
				if (Has(Trophy.Gloomcap)) for (int i = -1; i <= 1; i++) Shot(player, ProjectileID.SporeCloud, from, aim.RotatedBy(i * 0.6f) * 3f, dmg / 4);
				if (Has(Trophy.Cantor)) { Projectile w = Bolt(player, from, from + aim, dmg * 2 / 5, W5Style.Music, 0, 10f); w.penetrate = 3; }
				if (Has(Trophy.DukeFishron)) Twister(player, from, aim * 4f, dmg / 3, W5Style.Water);
			}
			else {
				if (Has(Trophy.EaterOfWorlds)) Later(player, 10, () => Bolt(player, player.MountedCenter, player.MountedCenter + aim, dmg / 2, W5Style.Void, 0, 16f).timeLeft = 14);
				if (Has(Trophy.Mirrin)) Bolt(player, player.MountedCenter, player.MountedCenter - aim, dmg * 2 / 5, W5Style.Light, 0, 14f).timeLeft = 20;
				if (Has(Trophy.WallOfFlesh) && thrusts % 5 == 0) Beam(player, player.MountedCenter, player.MountedCenter + aim * 900f, dmg * 3 / 2, W5Style.Fire, 20).penetrate = -1;
				if (Has(Trophy.Plantera) && thrusts % 4 == 0) Bolt(player, from, from + aim - Vector2.UnitY * 0.3f, dmg * 3 / 4, W5Style.Leaf, 2, 10f, 2f);
				if (Has(Trophy.EmpressOfLight)) for (int i = -1; i <= 1; i++) Bolt(player, from, from + aim.RotatedBy(i * 0.2f), dmg / 4, W5Style.Light, 0, 15f);
			}
			return false;
		}

		// ------------------------------------------------------------------ dash, plunge and slam

		void Dash(Player p, Vector2 aim) {
			dashDir = aim;
			dashTime = DashLength;
			dashCooldown = Has(Trophy.Sovereign) ? 90 : 180;
			SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.3f, Volume = 0.7f }, p.Center);
			for (int i = 0; i < 14; i++) Dust.NewDustPerfect(p.Center, DustID.Cloud, -aim.RotatedByRandom(0.6f) * Main.rand.NextFloat(2f, 5f), 0, default, 1.3f).noGravity = true;
		}

		void Plunge(Player p) {
			plunging = true;
			bounced = false;
			plungeTime = 0;
			p.velocity = new Vector2(p.velocity.X * 0.3f, 16f);
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f }, p.Center);
			Projectile.NewProjectile(p.GetSource_ItemUse(Item), p.MountedCenter, Vector2.UnitY, ModContent.ProjectileType<SkyrendStrike>(), WeaponDamage(p), Item.knockBack, p.whoAmI, 3, 240);
		}

		void Slam(Player p) {
			int dmg = WeaponDamage(p) * 3 / 2;
			if (Has(Trophy.Skeletron)) dmg = dmg * 3 / 2;
			float radius = Has(Trophy.Golem) ? 9f : 6f;
			Projectile b = Burst(p, p.Bottom, radius, dmg, W5Style.Sand);
			if (Has(Trophy.Golem)) b.knockBack = 14f;
			SoundEngine.PlaySound(SoundID.Item14, p.Bottom);
			Terraria.Graphics.CameraModifiers.PunchCameraModifier punch = new(p.Bottom, Vector2.UnitY, 6f, 8f, 16, 800f, "Skyrend");
			Main.instance.CameraModifiers.Add(punch);
			int half = dmg / 2;
			if (Has(Trophy.Burrowmother)) for (int i = 0; i < 4; i++) Bolt(p, p.Bottom, p.Bottom + new Vector2(i < 2 ? -1 : 1, -1.2f - i % 2 * 0.6f), half / 2, W5Style.Sand, 2, 8f);
			if (Has(Trophy.Deerclops)) for (int i = 1; i <= 4; i++) { int k = i; Later(p, k * 5, () => { Burst(p, p.Bottom + new Vector2(k * 40, 0), 2f, half / 2, W5Style.Ice); Burst(p, p.Bottom - new Vector2(k * 40, 0), 2f, half / 2, W5Style.Ice); }); }
			if (Has(Trophy.QueenSlime)) for (int i = 0; i < 3; i++) Shot(p, ProjectileID.CrystalShard, p.Bottom - Vector2.UnitY * 10f, new Vector2(Main.rand.NextFloat(-4f, 4f), -7f), half / 3);
			List<NPC> near = Near(p.Center, 30f);
			if (Has(Trophy.Destroyer)) for (int i = 0; i < Math.Min(3, near.Count); i++) Lightning(p, near[i].Center, half / 2, W5Style.Electric);
			if (Has(Trophy.LunaticCultist)) for (int i = 0; i < Math.Min(5, near.Count); i++) { NPC t = near[i]; Later(p, 8 + i * 4, () => { if (t.active) Lightning(p, t.Center, half, W5Style.Electric); }); }
			if (Has(Trophy.SkeletronPrime)) for (int i = 0; i < 4; i++) Bolt(p, p.Center, p.Center + (MathHelper.PiOver2 * i).ToRotationVector2(), half / 2, W5Style.Steel, 9, 7f);
			if (Has(Trophy.MoonLord)) for (int i = 0; i < 8; i++) Bolt(p, p.Center, p.Center + (MathHelper.PiOver4 * i).ToRotationVector2(), half / 2, W5Style.Lunar, 1, 9f);
			if (Has(Trophy.Unwritten)) { Vector2 at = p.Bottom; for (int i = 1; i <= 9; i++) Later(p, i * 20, () => Burst(p, at, 4f, half / 3, W5Style.Void)); }
			if (Has(Trophy.KingSlime) && !bounced) {
				bounced = true;
				p.velocity.Y = -9f;
				plungeTime = -12; // a short hop up, then down again for a smaller slam
				return;
			}
			plunging = false;
			plungeCooldown = 30;
		}

		// ------------------------------------------------------------------ effects

		public override void RelicUpdate(Player player, bool held) {
			if (dashCooldown > 0) dashCooldown--;
			if (plungeCooldown > 0) plungeCooldown--;
			if (heartTimer > 0) heartTimer--;
			if (heraldTimer > 0) heraldTimer--;
			if (momentumTimer > 0 && --momentumTimer == 0) {
				momentum = Has(Trophy.Archivist) ? momentum / 2 : 0;
				if (momentum > 0) momentumTimer = 180;
			}
			if (held && Has(Trophy.Lanternkeeper)) Lighting.AddLight(player.Center, 0.9f, 0.75f, 0.4f);
			if (Has(Trophy.Retinazer) && held && momentum >= MaxMomentum && player.whoAmI == Main.myPlayer && Main.GameUpdateCount % 60 == 0) {
				Shot(player, ProjectileID.MiniRetinaLaser, player.MountedCenter, AimFrom(player) * 14f, WeaponDamage(player) / 2);
			}
			// Down (S) pressed in the air while holding the halberd: plunge.
			if (player.whoAmI == Main.myPlayer) {
				bool down = player.controlDown;
				bool airborne = player.velocity.Y != 0f && !player.mount.Active && player.grappling[0] < 0;
				if (held && down && !downWas && airborne && !plunging && dashTime <= 0 && plungeCooldown <= 0) Plunge(player);
				downWas = down;
			}
			if (dashTime > 0) {
				dashTime--;
				float speed = Has(Trophy.Cartographer) ? 19.5f : 15f;
				player.velocity = dashDir * speed;
				player.fallStart = (int)(player.position.Y / 16f);
				player.ChangeDir(dashDir.X >= 0 ? 1 : -1);
				if (Main.rand.NextBool(2)) Dust.NewDustPerfect(player.Center + Main.rand.NextVector2Circular(10f, 16f), DustID.Cloud, -dashDir * 2f, 100, default, 1.1f).noGravity = true;
				if (dashTime == 0) player.velocity *= 0.35f;
			}
			if (!plunging) return;
			plungeTime++;
			player.fallStart = (int)(player.position.Y / 16f); // no fall damage while plunging
			if (plungeTime > 0) player.velocity.Y = Math.Max(player.velocity.Y, 16f);
			if (plungeTime % 2 == 0) Dust.NewDustPerfect(player.Bottom, DustID.Cloud, Vector2.Zero, 100, default, 1.1f).noGravity = true;
			if (plungeTime > 2 && player.velocity.Y == 0f || plungeTime > 300) Slam(player);
		}

		public override void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Projectile proj) {
			if (Has(Trophy.Penumbra) && target.life < target.lifeMax / 4) modifiers.FinalDamage *= 1.3f;
		}

		public override void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			momentum = Math.Min(MaxMomentum, momentum + 1);
			momentumTimer = Has(Trophy.Archivist) ? 360 : 180;
			bool sweep = proj != null && proj.type == ModContent.ProjectileType<SkyrendStrike>() && proj.ai[0] == 1;
			int dmg = WeaponDamage(player);
			if (Has(Trophy.EyeOfCthulhu) && hit.Crit && !sweep) Bolt(player, target.Center, target.Center + Main.rand.NextVector2Unit(), dmg / 3, W5Style.Light, 1, 9f);
			if (Has(Trophy.BrainOfCthulhu) && Main.rand.NextBool(10)) target.AddBuff(BuffID.Confused, 180);
			if (Has(Trophy.QueenBee) && sweep && Main.rand.NextBool(3)) Shot(player, ProjectileID.Bee, target.Center, Main.rand.NextVector2Circular(4f, 4f), dmg / 4);
			if (Has(Trophy.Cinderbell)) target.AddBuff(BuffID.OnFire3, 240);
			if (Has(Trophy.Spazmatism)) target.AddBuff(BuffID.CursedInferno, 180);
			if (Has(Trophy.Rimeheart)) target.AddBuff(BuffID.Frostburn2, 180);
			if (Has(Trophy.Refractor) && hit.Crit) {
				List<NPC> others = Near(target.Center, 18f, target.whoAmI);
				for (int i = 0; i < Math.Min(3, others.Count); i++) Beam(player, target.Center, others[i].Center, dmg / 3, W5Style.Light);
			}
			if (Has(Trophy.Heartbloom) && momentum >= MaxMomentum && heartTimer <= 0) { player.Heal(1); heartTimer = 20; }
			if (Has(Trophy.Mimesis) && Main.rand.NextBool(7)) Strike(player, target, damageDone);
		}

		public override void OnRelicKill(Player player, NPC target, int damageDone, Projectile proj) {
			if (Has(Trophy.Matriarch)) player.Heal(3);
			if (Has(Trophy.Herald) && heraldTimer <= 0) { dashCooldown = 0; heraldTimer = 60; }
		}

		public override void ModifyRelicHurt(Player player, ref Player.HurtModifiers modifiers, bool held) {
			if (Has(Trophy.Colossus) && Moving) modifiers.FinalDamage *= 0.75f;
		}
	}

	/// <summary>
	/// The held halberd: thrust (ai0 = 0), sweep (1), dash (2) or plunge (3); ai1 = duration. Drawn from the item's
	/// own art with a longer handle (diagonal, pointing up-right), held at the grip in the player's hand, so a thrust
	/// reads as the arm pushing the polearm forward rather than a thrown spear.
	/// </summary>
	public class SkyrendStrike : ModProjectile
	{
		/// <summary>Where the hand holds it, in the 84x84 sprite (40px up the shaft from the butt), and the reach from there to the spear tip.</summary>
		static readonly Vector2 GripPixel = new Vector2(30f, 53f);
		const float Tip = 75f;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.ownerHitCheck = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.timeLeft = 2;
		}

		int Mode => (int)Projectile.ai[0];
		float Progress => Projectile.localAI[0] / Math.Max(1f, Projectile.ai[1]);

		float Angle {
			get {
				float aim = Projectile.velocity.ToRotation();
				return Mode switch {
					1 => aim + MathHelper.Lerp(-1.9f, 1.9f, MathHelper.SmoothStep(0f, 1f, Progress)) * Projectile.direction,
					3 => MathHelper.PiOver2 - 0.35f * Projectile.direction,
					_ => aim,
				};
			}
		}

		/// <summary>How far the grip is pushed out from the hand along the polearm.</summary>
		float Push => Mode switch {
			0 => -12f + 34f * (float)Math.Sin(Math.Min(1f, Progress * 1.25f) * MathHelper.Pi),
			1 => 2f,
			2 => 16f,
			_ => 6f,
		};

		Vector2 Grip(Player p) => p.MountedCenter + new Vector2(0f, 2f) + Angle.ToRotationVector2() * (6f + Push);

		public override void AI() {
			Player p = Main.player[Projectile.owner];
			if (!p.active || p.dead) { Projectile.Kill(); return; }
			if (Projectile.localAI[0] == 0f) Projectile.direction = Mode == 3 ? p.direction : Projectile.velocity.X >= 0 ? 1 : -1;
			Projectile.localAI[0]++;
			bool alive = Projectile.localAI[0] < Projectile.ai[1];
			if (Mode == 3 && Projectile.localAI[0] > 4 && p.velocity.Y <= 0.1f) alive = false; // plunge ends on landing
			if (alive) Projectile.timeLeft = 2;
			p.heldProj = Projectile.whoAmI;
			if (Mode != 3) p.ChangeDir(Projectile.direction);
			p.itemTime = p.itemAnimation = Math.Max(p.itemAnimation, 2);
			p.itemRotation = (float)Math.Atan2(Math.Sin(Angle) * p.direction, Math.Cos(Angle) * p.direction);
			p.SetCompositeArmFront(true, Push > 10f ? Player.CompositeArmStretchAmount.Full : Player.CompositeArmStretchAmount.ThreeQuarters, Angle - MathHelper.PiOver2);
			Projectile.Center = Grip(p) + Angle.ToRotationVector2() * (Tip * 0.5f);
			Projectile.rotation = Angle;
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Grip(p) + Angle.ToRotationVector2() * Tip, DustID.GoldFlame, Vector2.Zero, 0, default, 0.9f).noGravity = true;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Player p = Main.player[Projectile.owner];
			Vector2 dir = Angle.ToRotationVector2();
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Grip(p) - dir * 10f, Grip(p) + dir * Tip, Mode == 1 ? 22f : 16f, ref _);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.HitDirectionOverride = target.Center.X > Main.player[Projectile.owner].Center.X ? 1 : -1;
		}

		public override bool PreDraw(ref Color lightColor) {
			Player p = Main.player[Projectile.owner];
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			// The sprite points up-right (-45 degrees). Facing left it is mirrored (pointing up-left, -135 degrees), which
			// also keeps the axe blade on the underside.
			bool left = Projectile.direction < 0;
			float rotation = Angle + (left ? MathHelper.PiOver4 * 3f : MathHelper.PiOver4);
			Vector2 origin = left ? new Vector2(tex.Width - 1 - GripPixel.X, GripPixel.Y) : GripPixel;
			Main.EntitySpriteDraw(tex, Grip(p) - Main.screenPosition, null, lightColor, rotation, origin, 1f, left ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
			return false;
		}
	}
}
