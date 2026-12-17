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

		private int resonanceCooldown;

		public override void ResetEffects() {
			heartwoodSet = false;
			resonantSet = false;
			mimeticSet = false;
		}

		public override void PostUpdateEquips() {
			if (resonanceCooldown > 0) {
				resonanceCooldown--;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			TryResonance(target, hit);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			// Echoes never echo again.
			if (proj.type == ModContent.ProjectileType<EchoStrike>()) {
				return;
			}
			TryResonance(target, hit);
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
