using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Common.Players
{
	/// <summary>Effects of the mod's five potions. None of them are plain stat boosts.</summary>
	public class PotionPlayer : ModPlayer
	{
		public const int EncoreCooldownTicks = 120 * 60;
		public const float MirrorglassChance = 0.15f;

		public bool echolocation;
		public bool quakestep;
		public bool sporeburst;
		public bool mirrorglass;
		public bool encore;
		public bool harvest;
		public bool blink;
		public bool bounty;
		public bool ricochet;
		public bool stormlink;
		public bool secondWind;
		public bool equilibrium;
		public bool undertow;
		public bool recoil;
		public bool afterimage;
		private int afterimageCooldown;

		private int blinkDir;
		private int blinkCooldown;
		private int bountyTimer;
		private int stormCooldown;
		public const int BlinkTiles = 10;

		private int pulseTimer;
		private float fallStartY = -1f;

		public override void ResetEffects() {
			echolocation = false;
			quakestep = false;
			sporeburst = false;
			mirrorglass = false;
			encore = false;
			harvest = false;
			blink = false;
			bounty = false;
			ricochet = false;
			stormlink = false;
			secondWind = false;
			equilibrium = false;
			undertow = false;
			recoil = false;
			afterimage = false;

			// Double-tap detection, same approach as ExampleMod's dash. Only left/right.
			if (Player.controlRight && Player.releaseRight && Player.doubleTapCardinalTimer[2] < 15 && Player.doubleTapCardinalTimer[3] == 0) {
				blinkDir = 1;
			}
			else if (Player.controlLeft && Player.releaseLeft && Player.doubleTapCardinalTimer[3] < 15 && Player.doubleTapCardinalTimer[2] == 0) {
				blinkDir = -1;
			}
			else {
				blinkDir = 0;
			}
		}

		// ---------------- Blink ----------------
		public override void PreUpdateMovement() {
			if (blinkCooldown > 0) {
				blinkCooldown--;
			}
			if (!blink || blinkDir == 0 || blinkCooldown > 0 || Player.mount.Active || Player.dashType != 0 || Player.whoAmI != Main.myPlayer) {
				return;
			}
			int dir = blinkDir;
			// Take the farthest free spot up to BlinkTiles away.
			for (int tiles = BlinkTiles; tiles >= 2; tiles--) {
				Vector2 target = Player.position + new Vector2(dir * tiles * 16f, 0f);
				if (!Collision.SolidCollision(target, Player.width, Player.height)) {
					for (int i = 0; i < 20; i++) {
						Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.PurpleTorch, 0, 0, 100, default, 1.3f).noGravity = true;
					}
					Player.position = target;
					Player.fallStart = (int)(Player.position.Y / 16f);
					for (int i = 0; i < 20; i++) {
						Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.PurpleTorch, 0, 0, 100, default, 1.3f).noGravity = true;
					}
					SoundEngine.PlaySound(SoundID.Item8, Player.Center);
					blinkCooldown = 90;
					break;
				}
			}
		}

		public override void PostUpdate() {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			if (echolocation) {
				EcholocationPulse();
			}
			QuakestepLanding();
			if (bounty) {
				BountyTick();
			}
			if (stormCooldown > 0) {
				stormCooldown--;
			}
			if (afterimageCooldown > 0) {
				afterimageCooldown--;
			}
		}

		// ---------------- Second Wind / Afterimage (on hurt) ----------------
		public override void OnHurt(Player.HurtInfo info) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			if (secondWind && Player.statLife < Player.statLifeMax2 / 4 && !Player.HasBuff(ModContent.BuffType<SecondWindCooldown>())) {
				Player.AddBuff(ModContent.BuffType<SecondWindRegen>(), 120);
				Player.AddBuff(ModContent.BuffType<SecondWindCooldown>(), 30 * 60);
				SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.6f }, Player.Center);
			}
			if (afterimage && afterimageCooldown <= 0) {
				afterimageCooldown = 60;
				int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(30 + info.Damage * 2);
				Projectile.NewProjectile(Player.GetSource_FromThis("Afterimage"), Player.Center, Vector2.Zero, ModContent.ProjectileType<AfterimageBlast>(), damage, 5f, Player.whoAmI);
			}
		}

		// ---------------- Undertow ----------------
		private void Undertow(NPC target, ref NPC.HitModifiers modifiers) {
			if (undertow && !target.boss) {
				modifiers.HitDirectionOverride = Player.Center.X < target.Center.X ? -1 : 1;
			}
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => Undertow(target, ref modifiers);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) => Undertow(target, ref modifiers);

		// ---------------- Recoil ----------------
		public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (recoil && item.DamageType.CountsAsClass(DamageClass.Ranged) && !Player.mount.Active) {
				Vector2 push = -velocity.SafeNormalize(Vector2.Zero) * MathHelper.Clamp(item.useTime / 6f, 1.5f, 5f);
				Player.velocity += push;
				if (Player.velocity.Y < -12f) {
					Player.velocity.Y = -12f;
				}
				Player.fallStart = (int)(Player.position.Y / 16f);
			}
			return true;
		}

		// ---------------- Bounty ----------------
		private void BountyTick() {
			if (++bountyTimer < 60) {
				return;
			}
			bountyTimer = 0;
			int mark = ModContent.BuffType<BountyMark>();
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.HasBuff(mark)) {
					return; // someone already carries the bounty
				}
			}
			NPC pick = null;
			int seen = 0;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.CanBeChasedBy() && !npc.boss && Vector2.Distance(npc.Center, Player.Center) < 1200f && Main.rand.Next(++seen) == 0) {
					pick = npc; // reservoir sampling: a uniformly random eligible enemy
				}
			}
			pick?.AddBuff(mark, 60 * 60);
		}

		private void PayBounty(NPC target) {
			int copper = (int)System.Math.Max(2000, target.value * 3);
			var source = Player.GetSource_FromThis("Bounty");
			int gold = copper / 10000;
			int silver = copper % 10000 / 100;
			if (gold > 0) {
				Item.NewItem(source, target.getRect(), ItemID.GoldCoin, gold);
			}
			if (silver > 0) {
				Item.NewItem(source, target.getRect(), ItemID.SilverCoin, silver);
			}
			SoundEngine.PlaySound(SoundID.CoinPickup, target.Center);
			CombatText.NewText(target.getRect(), new Color(255, 215, 80), Terraria.Localization.Language.GetTextValue("Mods.NotOriginal.Misc.BountyClaimed"));
		}

		// ---------------- Harvest / Stormlink / Bounty payouts (all on-hit) ----------------
		private void OnAnyHit(NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			if (target.life <= 0) {
				if (harvest && !target.SpawnedFromStatue && target.lifeMax > 5 && Main.rand.NextFloat() < 0.15f) {
					Item.NewItem(Player.GetSource_FromThis("Harvest"), target.getRect(), ItemID.Heart);
				}
				if (bounty && target.HasBuff(ModContent.BuffType<BountyMark>())) {
					PayBounty(target);
				}
			}
			if (stormlink && hit.Crit && stormCooldown <= 0 && (proj == null || proj.type != ModContent.ProjectileType<PointStrike>())) {
				NPC next = null;
				float best = 400f;
				foreach (NPC npc in Main.ActiveNPCs) {
					float d = Vector2.Distance(npc.Center, target.Center);
					if (npc.whoAmI != target.whoAmI && npc.CanBeChasedBy() && d < best) {
						best = d;
						next = npc;
					}
				}
				if (next != null) {
					stormCooldown = 8;
					Projectile.NewProjectile(Player.GetSource_FromThis("Stormlink"), next.Center, Vector2.Zero, ModContent.ProjectileType<PointStrike>(),
						System.Math.Max(1, hit.SourceDamage / 2), 0f, Player.whoAmI);
					SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.4f }, next.Center);
					// draw the arc as a jagged dust line
					Vector2 from = target.Center;
					Vector2 to = next.Center;
					for (int i = 0; i <= 12; i++) {
						Vector2 pos = Vector2.Lerp(from, to, i / 12f) + Main.rand.NextVector2Circular(6f, 6f);
						Dust.NewDustPerfect(pos, DustID.Electric, Vector2.Zero, 0, default, 0.9f).noGravity = true;
					}
				}
			}
		}

		// ---------------- Echolocation ----------------
		private void EcholocationPulse() {
			if (++pulseTimer < 180) {
				return;
			}
			pulseTimer = 0;
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.15f, Pitch = 0.8f }, Player.Center);
			for (int i = 0; i < 36; i++) {
				Vector2 dir = (MathHelper.TwoPi * i / 36f).ToRotationVector2();
				Dust d = Dust.NewDustPerfect(Player.Center + dir * 30f, DustID.BlueTorch, dir * 9f, 150, default, 0.9f);
				d.noGravity = true;
			}
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.friendly && npc.lifeMax > 5 && Vector2.Distance(npc.Center, Player.Center) < 1500f) {
					// quiet: this is a purely visual, local effect
					npc.AddBuff(ModContent.BuffType<Echolocated>(), 200, quiet: true);
				}
			}
		}

		// ---------------- Quakestep ----------------
		private void QuakestepLanding() {
			bool grounded = Player.velocity.Y == 0f;
			if (!quakestep || Player.mount.Active || Player.gravDir != 1f) {
				fallStartY = -1f;
				return;
			}
			if (!grounded && Player.velocity.Y > 0f && fallStartY < 0f) {
				fallStartY = Player.position.Y;
			}
			else if (Player.velocity.Y < 0f) {
				fallStartY = -1f; // jumping up resets
			}
			else if (grounded && fallStartY >= 0f) {
				float tiles = (Player.position.Y - fallStartY) / 16f;
				fallStartY = -1f;
				if (tiles >= 15f) {
					int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(System.Math.Min(200f, 20f + (tiles - 15f) * 4f));
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Quakestep"), Player.Bottom, Vector2.Zero,
						ModContent.ProjectileType<ReverbShockwave>(), damage, 6f, Player.whoAmI);
					p.DamageType = DamageClass.Generic;
					SoundEngine.PlaySound(SoundID.Item14, Player.Bottom);
					for (int i = 0; i < 30; i++) {
						Dust.NewDustDirect(Player.BottomLeft, Player.width, 4, DustID.Dirt, Main.rand.NextFloat(-6, 6), -Main.rand.NextFloat(1, 4)).noGravity = false;
					}
				}
			}
		}

		// ---------------- Sporeburst ----------------
		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			TrySporeburst(target, hit);
			OnAnyHit(target, hit, null);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (proj.type != ModContent.ProjectileType<FriendlySporeCloud>()) {
				TrySporeburst(target, hit);
			}
			OnAnyHit(target, hit, proj);
		}

		private void TrySporeburst(NPC target, NPC.HitInfo hit) {
			if (!sporeburst || target.life > 0 || Player.whoAmI != Main.myPlayer || target.SpawnedFromStatue) {
				return;
			}
			int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(20) + hit.SourceDamage / 4;
			Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Sporeburst"), target.Center, Vector2.Zero,
				ModContent.ProjectileType<FriendlySporeCloud>(), damage, 0f, Player.whoAmI, 1.2f);
			p.DamageType = DamageClass.Generic;
		}

		// ---------------- Mirrorglass ----------------
		public override bool FreeDodge(Player.HurtInfo info) {
			if (!mirrorglass || info.DamageSource.SourceProjectileType <= 0 || Main.rand.NextFloat() >= MirrorglassChance) {
				return false;
			}
			Player.SetImmuneTimeForAllTypes(40);
			SoundEngine.PlaySound(SoundID.Item150 with { Volume = 0.7f }, Player.Center);
			for (int i = 0; i < 15; i++) {
				Dust.NewDustPerfect(Player.Center, DustID.GemDiamond, Main.rand.NextVector2Circular(5, 5), 100, default, 1.1f).noGravity = true;
			}
			if (Player.whoAmI == Main.myPlayer) {
				NPC target = TargetingHelper.ClosestTarget(Player.Center, 900f);
				Vector2 vel = target != null ? (target.Center - Player.Center).SafeNormalize(Vector2.UnitX) * 12f : new Vector2(Player.direction * 12f, 0f);
				int damage = System.Math.Max(30, info.SourceDamage * 2);
				Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Mirrorglass"), Player.Center, vel,
					ModContent.ProjectileType<MirrorShard>(), damage, 2f, Player.whoAmI, 1f);
				p.DamageType = DamageClass.Generic;
			}
			return true;
		}

		// ---------------- Encore ----------------
		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			if (!encore || Player.HasBuff(ModContent.BuffType<EncoreCooldown>())) {
				return true;
			}
			Player.statLife = Player.statLifeMax2 / 4;
			Player.HealEffect(Player.statLife);
			Player.AddBuff(ModContent.BuffType<EncoreCooldown>(), EncoreCooldownTicks);
			Player.SetImmuneTimeForAllTypes(120);
			SoundEngine.PlaySound(SoundID.Item4, Player.Center);
			for (int i = 0; i < 40; i++) {
				Dust.NewDustPerfect(Player.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(8, 8), 0, default, 1.6f).noGravity = true;
			}
			return false;
		}
	}
}
