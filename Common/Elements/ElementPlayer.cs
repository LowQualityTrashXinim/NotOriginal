using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Buffs.Elements;

namespace NotOriginal.Common.Elements
{
	/// <summary>What one elemental weapon remembers: its cooldowns keep running while you use another one.</summary>
	public class ArmState
	{
		/// <summary>Ticks until ready. max is what it was set to, for weapons with charges.</summary>
		public int skill, burst;
		/// <summary>Ticks left of the weapon's stance or infusion.</summary>
		public int stance;
		/// <summary>Free to use by the weapon.</summary>
		public int time, time2, stacks, charges;
		/// <summary>When you last put it away.</summary>
		public uint left;
		/// <summary>Timers and counters of the constellations, by their number (1 to 6). A counter goes back to 0 when its timer runs out.</summary>
		public readonly int[] clock = new int[7], count = new int[7];
	}

	/// <summary>Elemental stats, shields, plunges and the state of every elemental weapon.</summary>
	public class ElementPlayer : ModPlayer
	{
		public static ModKeybind BurstKey;

		// Per tick. Shares are fractions (0.1 = 10%).
		public float mastery, shieldStrength, healing;
		public readonly float[] element = new float[(int)Element.Count];
		public readonly float[] attack = new float[(int)Attack.Reaction + 1];
		public readonly float[] reaction = new float[(int)Reaction.Count];
		public float cooldown;
		/// <summary>Charged attacks cost no mana.</summary>
		public bool freeCharge;

		readonly Dictionary<int, ArmState> states = new();
		public int shield, shieldMax, shieldTime;
		public bool plunging;
		int plungeTime;
		public int combo, comboTime;
		/// <summary>Timed bonus to one element (from a Swirl with some weapons).</summary>
		public Element favored;
		public int favoredTime;
		public float favoredBonus;

		/// <summary>Reaction blasts still allowed: 5 at once, then about 7 a second, so hitting a crowd doesn't multiply out of hand.</summary>
		public int budget = 5;

		public ArtifactPlayer Artifacts => Player.GetModPlayer<ArtifactPlayer>();

		public ArmState State(int item) {
			if (!states.TryGetValue(item, out ArmState s)) states[item] = s = new ArmState();
			return s;
		}

		// ------------------------------------------------------------------ moonlight and starlight

		/// <summary>Ticks left of each (15 seconds after the weapon was last in hand).</summary>
		public int moon, star;
		/// <summary>Per tick: how much harder moonlit and starlit reactions hit.</summary>
		public float moonBoost, starBoost;
		/// <summary>During AnyReaction: whether this one was moonlit or starlit.</summary>
		public bool blessed;
		/// <summary>From moonlit Blooms, up to 3. Some weapons drink it.</summary>
		public int dew;
		/// <summary>Moonhorn Hymnal's burst: this many Bloom reactions of any kind are stronger.</summary>
		public int hymn, hymnTime;
		public float hymnPower;

		readonly Dictionary<int, (uint until, int mask)> stars = new();

		/// <summary>Whether a weapon's constellation is on: its partner item is carried or worn. Checked three times a second.</summary>
		public bool Star(int item, int n) {
			if (!stars.TryGetValue(item, out var known) || Main.GameUpdateCount >= known.until) {
				int mask = 0;
				if (Constellations.Table.TryGetValue(item, out int[] partners)) {
					for (int i = 0; i < 6; i++) if (Constellations.Owns(Player, partners[i])) mask |= 1 << i + 1;
				}
				stars[item] = known = (Main.GameUpdateCount + 20, mask);
			}
			return (known.mask & 1 << n) != 0;
		}

		int lastHeld;
		/// <summary>The elemental weapon you switched from, or 0.</summary>
		public int from;
		/// <summary>Where the hit being worked out is, for weapons that care about weak spots.</summary>
		public Vector2 hitAt;

		public ElementalArm Held => Player.HeldItem.ModItem as ElementalArm;

		public override void Load() => BurstKey = KeybindLoader.RegisterKeybind(Mod, "ElementalBurst", "C");
		public override void Unload() => BurstKey = null;

		public override void ResetEffects() {
			mastery = shieldStrength = healing = cooldown = moonBoost = starBoost = 0f;
			freeCharge = false;
			Array.Clear(element);
			Array.Clear(attack);
			Array.Clear(reaction);
			if (favoredTime > 0) {
				favoredTime--;
				element[(int)favored] += favoredBonus;
			}
		}

		public override void UpdateDead() {
			shield = shieldTime = bond = fanfareTime = 0;
			plunging = false;
			foreach (ArmState s in states.Values) s.stance = s.time = s.time2 = 0;
		}

