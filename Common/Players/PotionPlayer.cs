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

		private int pulseTimer;
		private float fallStartY = -1f;

		public override void ResetEffects() {
			echolocation = false;
			quakestep = false;
			sporeburst = false;
			mirrorglass = false;
			encore = false;
		}

		public override void PostUpdate() {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			if (echolocation) {
				EcholocationPulse();
			}
			QuakestepLanding();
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
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (proj.type != ModContent.ProjectileType<FriendlySporeCloud>()) {
				TrySporeburst(target, hit);
			}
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
