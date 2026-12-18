using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>Holds the set-bonus flags for the mod's armor sets and implements their effects.</summary>
	public class ArmorSetPlayer : ModPlayer
	{
		public const int MirrorWardCooldownTicks = 25 * 60;
		public const float ResonanceChance = 0.2f;
		public const float ResonanceDamage = 0.4f;

		public bool heartwoodSet;
		public bool resonantSet;
		public bool mimeticSet;
		public bool sporeweaveSet;
		public bool tidecallerSet;
		public bool scrivenerSet;
		public bool emberBronzeSet;
		public bool rimeglassSet;
		public bool starfallSet;
		public bool mirageSet;
		public bool prismSet;
		public bool primordialSet;

		public const int MirageShots = 6;
		public const int PrismInterval = 4 * 60;
		public const int OriginInterval = 8 * 60;
		private int mirageCounter;
		private int prismTimer;
		private int originTimer;

		public const int TollHits = 10;
		public const int StarfallHits = 5;
		private int tollCounter;
		private int starfallCounter;
		private int shatterCooldown;

		public const int UndertowHits = 6;
		private int undertowCounter;
		private int sporeBloomCooldown;

		private int resonanceCooldown;

		public override void ResetEffects() {
			heartwoodSet = false;
			resonantSet = false;
			mimeticSet = false;
			sporeweaveSet = false;
			tidecallerSet = false;
			scrivenerSet = false;
			emberBronzeSet = false;
			rimeglassSet = false;
			starfallSet = false;
			mirageSet = false;
			prismSet = false;
			primordialSet = false;
		}

		public override bool Shoot(Item item, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Mirage: every 6th ranged shot is fired a second time.
			if (mirageSet && item.DamageType.CountsAsClass(DamageClass.Ranged) && !item.channel && ++mirageCounter >= MirageShots) {
				mirageCounter = 0;
				Projectile.NewProjectile(source, position, velocity.RotatedBy(Main.rand.NextFloat(-0.08f, 0.08f)), type, damage, knockback, Player.whoAmI);
				for (int i = 0; i < 4; i++) {
					Dust.NewDustPerfect(position, DustID.Sand, velocity.RotatedByRandom(0.4f) * 0.3f, 100, default, 0.9f).noGravity = true;
				}
			}
			return true;
		}

		public override void PostUpdate() {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			// Prism: every 4 seconds each minion fires a prism bolt at the nearest enemy.
			if (prismSet && ++prismTimer >= PrismInterval) {
				prismTimer = 0;
				foreach (Projectile minion in Main.ActiveProjectiles) {
					if (minion.owner != Player.whoAmI || !minion.minion) {
						continue;
					}
					NPC target = TargetingHelper.ClosestTarget(minion.Center, 600f);
					if (target != null) {
						Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Prism"), minion.Center,
							(target.Center - minion.Center).SafeNormalize(Vector2.UnitX) * 12f, ModContent.ProjectileType<FriendlyPrismBolt>(),
							(int)Player.GetTotalDamage(DamageClass.Summon).ApplyTo(30), 1f, Player.whoAmI, 0f, Main.rand.Next(3));
						p.DamageType = DamageClass.Summon;
					}
				}
			}
			if (primordialSet && originTimer < OriginInterval) {
				originTimer++;
			}
			else if (primordialSet && Main.rand.NextBool(5)) {
				Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2CircularEdge(28f, 28f), DustID.RainbowMk2, Vector2.Zero, 0,
					Main.hslToRgb(Main.rand.NextFloat(), 0.6f, 0.8f), 0.9f).noGravity = true;
			}
		}

		/// <summary>Primordial: the charged hit fires a burst from every class.</summary>
		private void TryOrigin(NPC target, NPC.HitInfo hit) {
			if (!primordialSet || originTimer < OriginInterval) {
				return;
			}
			originTimer = 0;
			var src = Player.GetSource_FromThis("Origin");
			int damage = System.Math.Max(50, (int)(hit.SourceDamage * 0.5f));
			Vector2 toTarget = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
			SoundEngine.PlaySound(SoundID.Item119 with { Volume = 0.6f }, Player.Center);
			Projectile w = Projectile.NewProjectileDirect(src, Player.Center, toTarget * 12f, ModContent.ProjectileType<WaterWave>(), damage, 4f, Player.whoAmI);
			w.DamageType = DamageClass.Melee;
			for (int i = -1; i <= 1; i++) {
				Projectile.NewProjectile(src, Player.Center, toTarget.RotatedBy(i * 0.25f) * 12f, ModContent.ProjectileType<EchoArrow>(), damage / 2, 2f, Player.whoAmI);
			}
			Projectile.NewProjectile(src, Player.Center, toTarget * 12f, ModContent.ProjectileType<ParadoxOrb>(), damage, 3f, Player.whoAmI);
			Projectile.NewProjectile(src, target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(), damage, 0f, Player.whoAmI, target.whoAmI);
		}

		public override void PostUpdateEquips() {
			if (resonanceCooldown > 0) {
				resonanceCooldown--;
			}
			if (sporeBloomCooldown > 0) {
				sporeBloomCooldown--;
			}
			if (shatterCooldown > 0) {
				shatterCooldown--;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			TryResonance(target, hit);
			TryWaveSetBonuses(target, hit, item.DamageType, false);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			// Echoes never echo again.
			if (proj.type == ModContent.ProjectileType<EchoStrike>()) {
				return;
			}
			TryResonance(target, hit);
			// Set-bonus projectiles never feed the set bonuses again.
			int wave = ModContent.ProjectileType<WaterWave>();
			int cloud = ModContent.ProjectileType<FriendlySporeCloud>();
			bool fromSetBonus = proj.type == ModContent.ProjectileType<ReverbShockwave>() || proj.type == ModContent.ProjectileType<FriendlyIceShard>()
				|| proj.type == ModContent.ProjectileType<FriendlyFallingStar>() || proj.type == ModContent.ProjectileType<EchoStrike>()
				|| proj.type == ModContent.ProjectileType<FriendlyPrismBolt>();
			if (proj.type != wave && proj.type != cloud && !fromSetBonus) {
				TryWaveSetBonuses(target, hit, proj.DamageType, proj.IsMinionOrSentryRelated);
			}
		}

		/// <summary>Sporeweave (magic), Tidecaller (melee) and Scrivener (summon) set bonuses. Local player only.</summary>
		private void TryWaveSetBonuses(NPC target, NPC.HitInfo hit, DamageClass damageClass, bool fromMinion) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			if (sporeweaveSet && damageClass.CountsAsClass(DamageClass.Magic) && sporeBloomCooldown <= 0 && Main.rand.NextBool(4)) {
				sporeBloomCooldown = 20;
				Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("SporeBloom"), target.Center, Vector2.Zero,
					ModContent.ProjectileType<FriendlySporeCloud>(), System.Math.Max(1, (int)(hit.SourceDamage * 0.3f)), 0f, Player.whoAmI, 0.9f);
				p.DamageType = DamageClass.Magic;
			}
			if (tidecallerSet && damageClass.CountsAsClass(DamageClass.Melee)) {
				undertowCounter++;
				if (undertowCounter >= UndertowHits) {
					undertowCounter = 0;
					Vector2 dir = new Vector2(Player.direction, 0f);
					int damage = (int)Player.GetTotalDamage(DamageClass.Melee).ApplyTo(60);
					Projectile.NewProjectile(Player.GetSource_FromThis("Undertow"), Player.Center, dir * 12f, ModContent.ProjectileType<WaterWave>(), damage, 6f, Player.whoAmI);
					SoundEngine.PlaySound(SoundID.Item21, Player.Center);
				}
			}
			if (scrivenerSet && fromMinion) {
				target.AddBuff(ModContent.BuffType<Inscribed>(), 240);
			}
			TryWave3SetBonuses(target, hit, damageClass);
			TryOrigin(target, hit);
		}

		/// <summary>Ember Bronze (melee), Rimeglass (magic) and Starfall (ranged) set bonuses. Local player only.</summary>
		private void TryWave3SetBonuses(NPC target, NPC.HitInfo hit, DamageClass damageClass) {
			if (emberBronzeSet && damageClass.CountsAsClass(DamageClass.Melee) && ++tollCounter >= TollHits) {
				tollCounter = 0;
				int damage = (int)Player.GetTotalDamage(DamageClass.Melee).ApplyTo(40);
				Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Toll"), Player.Center, Vector2.Zero,
					ModContent.ProjectileType<ReverbShockwave>(), damage, 5f, Player.whoAmI);
				p.DamageType = DamageClass.Melee;
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.5f }, Player.Center);
			}
			if (rimeglassSet && hit.Crit && damageClass.CountsAsClass(DamageClass.Magic) && shatterCooldown <= 0) {
				shatterCooldown = 10;
				for (int i = 0; i < 3; i++) {
					Vector2 vel = new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-6f, -2f));
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Shatter"), target.Center, vel,
						ModContent.ProjectileType<FriendlyIceShard>(), System.Math.Max(1, (int)(hit.SourceDamage * 0.3f)), 0f, Player.whoAmI);
					p.DamageType = DamageClass.Magic;
				}
			}
			if (starfallSet && damageClass.CountsAsClass(DamageClass.Ranged) && ++starfallCounter >= StarfallHits) {
				starfallCounter = 0;
				int damage = (int)Player.GetTotalDamage(DamageClass.Ranged).ApplyTo(80);
				FriendlyFallingStar.CallOn(Player.GetSource_FromThis("Starfall"), target.Center, damage, Player.whoAmI, DamageClass.Ranged);
			}
		}

		private void TryResonance(NPC target, NPC.HitInfo hit) {
			if (!resonantSet || Player.whoAmI != Main.myPlayer || resonanceCooldown > 0 || Main.rand.NextFloat() >= ResonanceChance) {
				return;
			}
			resonanceCooldown = 6; // stops very fast multi-hit weapons from spamming echoes
			Projectile.NewProjectile(Player.GetSource_FromThis("Resonance"), target.Center, Vector2.Zero,
				ModContent.ProjectileType<EchoStrike>(), System.Math.Max(1, (int)(hit.SourceDamage * ResonanceDamage)), 0f, Player.whoAmI, target.whoAmI);
		}

		public override bool FreeDodge(Player.HurtInfo info) {
			if (!mimeticSet || Player.HasBuff(ModContent.BuffType<MirrorWardCooldown>())) {
				return false;
			}
			Player.AddBuff(ModContent.BuffType<MirrorWardCooldown>(), MirrorWardCooldownTicks);
			Player.SetImmuneTimeForAllTypes(Player.longInvince ? 100 : 60);
			SoundEngine.PlaySound(SoundID.Shatter, Player.Center);
			for (int i = 0; i < 30; i++) {
				Dust.NewDustPerfect(Player.Center, DustID.GemDiamond, Main.rand.NextVector2Circular(7, 7), 100, default, 1.3f).noGravity = true;
			}
			if (Player.whoAmI == Main.myPlayer) {
				int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(150);
				for (int i = 0; i < 8; i++) {
					Vector2 vel = (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 9f;
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("MirrorWard"), Player.Center, vel,
						ModContent.ProjectileType<MirrorShard>(), damage, 2f, Player.whoAmI, 1f);
					p.DamageType = DamageClass.Generic;
				}
			}
			return true;
		}
	}
}