		public override void ProcessTriggers(TriggersSet triggersSet) {
			if (BurstKey.JustPressed && Held is ElementalArm arm && !Player.dead && !Player.CCed && !Player.noItems) arm.TryBurst(Player);
		}

		public override void PostUpdateEquips() {
			foreach (var (type, s) in states) {
				ElementalArm arm = (ElementalArm)ItemLoader.GetItem(type);
				// With charges, one comes back each time the cooldown ends.
				if (s.skill > 0 && --s.skill == 0 && arm.Charges > 1) {
					s.charges = Math.Max(0, s.charges - 1);
					if (s.charges > 0) s.skill = arm.Recharge(Player);
				}
				if (s.burst > 0) s.burst--;
				if (s.time > 0) s.time--;
				if (s.time2 > 0) s.time2--;
				for (int i = 1; i < 7; i++) if (s.clock[i] > 0 && --s.clock[i] == 0) s.count[i] = 0;
				if (s.stance > 0) {
					s.stance--;
					if (s.stance == 0) arm.StanceEnd(Player, s);
				}
			}
			if (rallyTime > 0 && --rallyTime >= 0) Player.GetDamage(DamageClass.Generic) += rally;
			if (inspireTime > 0 && --inspireTime >= 0) mastery += inspire;
			if (quillTime > 0 && --quillTime == 0) quills = 0;
			if (bounty > 0) bounty--;
			foreach (Projectile o in Main.ActiveProjectiles) if (o.owner == Player.whoAmI && o.ModProjectile is Content.Projectiles.Elements.ArmEntity e) e.Support(Player, this);
			if (budget < 5 && Main.GameUpdateCount % 8 == 0) budget++;
			if (comboTime > 0 && --comboTime == 0) combo = 0;
			ElementalArm held = Held;
			if ((held?.Type ?? 0) != lastHeld) {
				if (lastHeld > 0) {
					State(lastHeld).left = Main.GameUpdateCount;
					((ElementalArm)ItemLoader.GetItem(lastHeld)).SwitchedOut(Player, State(lastHeld));
				}
				from = lastHeld;
				lastHeld = held?.Type ?? 0;
				held?.SwitchedIn(Player, State(held.Type), (Main.GameUpdateCount - State(held.Type).left) / 60f);
			}
			if (moon > 0 && --moon == 0) dew = 0;
			if (star > 0) star--;
			if (held?.Light == Light.Moon) moon = 900;
			if (held?.Light == Light.Star) star = 900;
			if (hymnTime > 0 && --hymnTime == 0) hymn = 0;
			if (hymn > 0) foreach (Reaction r in new[] { Reaction.Bloom, Reaction.Hyperbloom, Reaction.Burgeon }) reaction[(int)r] += hymnPower;
			if (held != null) ArmStyles.Hold(held.Style, Player, this);
			held?.HoldArm(Player, State(held.Type));
			Show<SkillRest>(held == null ? 0 : State(held.Type).skill);
			Show<BurstRest>(held == null ? 0 : State(held.Type).burst);
			Show<ArmStance>(held == null ? 0 : State(held.Type).stance);
			if (bondTime > 0 && --bondTime == 0) bond = 0;
			Show<LifeBond>(bond > 0 ? bondTime : 0);
			if (fanfareTime > 0 && --fanfareTime == 0) fanfare = 0f;
			if (fanfareTime > 0) {
				fanfare = Math.Min(Star(ModContent.ItemType<Content.Items.Weapons.Elemental.EncoreOfTears>(), 1) ? 0.6f : 0.45f, fanfare + Math.Abs(Player.statLife - lifeBefore) / (float)Player.statLifeMax2 * (Star(ModContent.ItemType<Content.Items.Weapons.Elemental.EncoreOfTears>(), 2) ? 0.6f : 0.25f));
				Player.GetDamage(DamageClass.Generic) += fanfare;
			}
			lifeBefore = Player.statLife;
			Show<Fanfare>(fanfareTime);
			if (shieldTime > 0 && --shieldTime == 0) shield = 0;
			Show<ElementShield>(shield > 0 ? shieldTime : 0);
		}

		/// <summary>Keeps a buff's time equal to a counter.</summary>
		void Show<T>(int ticks) where T : ModBuff {
			int type = ModContent.BuffType<T>(), at = Player.FindBuffIndex(type);
			if (ticks <= 0) {
				if (at >= 0) Player.DelBuff(at);
			}
			else if (at >= 0) Player.buffTime[at] = ticks + 1;
			else Player.AddBuff(type, ticks + 1);
		}

		// ------------------------------------------------------------------ bonuses that stay after you switch weapons

