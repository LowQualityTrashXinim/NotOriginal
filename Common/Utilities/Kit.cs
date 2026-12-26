using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Buffs.Gear;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Utilities
{
	/// <summary>An affliction and how many stacks of it, for attacks that leave one behind.</summary>
	public readonly record struct Taint(Affliction Kind, int Count);

	/// <summary>What an attack hits with: made by <see cref="Kit.Power"/> or <see cref="Kit.Thorn"/>.</summary>
	public readonly record struct Blow(int Damage, W5Style Style, int Tier, Taint Taint);

	/// <summary>How a <see cref="Kit.Volley"/>'s bolts fly (the behaviours of <see cref="CardBolt"/>).</summary>
	public enum Flight { Straight = 0, Homing = 1, Lob = 2, Ricochet = 4, Fractal = 5, Sticky = 6, Sniper = 7, Drag = 8, Saw = 9, Javelin = 10 }

	/// <summary>
	/// The building blocks of the playstyle items. An item reads as a trigger and an action:
	/// <c>Kit.Every(p, this, 0, 2f, () => Kit.Volley(p, Kit.Power(p, 3, 0.5f, W5Style.Fire), 3));</c>
	/// Attacks return false when there was nothing to attack, so timers wait for an enemy instead of being wasted.
	/// </summary>
	public static class Kit
	{
		// ------------------------------------------------------------------ numbers

		/// <summary>Base damage by tier: early, late pre-Hardmode, early Hardmode, after the mechanical bosses, endgame.</summary>
		public static int Base(int tier) => tier switch { <= 1 => 14, 2 => 28, 3 => 52, 4 => 90, _ => 170 };

		public static StylePlayer Style(Player p) => p.GetModPlayer<StylePlayer>();

		/// <summary>Living Weapon and Debuffer damage: the tier's base, your generic damage bonuses and Might. Can leave an affliction.</summary>
		public static Blow Power(Player p, int tier, float mult, W5Style style, Affliction kind = Affliction.Bleed, int stacks = 0) =>
			new(Math.Max(1, (int)(p.GetTotalDamage(DamageClass.Generic).ApplyTo(Base(tier) * mult) * (1f + Style(p).might))), style, tier, new Taint(kind, stacks));

		/// <summary>Tank damage: half the tier's base plus 1.5 times your defense, raised by Thorns.</summary>
		public static Blow Thorn(Player p, int tier, float mult, W5Style style, Affliction kind = Affliction.Bleed, int stacks = 0) =>
			new(Math.Max(1, (int)((Base(tier) * 0.5f + p.statDefense * 1.5f) * mult * (1f + Style(p).thorns))), style, tier, new Taint(kind, stacks));

		/// <summary>A spell card's damage as a Living Weapon attack.</summary>
		public static Blow Card(Player p, int damage, W5Style style, Affliction kind = Affliction.Bleed, int stacks = 0) =>
			new(Math.Max(1, (int)(damage * (1f + Style(p).might))), style, WorldTier(), new Taint(kind, stacks));

		/// <summary>A spell card's damage plus a share of your defense, raised by Thorns.</summary>
		public static Blow CardThorn(Player p, int damage, float defense, W5Style style, Affliction kind = Affliction.Bleed, int stacks = 0) =>
			new(Math.Max(1, (int)((damage + p.statDefense * defense) * (1f + Style(p).thorns))), style, WorldTier(), new Taint(kind, stacks));

		/// <summary>The tier that fits the world's progress, for things without a tier of their own (spell cards).</summary>
		public static int WorldTier() => NPC.downedAncientCultist ? 5 : NPC.downedMechBossAny ? 4 : Main.hardMode ? 3 : NPC.downedBoss2 || NPC.downedBoss3 ? 2 : 1;

		/// <summary>Damage a second of one affliction stack.</summary>
		public static float Dose(Player p, int tier) => p.GetTotalDamage(DamageClass.Generic).ApplyTo(Base(tier) * 0.15f) * (1f + Style(p).potency);

		// ------------------------------------------------------------------ triggers

		static bool Mine(Player p) => p.whoAmI == Main.myPlayer;

		/// <summary>Every so many seconds (faster with Tempo), as soon as the action finds something to do.</summary>
		public static void Every(Player p, object key, int slot, float seconds, Func<bool> act) {
			StylePlayer s = Style(p);
			if (Mine(p) && s.Due(key.GetType(), slot) && act()) s.Rest(key.GetType(), slot, seconds / (1f + s.tempo));
		}

		/// <summary>A plain cooldown that Tempo doesn't change. True starts it.</summary>
		public static bool Ready(Player p, object key, int slot, float seconds) {
			StylePlayer s = Style(p);
			if (!s.Due(key.GetType(), slot)) return false;
			s.Rest(key.GetType(), slot, seconds);
			return true;
		}

		/// <summary>True on every Nth call.</summary>
		public static bool Nth(Player p, object key, int slot, int n) => Style(p).Tally(key.GetType(), slot, 1f, n);
		/// <summary>True each time the player has moved this many tiles.</summary>
		public static bool Walked(Player p, object key, int slot, float tiles) => Style(p).Tally(key.GetType(), slot, Style(p).moved, tiles);
		/// <summary>True each time the damage taken adds up to this share of max life.</summary>
		public static bool Suffered(Player p, object key, int slot, int damage, float share) => Style(p).Tally(key.GetType(), slot, damage, p.statLifeMax2 * share);
		public static bool Chance(float share) => Main.rand.NextFloat() < share;

		public static bool Still(Player p) => p.velocity.LengthSquared() < 0.01f;
		public static bool Moving(Player p) => p.velocity.LengthSquared() > 9f;
		public static bool Airborne(Player p) => p.velocity.Y != 0f;
		/// <summary>Not attacking with a weapon for 1 second.</summary>
		public static bool Idle(Player p) => Style(p).idle > 60;
		public static bool Hurt(Player p) => p.statLife < p.statLifeMax2 / 2;
		public static bool Healthy(Player p) => p.statLife > p.statLifeMax2 * 0.8f;
		public static bool Night(Player p) => !Main.dayTime;
		public static bool Swarmed(Player p) => Near(p.Center, 25f).Count >= 5;
		public static bool AgainstBoss(Player p) => Main.CurrentFrameFlags.AnyActiveBossNPC;

		/// <summary>10% steps of life missing.</summary>
		public static int Missing(Player p) => Math.Max(0, 10 - p.statLife * 10 / Math.Max(1, p.statLifeMax2));
		public static int Afflicted(Player p, float tiles) => Near(p.Center, tiles).FindAll(n => Stacks(n) > 0).Count;

		// ------------------------------------------------------------------ helpers

		public static void Give(Player p, Stat stat, float amount) => Style(p).Add(stat, amount);

		static IEntitySource Src(Player p) => p.GetSource_Misc("Gear");
		public static List<NPC> Near(Vector2 at, float tiles, int except = -1) => SpellGearPlayer.Near(at, tiles, except);
		public static bool Boss(NPC n) => n.boss || NPCID.Sets.ShouldBeCountedAsBoss[n.type];
		public static NPC Attacker(PlayerDeathReason r) => r != null && r.TryGetCausingEntity(out Entity e) && e is NPC n ? n : null;
		/// <summary>The enemy that touched you, or the nearest one within 40 tiles if it was something else.</summary>
		public static NPC Foe(Player p, PlayerDeathReason r) => Attacker(r) ?? W5.ClosestExcept(p.Center, 640f, -1);
		public static bool FromShot(PlayerDeathReason r) => r != null && r.SourceProjectileType > 0;
		static float Wide(Player p, float tiles) => tiles * (1f + Style(p).reach);

		static Projectile New<T>(Player p, Vector2 at, Vector2 velocity, Blow b, float knockback, float ai1 = 0f, float ai2 = 0f) where T : ModProjectile =>
			Mark(Projectile.NewProjectileDirect(Src(p), at, velocity, ModContent.ProjectileType<T>(), b.Damage, knockback, p.whoAmI, (int)b.Style, ai1, ai2), b);

		static Projectile Mark(Projectile shot, Blow b) {
			GearShot s = shot.GetGlobalProjectile<GearShot>();
			s.taint = b.Taint;
			s.tier = b.Tier;
			return shot;
		}

		static void Blast(Player p, Vector2 at, float tiles, Blow b, float knockback) =>
			Mark(W5.Burst(Src(p), at, tiles * 16f, b.Damage, knockback, p.whoAmI, b.Style, DamageClass.Generic), b);

		static void Ray(Player p, Vector2 from, Vector2 to, Blow b) =>
			Mark(W5.Beam(Src(p), from, to, b.Damage, p.whoAmI, b.Style, DamageClass.Generic, 14), b);

		// ------------------------------------------------------------------ attacks

		/// <summary>Bolts at the nearest enemies, shared out between them. Amount adds more.</summary>
		public static bool Volley(Player p, Blow hit, int count, Flight flight = Flight.Homing) {
			List<NPC> near = Near(p.Center, 40f);
			if (near.Count == 0) return false;
			count += Style(p).amount;
			for (int i = 0; i < count; i++) {
				NPC t = near[i % near.Count];
				float off = (i / near.Count) * 0.16f * (i % 2 == 0 ? 1f : -1f);
				Vector2 dir = (t.Center - p.Center).SafeNormalize(Vector2.UnitX).RotatedBy(off);
				Vector2 v = flight switch {
					Flight.Lob => new Vector2(dir.X * 7f + Main.rand.NextFloat(-1f, 1f), -10f - Main.rand.NextFloat(2f)),
					Flight.Saw => new Vector2((i % 2 == 0 ? 1 : -1) * 9f, -2f),
					Flight.Sniper => dir * 18f,
					Flight.Straight => dir * 15f,
					Flight.Drag => dir * 6f,
					_ => dir * 11f,
				};
				Projectile b = New<CardBolt>(p, p.Center, v, hit, 2f, (int)flight, flight == Flight.Sticky ? 64f : 0f);
				if (flight is Flight.Homing or Flight.Fractal) b.tileCollide = false;
				if (flight is Flight.Straight or Flight.Lob or Flight.Saw or Flight.Ricochet or Flight.Drag) b.penetrate = 4;
				if (flight is Flight.Ricochet) b.localAI[1] = 4;
				if (flight is Flight.Fractal) b.localAI[1] = 1;
			}
			return true;
		}

		/// <summary>Bolts in every direction.</summary>
		public static bool Ring(Player p, Blow hit, int count) {
			if (Near(p.Center, 40f).Count == 0) return false;
			count += Style(p).amount;
			float off = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++) New<CardBolt>(p, p.Center, (off + MathHelper.TwoPi * i / count).ToRotationVector2() * 10f, hit, 3f).penetrate = 2;
			return true;
		}

		/// <summary>A blast around you.</summary>
		public static bool Nova(Player p, Blow hit, float tiles, float knockback = 3f) {
			tiles = Wide(p, tiles);
			if (Near(p.Center, tiles + 2f).Count == 0) return false;
			Blast(p, p.Center, tiles, hit, knockback);
			return true;
		}

		/// <summary>A blast on an enemy.</summary>
		public static bool Blast(Player p, NPC at, Blow hit, float tiles) {
			Blast(p, at.Center, Wide(p, tiles), hit, 2f);
			return true;
		}

		/// <summary>A blast at a point.</summary>
		public static void BlastAt(Player p, Vector2 at, Blow hit, float tiles) => Blast(p, at, Wide(p, tiles), hit, 2f);

		/// <summary>Blades that circle you. Call it with <see cref="Every"/> at 3 seconds: each set lasts until the next one, unless given its own time.</summary>
		public static bool Orbit(Player p, Blow hit, int count, float tiles, float seconds = 0f) {
			count += Style(p).amount;
			float life = (seconds > 0f ? seconds * 60f : 180f / (1f + Style(p).tempo)) + 2f;
			for (int i = 0; i < count; i++) New<CardOrbiter>(p, p.Center, Vector2.Zero, hit, 2f, MathHelper.TwoPi * i / count, Wide(p, tiles) * 16f).timeLeft = (int)life;
			return true;
		}

		/// <summary>Beams from the sky onto random enemies.</summary>
		public static bool Skyfall(Player p, Blow hit, int count) {
			List<NPC> near = Near(p.Center, 45f);
			if (near.Count == 0) return false;
			count += Style(p).amount;
			for (int i = 0; i < count; i++) {
				Vector2 at = Main.rand.Next(near).Center;
				Ray(p, at + new Vector2(Main.rand.NextFloat(-60f, 60f), -560f), at, hit);
			}
			return true;
		}

		/// <summary>A beam that jumps from you from enemy to enemy.</summary>
		public static bool Chain(Player p, Blow hit, int jumps) {
			HashSet<int> done = new();
			Vector2 from = p.Center;
			jumps += Style(p).amount;
			for (int i = 0; i < jumps; i++) {
				NPC next = Near(from, i == 0 ? 30f : 20f).Find(n => !done.Contains(n.whoAmI));
				if (next == null) break;
				done.Add(next.whoAmI);
				Ray(p, from, next.Center, hit);
				from = next.Center;
			}
			return done.Count > 0;
		}

		/// <summary>A slash to both sides.</summary>
		public static bool Lash(Player p, Blow hit, float tiles) {
			tiles = Wide(p, tiles);
			if (Near(p.Center, tiles + 2f).Count == 0) return false;
			Ray(p, p.Center, p.Center + new Vector2(tiles * 16f, 0f), hit);
			Ray(p, p.Center, p.Center - new Vector2(tiles * 16f, 0f), hit);
			return true;
		}

		/// <summary>Beams from you in a turned star, one per point.</summary>
		public static bool Star(Player p, Blow hit, int points, float tiles) {
			tiles = Wide(p, tiles);
			if (Near(p.Center, tiles + 2f).Count == 0) return false;
			points += Style(p).amount;
			float off = (Near(p.Center, tiles + 2f)[0].Center - p.Center).ToRotation(); // one point always finds the nearest enemy
			for (int i = 0; i < points; i++) Ray(p, p.Center, p.Center + (off + MathHelper.TwoPi * i / points).ToRotationVector2() * tiles * 16f, hit);
			return true;
		}

		static int Owned<T>(Player p) where T : ModProjectile => p.ownedProjectileCounts[ModContent.ProjectileType<T>()];

		/// <summary>A tornado sent at the nearest enemy.</summary>
		public static bool Twister(Player p, Blow hit) {
			List<NPC> near = Near(p.Center, 40f);
			if (near.Count == 0 || Owned<CardTornado>(p) >= 6) return false;
			Projectile t = New<CardTornado>(p, p.Center, new Vector2(near[0].Center.X > p.Center.X ? 5f : -5f, 0f), hit, 0f);
			t.timeLeft = 180;
			return true;
		}

		/// <summary>Drops a mine where you stand (20 at most).</summary>
		public static bool Mine(Player p, Blow hit, float tiles) {
			if (Owned<CardMine>(p) >= 20 || Near(p.Center, 60f).Count == 0) return false;
			New<CardMine>(p, p.Center, Vector2.Zero, hit, 0f, Wide(p, tiles) * 16f).timeLeft = 900;
			return true;
		}

		/// <summary>A turret above you for some seconds. kind: 0 bolts, 1 lightning, 2 beam, 3 follows you.</summary>
		public static bool Turret(Player p, Blow hit, int kind, float seconds) {
			if (Owned<CardTurret>(p) >= 6 || Near(p.Center, 50f).Count == 0) return false;
			New<CardTurret>(p, p.Top - new Vector2(Main.rand.NextFloat(-30f, 30f), 30f), Vector2.Zero, hit, 0f, kind, 45f / (1f + Style(p).tempo)).timeLeft = (int)(seconds * 60f);
			return true;
		}

		/// <summary>Spirits that hunt for some seconds.</summary>
		public static bool Spirits(Player p, Blow hit, int count, float seconds) {
			if (Near(p.Center, 45f).Count == 0) return false;
			count += Style(p).amount;
			for (int i = 0; i < count && Owned<CardSpirit>(p) + i < 10; i++) New<CardSpirit>(p, p.Center, Main.rand.NextVector2CircularEdge(7f, 7f), hit, 1f).timeLeft = (int)(seconds * 60f);
			return true;
		}

		/// <summary>A standing wall on the side of the nearest enemy that stops shots and burns what touches it.</summary>
		public static bool Wall(Player p, Blow hit, float seconds) {
			List<NPC> near = Near(p.Center, 45f);
			if (near.Count == 0) return false;
			Vector2 at = p.Center + new Vector2(near[0].Center.X > p.Center.X ? 80f : -80f, 0f);
			New<CardWall>(p, at, Vector2.Zero, hit, 2f, Wide(p, 9f) * 16f, MathHelper.PiOver2).timeLeft = (int)(seconds * 60f);
			return true;
		}

		static bool Field(Player p, CardField.Kind kind, Vector2 at, float tiles, float seconds) {
			Projectile.NewProjectileDirect(Src(p), at, Vector2.Zero, ModContent.ProjectileType<CardField>(), 0, 0f, p.whoAmI, (int)kind, Wide(p, tiles) * 16f).timeLeft = (int)(seconds * 60f);
			return true;
		}

		/// <summary>A dome where you stand that destroys enemy shots.</summary>
		public static bool Ward(Player p, float tiles, float seconds) => Mine(p) && Field(p, CardField.Kind.Ward, p.Center, tiles, seconds);
		/// <summary>Slows enemies and their shots where you stand.</summary>
		public static bool Stasis(Player p, float tiles, float seconds) => Mine(p) && Field(p, CardField.Kind.Stasis, p.Center, tiles, seconds);

		/// <summary>Hurts one enemy directly, if there is one.</summary>
		public static bool Strike(Player p, NPC target, Blow hit) {
			if (!Mine(p) || target == null || !target.active || target.dontTakeDamage || target.friendly) return false;
			p.StrikeNPCDirect(target, target.CalculateHitInfo(hit.Damage, target.Center.X > p.Center.X ? 1 : -1, false, 4f, DamageClass.Generic));
			if (hit.Taint.Count > 0) Afflict(p, target, hit.Taint.Kind, hit.Taint.Count, hit.Tier);
			return true;
		}

		// ------------------------------------------------------------------ control and support

		/// <summary>Drags ordinary enemies to you.</summary>
		public static bool Pull(Player p, float tiles) {
			bool any = false;
			foreach (NPC n in Near(p.Center, Wide(p, tiles))) {
				if (Boss(n) || n.knockBackResist <= 0f) continue;
				n.velocity += (p.Center - n.Center).SafeNormalize(Vector2.Zero) * 9f;
				any = true;
			}
			return any;
		}

		/// <summary>Holds ordinary enemies in place.</summary>
		public static bool Root(Player p, float tiles, float seconds) {
			bool any = false;
			foreach (NPC n in Near(p.Center, Wide(p, tiles))) {
				if (Boss(n)) continue;
				n.GetGlobalNPC<CardNPC>().root = (int)(seconds * 60f);
				any = true;
			}
			return any;
		}

		public static bool Boost(Player p, Stat stat, float amount, float seconds) {
			Style(p).Boost(stat, amount, seconds);
			return true;
		}

		public static bool Heal(Player p, int life) {
			if (!Mine(p) || p.statLife >= p.statLifeMax2) return false;
			p.Heal(life);
			return true;
		}

		/// <summary>Heals a share of max life.</summary>
		public static bool HealShare(Player p, float share) => Heal(p, Math.Max(1, (int)(p.statLifeMax2 * share)));

		/// <summary>Heals an amount over some seconds.</summary>
		public static bool Mend(Player p, float life, float seconds) {
			Style(p).Mend(life, seconds);
			return true;
		}

		/// <summary>Fills the barrier at once.</summary>
		public static bool Refill(Player p) {
			AegisPlayer a = p.GetModPlayer<AegisPlayer>();
			if (a.barrier >= a.barrierMax) return false;
			a.barrier = a.barrierMax;
			return true;
		}

		/// <summary>For Dodge hooks: stops a hit completely, with a clang. Everything that blocks shares one cooldown.</summary>
		public static bool Block(Player p, float seconds) {
			if (p.HasBuff(ModContent.BuffType<GuardBroken>())) return false;
			p.AddBuff(ModContent.BuffType<GuardBroken>(), (int)(seconds * 60f));
			SoundEngine.PlaySound(SoundID.NPCHit4, p.Center);
			CombatText.NewText(p.Hitbox, new Color(200, 215, 235), Language.GetTextValue("Mods.NotOriginal.Style.Blocked"));
			for (int i = 0; i < 12; i++) Dust.NewDustPerfect(p.Center, DustID.Silver, Main.rand.NextVector2CircularEdge(4f, 4f), 0, default, 1.2f).noGravity = true;
			return true;
		}

		/// <summary>For PreKill hooks: leaves you alive with a share of your life. One cooldown for everything that does this.</summary>
		public static bool LastStand(Player p, float share, float seconds) {
			if (p.HasBuff(ModContent.BuffType<LastStandCooldown>())) return false;
			p.AddBuff(ModContent.BuffType<LastStandCooldown>(), (int)(seconds * 60f));
			p.statLife = Math.Max(1, (int)(p.statLifeMax2 * share));
			p.HealEffect(p.statLife);
			p.SetImmuneTimeForAllTypes(120);
			return true;
		}

		/// <summary>Removes the first debuff a nurse could.</summary>
		public static bool Cleanse(Player p) {
			for (int i = 0; i < Player.MaxBuffs; i++) {
				if (p.buffTime[i] <= 0 || !Main.debuff[p.buffType[i]] || BuffID.Sets.NurseCannotRemoveDebuff[p.buffType[i]]) continue;
				p.DelBuff(i);
				return true;
			}
			return false;
		}

		// ------------------------------------------------------------------ afflictions

		public static bool Afflict(Player p, NPC target, Affliction kind, int count, int tier) {
			if (!Mine(p) || target == null || !target.active) return false;
			NPC body = AfflictionNPC.Body(target);
			body.GetGlobalNPC<AfflictionNPC>().Add(body, p, kind, count, Dose(p, tier));
			return true;
		}

		/// <summary>Everything within reach of you.</summary>
		public static bool Miasma(Player p, float tiles, Affliction kind, int count, int tier) => MiasmaAt(p, p.Center, tiles, kind, count, tier);

		public static bool MiasmaAt(Player p, Vector2 at, float tiles, Affliction kind, int count, int tier) {
			List<NPC> near = Near(at, Wide(p, tiles));
			foreach (NPC n in near) Afflict(p, n, kind, count, tier);
			if (near.Count == 0) return false;
			for (int i = 0; i < 24; i++) {
				Dust d = Dust.NewDustPerfect(at + (MathHelper.TwoPi * i / 24f).ToRotationVector2() * Wide(p, tiles) * 16f, DustID.TintableDustLighted, Vector2.Zero, 120, AfflictionNPC.Colors[(int)kind], 1.1f);
				d.noGravity = true;
			}
			return true;
		}

		public static int Stacks(NPC n) => AfflictionNPC.Of(n).Total;
		public static int Stacks(NPC n, Affliction kind) => AfflictionNPC.Of(n).Stacks(kind);
		public static int Different(NPC n) => AfflictionNPC.Of(n).Different;

		/// <summary>Sets off everything on one enemy.</summary>
		public static bool Detonate(Player p, NPC target, float share) {
			NPC body = AfflictionNPC.Body(target);
			if (!Mine(p) || Stacks(body) == 0 || body.GetGlobalNPC<AfflictionNPC>().Detonate(body, share) <= 0) return false;
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f }, body.Center);
			for (int i = 0; i < 20; i++) Dust.NewDustPerfect(body.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.5f).noGravity = true;
			return true;
		}

		/// <summary>Sets off everything on every enemy within reach of you.</summary>
		public static bool DetonateAll(Player p, float tiles, float share) {
			bool any = false;
			foreach (NPC n in Near(p.Center, Wide(p, tiles))) any |= Detonate(p, n, share);
			return any;
		}

		/// <summary>Gives a share of an enemy's afflictions to those around it.</summary>
		public static bool Spread(Player p, NPC target, float tiles, float share) {
			if (!Mine(p) || Stacks(target) == 0) return false;
			AfflictionNPC.Of(target).Spread(AfflictionNPC.Body(target), p, tiles, share);
			return true;
		}

		/// <summary>Two afflictions react: every enemy within 40 tiles that has both bursts (5 at most).</summary>
		public static bool React(Player p, Affliction a, Affliction b, Blow hit, float tiles) {
			int done = 0;
			foreach (NPC n in Near(p.Center, 40f)) {
				if (Stacks(n, a) == 0 || Stacks(n, b) == 0 || done >= 5) continue;
				done++;
				Blast(p, n, hit, tiles);
			}
			return done > 0;
		}

		/// <summary>Heals 1 life for each afflicted enemy within reach, up to a limit.</summary>
		public static bool Feed(Player p, float tiles, int most) {
			int n = Near(p.Center, Wide(p, tiles)).FindAll(e => Stacks(e) > 0).Count;
			return n > 0 && Heal(p, Math.Min(most, n));
		}
	}
}
