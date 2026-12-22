using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;
using static NotOriginal.Common.Systems.ResonancePerk;

namespace NotOriginal.Common.Players
{
	/// <summary>Resonance effects on stats and hits. The weapon of a hit is the swung item or the item that fired the projectile.</summary>
	public class ResonancePlayer : ModPlayer
	{
		public int volleyCounter, mirrorCounter;
		int hitCooldown, echoCooldown, burstCooldown, beamCooldown, tickHits, sandHits, starHits, riftHits, ascendHits;
		int prevHeld, heldType, switchTime;
		bool duetReady;

		bool On(int weapon, ResonancePerk perk) => Resonance.Active(Player, weapon, perk);

		IEntitySource Src => Player.GetSource_Misc("Resonance");

		public override void PostUpdateEquips() {
			Item held = Player.HeldItem;
			if (held == null || held.IsAir || !Resonance.Table.ContainsKey(held.type)) {
				return;
			}
			if (On(held.type, Crit)) Player.GetCritChance(held.DamageType) += 10;
			if (On(held.type, Haste)) Player.GetAttackSpeed(held.DamageType) += 0.12f;
			if (On(held.type, Slots)) Player.maxMinions += 1;
		}

		public override void ModifyWeaponDamage(Item item, ref StatModifier damage) {
			if (!Resonance.Table.ContainsKey(item.type)) return;
			if (On(item.type, Overtune)) damage += 0.12f;
			if (On(item.type, Heft)) damage += 0.06f;
		}

		public override void ModifyWeaponKnockback(Item item, ref StatModifier knockback) {
			if (Resonance.Table.ContainsKey(item.type) && On(item.type, Heft)) knockback += 0.25f;
		}

		public override void PostUpdate() {
			if (hitCooldown > 0) hitCooldown--;
			if (echoCooldown > 0) echoCooldown--;
			if (burstCooldown > 0) burstCooldown--;
			if (beamCooldown > 0) beamCooldown--;
			if (switchTime > 0) switchTime--;
			int held = Player.HeldItem.type;
			if (held != heldType && Player.HeldItem.damage > 0) {
				prevHeld = heldType;
				heldType = held;
				switchTime = 300;
				duetReady = prevHeld > 0;
			}
		}

		static int WeaponOf(Projectile proj) {
			if (proj.type == ModContent.ProjectileType<SeekerShard>() || proj.type == ModContent.ProjectileType<EchoStrike>() || Wave5Player.IsEffectProjectile(proj)) return 0;
			return proj.TryGetGlobalProjectile(out ResonanceGlobalProjectile g) ? g.sourceItem : 0;
		}

		// ------------------------------------------------------------------ damage changes

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => Modify(item.type, target, ref modifiers);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) => Modify(WeaponOf(proj), target, ref modifiers);

		void Modify(int weapon, NPC target, ref NPC.HitModifiers m) {
			if (weapon <= 0 || !Resonance.Table.ContainsKey(weapon)) return;
			if (On(weapon, Shatter) && !target.boss && target.HasBuff(ModContent.BuffType<Chilled>())) m.FinalDamage *= 1.25f;
			if (On(weapon, Tidal) && target.HasBuff(BuffID.Wet)) m.FinalDamage *= 1.1f;
			if (On(weapon, Umbral) && target.HasBuff(BuffID.ShadowFlame)) m.FinalDamage *= 1.08f;
			if (On(weapon, Grave) && target.life < target.lifeMax / 4) m.FinalDamage *= 1.2f;
			if (On(weapon, Tick) && ++tickHits % 3 == 0) m.FinalDamage *= 1.35f;
			if (duetReady && switchTime > 0 && Resonance.Linked(weapon, prevHeld, Duet) && Resonance.Owns(Player, prevHeld)) {
				duetReady = false;
				m.FinalDamage *= 1.4f;
				CombatText.NewText(target.Hitbox, new Color(255, 210, 120), "Duet");
			}
		}

