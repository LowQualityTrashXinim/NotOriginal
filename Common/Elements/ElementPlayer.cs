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

		public ElementalArm Held => Player.HeldItem.ModItem as ElementalArm;

		public override void Load() => BurstKey = KeybindLoader.RegisterKeybind(Mod, "ElementalBurst", "C");
		public override void Unload() => BurstKey = null;

		public override void ResetEffects() {
			mastery = shieldStrength = healing = cooldown = 0f;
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
			shield = shieldTime = 0;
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
				if (s.skill > 0 && --s.skill == 0 && arm.Charges > 1 && --s.charges > 0) s.skill = arm.Recharge(Player);
				if (s.burst > 0) s.burst--;
				if (s.time > 0) s.time--;
				if (s.time2 > 0) s.time2--;
				if (s.stance > 0) {
					s.stance--;
					if (s.stance == 0) arm.StanceEnd(Player, s);
				}
			}
			if (budget < 5 && Main.GameUpdateCount % 8 == 0) budget++;
			if (comboTime > 0 && --comboTime == 0) combo = 0;
			ElementalArm held = Held;
			held?.HoldArm(Player, State(held.Type));
			Show<SkillRest>(held == null ? 0 : State(held.Type).skill);
			Show<BurstRest>(held == null ? 0 : State(held.Type).burst);
			Show<ArmStance>(held == null ? 0 : State(held.Type).stance);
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
				plunging = false;
			}
		}

		// ------------------------------------------------------------------ hits

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (!proj.TryGetGlobalProjectile(out ElementShot s) || s.kind == Attack.None) return;
			ElementalArm arm = ItemLoader.GetItem(s.arm) as ElementalArm;
			if (s.kind != Attack.Reaction) modifiers.SourceDamage += element[(int)s.element] + attack[(int)s.kind];
			bool heavy = arm is { Heavy: true } && s.kind is Attack.Normal or Attack.Plunge;
			modifiers.FinalDamage *= ElementNPC.Of(target).Prepare(this, s, heavy);
			if (s.kind == Attack.Reaction) {
				modifiers.DisableCrit();
				return;
			}
			if (target.GetGlobalNPC<ArmMarks>().Omen) modifiers.FinalDamage *= 1.4f;
			arm?.ModifyArmHit(Player, target, s, ref modifiers);
			Artifacts.ModifyHit(target, s, ref modifiers);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Player.whoAmI != Main.myPlayer || !proj.TryGetGlobalProjectile(out ElementShot s) || s.kind == Attack.None) return;
			NPC body = GlobalNPCs.AfflictionNPC.Body(target);
			body.GetGlobalNPC<ElementNPC>().Resolve(body, this, s);
			if (s.kind == Attack.Reaction) return;
			target.GetGlobalNPC<ArmMarks>().Struck(Player, target, s);
			(ItemLoader.GetItem(s.arm) as ElementalArm)?.OnArmHit(Player, target, s, hit, damageDone);
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.owner == Player.whoAmI && o.ModProjectile is Content.Projectiles.Elements.ChalkFlower flower) flower.Bloom(target);
			}
			Artifacts.OnHit(target, s);
		}

		public void Reacted(Reaction r, Element with, NPC n, ElementShot s) {
			foreach (ElementalArm arm in ModContent.GetContent<ElementalArm>()) {
				if (arm.Type == s.arm) arm.OnReaction(Player, r, with, n, s);
			}
			Artifacts.OnReaction(r, with, n);
		}

		public void Favor(Element e, float bonus, int ticks) {
			favored = e;
			favoredBonus = bonus;
			favoredTime = ticks;
		}

		// ------------------------------------------------------------------ shield and healing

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
			CombatText.NewText(Player.Hitbox, new Color(255, 220, 140), Language.GetTextValue("Mods.NotOriginal.Elements.Absorbed", info.Damage));
			SoundEngine.PlaySound(SoundID.NPCHit4, Player.Center);
			Player.SetImmuneTimeForAllTypes(Player.longInvince ? 80 : 40);
			return true;
		}

		public void Heal(float amount) {
			int life = Math.Max(1, (int)(amount * (1f + healing)));
			if (Player.whoAmI != Main.myPlayer || Player.statLife >= Player.statLifeMax2) return;
			Player.Heal(life);
		}
	}
}