		float rally, inspire;
		int rallyTime, inspireTime;

		/// <summary>More damage for a while. A stronger or fresh one replaces the last.</summary>
		public void Rally(float damage, float seconds) {
			if (rallyTime > 0 && damage < rally) return;
			rally = damage;
			rallyTime = (int)(seconds * 60f);
		}

		/// <summary>More Mastery for a while.</summary>
		public void Inspire(float amount, float seconds) {
			if (inspireTime > 0 && amount < inspire) return;
			inspire = amount;
			inspireTime = (int)(seconds * 60f);
		}

		/// <summary>Severed Crane's quills: Ice hits of any elemental weapon use them up for extra damage.</summary>
		public int quills, quillTime, quillPower;
		/// <summary>Lotus Dancer: seeds ripen at once, and bigger.</summary>
		public int bounty;

		/// <summary>Takes seconds off the bursts of every other weapon.</summary>
		public void CutBursts(int except, float seconds) {
			foreach (var (type, s) in states) if (type != except) s.burst = Math.Max(0, s.burst - (int)(seconds * 60f));
		}

		/// <summary>Takes seconds off the skills and bursts of every weapon.</summary>
		public void CutAll(float seconds) {
			int ticks = (int)(seconds * 60f);
			foreach (ArmState s in states.Values) {
				if (s.skill > 1) s.skill = Math.Max(1, s.skill - ticks);
				if (s.burst > 0) s.burst = Math.Max(0, s.burst - ticks);
			}
		}

		public void ShardTaken() {
			foreach (var (type, s) in states) ((ElementalArm)ItemLoader.GetItem(type)).OnShard(Player, s);
		}

		// ------------------------------------------------------------------ plunge