		// ------------------------------------------------------------------ hit effects

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnHit(item.type, target, hit, item.DamageType, false);

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			int weapon = WeaponOf(proj);
			if (weapon > 0) OnHit(weapon, target, hit, proj.DamageType, proj.minion || ProjectileID.Sets.MinionShot[proj.type]);
		}

		static bool Burning(NPC n) => n.HasBuff(BuffID.OnFire) || n.HasBuff(BuffID.OnFire3) || n.HasBuff(BuffID.Burning);

		Projectile Burst(Vector2 at, float tiles, int damage, W5Style style) => W5.Burst(Src, at, tiles * 16f, Math.Max(1, damage), 3f, Player.whoAmI, style, DamageClass.Generic);

		Projectile Beam(Vector2 from, Vector2 to, int damage, W5Style style) => W5.Beam(Src, from, to, Math.Max(1, damage), Player.whoAmI, style, DamageClass.Generic, 14);

		Projectile Bolt(Vector2 from, Vector2 to, int damage, W5Style style, int behaviour, float speed = 11f) {
			Projectile b = Projectile.NewProjectileDirect(Src, from, (to - from).SafeNormalize(Vector2.UnitX) * speed, ModContent.ProjectileType<CardBolt>(), Math.Max(1, damage), 2f, Player.whoAmI, (int)style, behaviour, 0f);
			b.tileCollide = false;
			return b;
		}

		void OnHit(int weapon, NPC target, NPC.HitInfo hit, DamageClass damageClass, bool minion) {
			if (Player.whoAmI != Main.myPlayer || !Resonance.Table.ContainsKey(weapon)) return;
			ResonanceNPC r = target.GetGlobalNPC<ResonanceNPC>();
			IEntitySource src = Src;
			bool killed = target.life <= 0;
			int dmg = hit.Damage;

			// Debuffs and marks.
			if (On(weapon, Ignite)) target.AddBuff(BuffID.OnFire3, 180);
			if (On(weapon, Frost) && !target.boss) target.AddBuff(ModContent.BuffType<Chilled>(), 120);
			if (On(weapon, Umbral)) target.AddBuff(BuffID.ShadowFlame, 180);
			if (On(weapon, Sticky) && !target.boss) target.AddBuff(BuffID.Slow, 120);
			if (On(weapon, Tidal) || On(weapon, Undertow)) target.AddBuff(BuffID.Wet, 180);
			if (On(weapon, Inkmark)) r.inked = 240;
			if (On(weapon, Contagion)) {
				target.AddBuff(BuffID.Poisoned, 180);
				foreach (NPC n in SpellGearPlayer.Near(target.Center, 8f, target.whoAmI)) {
					n.AddBuff(BuffID.Poisoned, 180);
					break;
				}
			}
			if (On(weapon, Undertow) && !target.boss && target.knockBackResist > 0f) {
				target.velocity += (Player.Center - target.Center).SafeNormalize(Vector2.Zero) * 4f * target.knockBackResist;
			}
			if (On(weapon, Thornbind) && ++r.thorns % 3 == 0) {
				target.AddBuff(BuffID.Poisoned, 120);
				if (!target.boss) target.GetGlobalNPC<CardNPC>().root = Math.Max(target.GetGlobalNPC<CardNPC>().root, 30);
			}
			if (On(weapon, Sunder) && ++r.sunder % 5 == 0) target.AddBuff(BuffID.BrokenArmor, 240);
			if (On(weapon, Shatter) && !target.boss && target.HasBuff(ModContent.BuffType<Chilled>()) && Main.rand.NextBool(5)) {
				target.GetGlobalNPC<CardNPC>().root = Math.Max(target.GetGlobalNPC<CardNPC>().root, 60);
				target.AddBuff(BuffID.Frostburn, 60);
			}
			if (hit.Crit && On(weapon, Radiance)) {
				Player.Heal(1);
				if (!target.boss) target.AddBuff(BuffID.Confused, 60);
			}

			// Extra attacks.
			if (echoCooldown <= 0 && On(weapon, Echo)) {
				echoCooldown = 10;
				Projectile p = Projectile.NewProjectileDirect(Player.GetSource_ItemUse(Player.HeldItem), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(), Math.Max(1, (int)(dmg * 0.3f)), 0f, Player.whoAmI, target.whoAmI);
				p.DamageType = damageClass;
			}
			if (burstCooldown <= 0 && On(weapon, Flashpoint) && Burning(target)) {
				burstCooldown = 30;
				Burst(target.Center, 3f, dmg * 3 / 10, W5Style.Fire);
			}
			if (burstCooldown <= 0 && On(weapon, Quake) && target.velocity.Y == 0f && !target.noGravity) {
				burstCooldown = 30;
				Burst(target.Center + new Vector2(0f, target.height / 2f), 4f, dmg * 3 / 10, W5Style.Sand);
			}
			if (burstCooldown <= 0 && On(weapon, Sporeburst)) {
				burstCooldown = 20;
				Vector2 at = target.Center;
				int spore = dmg / 4;
				Player.GetModPlayer<CardPlayer>().Delay(60, () => Burst(at, 3f, spore, W5Style.Spore));
			}
			if (On(weapon, Sandblast) && ++sandHits % 5 == 0) {
				Burst(target.Center, 4f, dmg * 2 / 5, W5Style.Sand);
				foreach (NPC n in SpellGearPlayer.Near(target.Center, 4f)) {
					if (!n.boss) n.AddBuff(BuffID.Confused, 60);
				}
			}
			if (On(weapon, Starfall) && ++starHits % 6 == 0) {
				Bolt(target.Center + new Vector2(Main.rand.NextFloat(-80f, 80f), -520f), target.Center, dmg / 2, W5Style.Star, 3, 13f);
			}
			if (On(weapon, Ascend) && ++ascendHits % 10 == 0) {
				Beam(target.Center - new Vector2(0f, 600f), target.Center + new Vector2(0f, 60f), dmg, W5Style.Light);
			}
			if (On(weapon, Rift) && ++riftHits % 8 == 0) {
				Projectile f = Projectile.NewProjectileDirect(src, target.Center, Vector2.Zero, ModContent.ProjectileType<CardField>(), 0, 0f, Player.whoAmI, (int)CardField.Kind.Pull, 96f, 0);
				f.timeLeft = 60;
			}
			if (beamCooldown <= 0 && (On(weapon, Refract) || On(weapon, Arc))) {
				List<NPC> other = SpellGearPlayer.Near(target.Center, 15f, target.whoAmI);
				if (other.Count > 0) {
					beamCooldown = 24;
					bool refract = On(weapon, Refract);
					Beam(target.Center, other[0].Center, dmg * (refract ? 3 : 1) / (refract ? 10 : 4), refract ? W5Style.Light : W5Style.Electric);
				}
			}
			if (hit.Crit && On(weapon, Comet)) {
				List<NPC> other = SpellGearPlayer.Near(target.Center, 25f, target.whoAmI);
				Bolt(target.Center, other.Count > 0 ? other[0].Center : target.Center + Main.rand.NextVector2CircularEdge(80f, 80f), dmg * 7 / 20, W5Style.Star, 1);
			}
			if (minion && On(weapon, Swarm) && Main.rand.NextBool(6)) {
				Bolt(target.Center + Main.rand.NextVector2CircularEdge(30f, 30f), target.Center, dmg / 5, W5Style.Light, 1, 8f);
			}
			if (killed) {
				if (On(weapon, Bloom)) Player.Heal(3);
				if (On(weapon, Reaper)) {
					List<NPC> other = SpellGearPlayer.Near(target.Center, 30f, target.whoAmI);
					if (other.Count > 0) Bolt(target.Center, other[0].Center, dmg / 2, W5Style.Bone, 1);
				}
				if (On(weapon, Gilded)) {
					int value = (int)(target.value * 0.25f);
					int[] coin = { ItemID.PlatinumCoin, ItemID.GoldCoin, ItemID.SilverCoin, ItemID.CopperCoin };
					int[] worth = { 1000000, 10000, 100, 1 };
					for (int i = 0; i < 4; i++) {
						int n = value / worth[i];
						value %= worth[i];
						if (n > 0) Item.NewItem(target.GetSource_Loot(), target.Hitbox, coin[i], n);
					}
				}
			}

			// Once per third of a second.
			if (hitCooldown <= 0) {
				bool any = false;
				if (On(weapon, Shards)) {
					any = true;
					for (int i = 0; i < 2; i++) {
						Projectile p = Projectile.NewProjectileDirect(Player.GetSource_ItemUse(Player.HeldItem), target.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<SeekerShard>(), Math.Max(1, (int)(dmg * 0.35f)), 0f, Player.whoAmI);
						p.DamageType = damageClass;
					}
				}
				if (On(weapon, Vamp) && Player.statLife < Player.statLifeMax2) {
					any = true;
					Player.Heal(1);
				}
				if (any) hitCooldown = 20;
			}
		}
	}

	/// <summary>Per-enemy Resonance state: hit counters and the Inkmark.</summary>
	public class ResonanceNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public int thorns, sunder, inked;

		public override void PostAI(NPC npc) {
			if (inked > 0) {
				inked--;
				if (Main.rand.NextBool(8)) Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Wraith).noGravity = true;
			}
		}

		public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) {
			if (inked > 0) modifiers.FinalDamage *= 1.08f;
		}

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (inked > 0 && projectile.friendly) modifiers.FinalDamage *= 1.08f;
		}
	}
}
