using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles.Friendly;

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
				|| proj.type == ModContent.ProjectileType<FriendlyFallingStar>();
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