		public void Plunge() {
			plunging = true;
			plungeTime = 0;
			Player.velocity = new Vector2(Player.velocity.X * 0.3f, 17f);
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f }, Player.Center);
		}

		// Set right before moving, so the usual fall speed limit doesn't apply; the landing shows right after.
		public override void PreUpdateMovement() {
			if (plunging) Player.velocity.Y = Math.Max(Player.velocity.Y, 17f);
		}

		public override void PostUpdate() {
			if (!plunging) return;
			plungeTime++;
			Player.fallStart = (int)(Player.position.Y / 16f); // no fall damage while plunging
			if (Held == null || Player.mount.Active || Player.grappling[0] >= 0 || plungeTime > 240) plunging = false;
			else if (Player.velocity.Y == 0f) {
				Held.Land(Player);
				foreach (Projectile o in Main.ActiveProjectiles) if (o.owner == Player.whoAmI && o.ModProjectile is Content.Projectiles.Elements.ArmEntity e) e.Landed(Player);
				plunging = false;
			}
		}

		// ------------------------------------------------------------------ hits

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (!proj.TryGetGlobalProjectile(out ElementShot s) || s.kind == Attack.None) return;
			ElementalArm arm = ItemLoader.GetItem(s.arm) as ElementalArm;
			if (s.kind != Attack.Reaction) modifiers.SourceDamage += element[(int)s.element] + attack[(int)s.kind];
			if (s.kind == Attack.Skill && Star(s.arm, 3) || s.kind == Attack.Burst && Star(s.arm, 5)) modifiers.SourceDamage += 0.25f;
			if (arm != null) {
				hitAt = proj.Center;
				modifiers.SourceDamage += ArmStyles.Tilt(arm.Style, s.kind);
				modifiers.SourceDamage *= ArmGrowth.Now(arm.Stars);
				if (s.kind != Attack.Reaction) modifiers.ArmorPenetration += ArmStyles.Pierce(arm.Style);
			}
			bool heavy = arm is { Heavy: true } && s.kind is Attack.Normal or Attack.Plunge;
			modifiers.FinalDamage *= ElementNPC.Of(target).Prepare(this, s, heavy);
			if (s.kind == Attack.Reaction) {
				modifiers.DisableCrit();
				return;
			}
			if (target.GetGlobalNPC<ArmMarks>().Omen) modifiers.FinalDamage *= 1.4f;
			if (quills > 0 && s.element == Element.Ice) {
				modifiers.SourceDamage.Flat += quillPower * 0.45f;
				ArmState crane = State(ModContent.ItemType<Content.Items.Weapons.Elemental.SeveredCrane>());
				if (Star(ModContent.ItemType<Content.Items.Weapons.Elemental.SeveredCrane>(), 4)) crane.count[4] = Math.Min(20, crane.count[4] + 1);
				if (s.kind is Attack.Skill or Attack.Burst || !Star(ModContent.ItemType<Content.Items.Weapons.Elemental.SeveredCrane>(), 6)) quills--;
			}
			arm?.ModifyArmHit(Player, target, s, ref modifiers);
			Artifacts.ModifyHit(target, s, ref modifiers);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Player.whoAmI != Main.myPlayer || !proj.TryGetGlobalProjectile(out ElementShot s) || s.kind == Attack.None) return;
			NPC body = GlobalNPCs.AfflictionNPC.Body(target);
			body.GetGlobalNPC<ElementNPC>().Resolve(body, this, s);
			if (s.element is Element.Fire or Element.Lightning) Content.Projectiles.Elements.SeedCore.Trigger(Player, target.Center, s);
			if (s.kind == Attack.Reaction) return;
			target.GetGlobalNPC<ArmMarks>().Struck(Player, target, s);
			(ItemLoader.GetItem(s.arm) as ElementalArm)?.OnArmHit(Player, target, s, hit, damageDone);
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.owner == Player.whoAmI && o.ModProjectile is Content.Projectiles.Elements.ArmEntity e) e.Struck(target, s);
			}
			Artifacts.OnHit(target, s);
		}

		public void Reacted(Reaction r, Element with, NPC n, ElementShot s) {
			if (hymn > 0 && r is Reaction.Bloom or Reaction.Hyperbloom or Reaction.Burgeon) hymn = Math.Max(0, hymn - 1);
			(ItemLoader.GetItem(s.arm) as ElementalArm)?.OnReaction(Player, r, with, n, s);
			// Weapons that care about any reaction, whoever caused it.
			foreach (var (type, state) in states) ((ElementalArm)ItemLoader.GetItem(type)).AnyReaction(Player, state, r, with, n);
			n.GetGlobalNPC<ArmMarks>().Reacted(Player, n);
			Artifacts.OnReaction(r, with, n);
		}

		public void Favor(Element e, float bonus, int ticks) {
			favored = e;
			favoredBonus = bonus;
			favoredTime = ticks;
		}

		// ------------------------------------------------------------------ shield and healing

		/// <summary>Bond of Life: healing from elemental weapons goes into it first. Some weapons grow with it. Fades after 30 seconds.</summary>
		public int bond;
		int bondTime;
		public float BondShare => bond / (float)Math.Max(1, Player.statLifeMax2);

		/// <summary>Adds a share of max life, up to twice max life.</summary>
		public void AddBond(float share) {
			bond = Math.Min(Player.statLifeMax2 * 2, bond + (int)(Player.statLifeMax2 * share));
			bondTime = 1800;
		}

		/// <summary>Damage bonus gathered on a stage (Encore of Tears).</summary>
		public float fanfare;
		public int fanfareTime;
		int lifeBefore;

		public override void OnHurt(Player.HurtInfo info) => Held?.OnHurt(Player, State(Held.Type), info);

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref Terraria.DataStructures.PlayerDeathReason damageSource) =>
			Held == null || !Held.LastChance(Player, State(Held.Type));

		/// <summary>A new shield replaces a weaker one.</summary>
		public void Shield(int amount, int ticks) {
			amount = (int)(amount * (1f + shieldStrength));
			if (amount >= shield) {
				shield = shieldMax = amount;
				shieldTime = ticks;
			}
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			// Whatever the shield can't take completely goes through, minus what was left of it.
			modifiers.ModifyHurtInfo += (ref Player.HurtInfo h) => {
				if (shield <= 0 || shield >= h.Damage) return;
				h.Damage -= shield;
				shield = shieldTime = 0;
			};
		}

		public override bool ConsumableDodge(Player.HurtInfo info) {
			if (shield < info.Damage || info.Damage <= 0) return false;
			shield -= info.Damage;
			Held?.OnAbsorb(Player, State(Held.Type), info.Damage);
			CombatText.NewText(Player.Hitbox, new Color(255, 220, 140), Language.GetTextValue("Mods.NotOriginal.Elements.Absorbed", info.Damage));
			SoundEngine.PlaySound(SoundID.NPCHit4, Player.Center);
			Player.SetImmuneTimeForAllTypes(Player.longInvince ? 80 : 40);
			return true;
		}

		public void Heal(float amount) {
			int life = Math.Max(1, (int)(amount * (1f + healing)));
			Artifacts.OnHeal(life);
			// A bond is paid back before anything heals.
			if (bond > 0) {
				int paid = Math.Min(bond, life);
				bond -= paid;
				life -= paid;
				if (life <= 0) return;
			}
			if (Player.whoAmI != Main.myPlayer || Player.statLife >= Player.statLifeMax2) return;
			Player.Heal(life);
		}
	}
}
