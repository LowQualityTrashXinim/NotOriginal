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
	/// up to 10, fading after 3s without a hit). Right-click leaps toward the cursor; landing slams the ground.
	/// Every effect below is switched on by its trophy.
	/// </summary>
	public class SkyrendHalberd : RelicWeapon
	{
		public int momentum, momentumTimer, attacks, thrusts;
		int leapCooldown, leapTime, heartTimer, heraldTimer;
		bool leaping, bounced;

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
			if (player.altFunctionUse == 2) return !leaping && leapCooldown <= 0;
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
				Leap(player, aim);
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

		// ------------------------------------------------------------------ leap and slam

		void Leap(Player p, Vector2 aim) {
			float power = Has(Trophy.Cartographer) ? 15.5f : 12f;
			Vector2 v = new Vector2(aim.X * power, Math.Min(aim.Y * power, -7f));
			p.velocity = v;
			leaping = true;
			bounced = false;
			leapTime = 0;
			leapCooldown = Has(Trophy.Sovereign) ? 120 : 240;
			SoundEngine.PlaySound(SoundID.DoubleJump, p.Center);
			for (int i = 0; i < 16; i++) Dust.NewDustPerfect(p.Bottom, DustID.Cloud, Main.rand.NextVector2Circular(3f, 1f), 0, default, 1.4f);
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
				leapTime = 0;
				return; // stay leaping for one smaller bounce
			}
			leaping = false;
		}

		// ------------------------------------------------------------------ effects

		public override void RelicUpdate(Player player, bool held) {
			if (leapCooldown > 0) leapCooldown--;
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
			if (!leaping) return;
			leapTime++;
			player.fallStart = (int)(player.position.Y / 16f); // no fall damage while leaping
			if (leapTime % 3 == 0) Dust.NewDustPerfect(player.Bottom, DustID.Cloud, Vector2.Zero, 100, default, 1.1f).noGravity = true;
			if (leapTime > 8 && player.velocity.Y == 0f || leapTime > 240) Slam(player);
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
			if (Has(Trophy.Herald) && heraldTimer <= 0) { leapCooldown = 0; heraldTimer = 60; }
		}

		public override void ModifyRelicHurt(Player player, ref Player.HurtModifiers modifiers, bool held) {
			if (Has(Trophy.Colossus) && leaping) modifiers.FinalDamage *= 0.75f;
		}
	}

	/// <summary>The halberd's thrust (ai0 = 0) or sweep (ai0 = 1). ai1 = duration.</summary>
	public class SkyrendStrike : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Relics/SkyrendHalberd";

		const float Length = 96f;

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

		bool Sweep => Projectile.ai[0] == 1;
		float Progress => Projectile.localAI[0] / Math.Max(1f, Projectile.ai[1]);
		float Angle => Sweep ? Projectile.velocity.ToRotation() + MathHelper.Lerp(-1.9f, 1.9f, MathHelper.SmoothStep(0f, 1f, Progress)) * Projectile.direction : Projectile.velocity.ToRotation();
		float Reach => Sweep ? Length * 0.85f : Length * (0.55f + 0.75f * (float)Math.Sin(Progress * MathHelper.Pi));

		public override void AI() {
			Player p = Main.player[Projectile.owner];
			if (!p.active || p.dead) { Projectile.Kill(); return; }
			if (Projectile.localAI[0] == 0f) Projectile.direction = Projectile.velocity.X >= 0 ? 1 : -1;
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] < Projectile.ai[1]) Projectile.timeLeft = 2;
			p.heldProj = Projectile.whoAmI;
			p.ChangeDir(Projectile.direction);
			p.itemRotation = (float)Math.Atan2(Math.Sin(Angle) * p.direction, Math.Cos(Angle) * p.direction);
			p.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Angle - MathHelper.PiOver2);
			Projectile.Center = p.MountedCenter + Angle.ToRotationVector2() * (Reach - 20f);
			Projectile.rotation = Angle;
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(p.MountedCenter + Angle.ToRotationVector2() * Reach, DustID.GoldFlame, Vector2.Zero, 0, default, 0.9f).noGravity = true;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Player p = Main.player[Projectile.owner];
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), p.MountedCenter, p.MountedCenter + Angle.ToRotationVector2() * Reach, 18f, ref _);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.HitDirectionOverride = target.Center.X > Main.player[Projectile.owner].Center.X ? 1 : -1;
		}

		public override bool PreDraw(ref Color lightColor) {
			Player p = Main.player[Projectile.owner];
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			// The sprite points to the top-right, butt at the bottom-left.
			Vector2 butt = p.MountedCenter + Angle.ToRotationVector2() * (Reach - Length);
			Main.EntitySpriteDraw(tex, butt - Main.screenPosition, null, lightColor, Angle + MathHelper.PiOver4, new Vector2(0, tex.Height), Length / (tex.Width * 1.414f), SpriteEffects.None);
			return false;
		}
	}
}
