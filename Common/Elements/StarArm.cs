using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Common.Elements
{
	/// <summary>
	/// The 3 and 4 star weapons: a combo, a charged attack, a plunge and one passive. No element, skill, burst or constellations.
	/// Override the hooks below for the passive. Extra hits it makes count as Attack.Skill, so they never set the passive off again.
	/// </summary>
	public abstract class StarArm : ElementalArm
	{
		public override Element Element => Element.None;
		public override int Stars => 4;
		protected sealed override float SkillCooldown => 0f;
		protected sealed override float BurstCooldown => 0f;
		public override bool AltFunctionUse(Player player) => false;
		public sealed override void TryBurst(Player p) { }
		protected sealed override void Skill(Player p, ArmState s, Vector2 aim, bool down) { }
		protected sealed override void Burst(Player p, ArmState s, Vector2 aim) { }
		protected override Element Infusion(Player p, ArmState s) => Element.None;

		public override int Combo => Grip switch { Grip.Greatsword or Grip.Bow => 4, Grip.Tome => 3, _ => 5 };
		protected override float ChargedTime => Grip switch { Grip.Bow => 2f, Grip.Tome => 1.5f, _ => 1.3f };
		/// <summary>What a tome shoots.</summary>
		protected virtual Look Shot => Look.Splash;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			float mult = step == Combo - 1 ? 1.3f : 1f;
			if (Grip == Grip.Bow) {
				if (Style == ArmStyle.Barrage) aim = aim.RotatedByRandom(0.07f);
				bool sniper = Style == ArmStyle.Sniper;
				Bolt(p, p.MountedCenter + aim * 20f, aim * (sniper ? 22f : 15f), mult, Attack.Normal, Element.None, Look.Arrow, sniper ? Fly.Straight : Fly.Arrow);
			}
			else if (Grip == Grip.Tome) {
				bool volley = Style == ArmStyle.Volley;
				Bolt(p, p.MountedCenter + aim * 16f, aim.RotatedByRandom(volley ? 0.08f : 0f) * (volley ? 15f : 11f), mult, Attack.Normal, Element.None, Shot, volley ? Fly.Straight : Fly.Homing);
			}
			else base.Normal(p, s, aim, step);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			if (Grip == Grip.Tome) {
				Vector2 at = Cursor(p, 40f);
				Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element.None, 5f));
			}
			else base.Charged(p, s, aim);
			AfterCharge(p, s, aim);
		}

		// ------------------------------------------------------------------ hooks for the passive

		static bool Own(ElementShot shot) => shot.kind is Attack.Normal or Attack.Charged or Attack.Plunge;

		/// <summary>One of its own attacks is about to hit.</summary>
		protected virtual void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) { }
		/// <summary>One of its own attacks hit.</summary>
		protected virtual void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) { }
		/// <summary>An extra hit of the passive landed.</summary>
		protected virtual void Extra(Player p, ArmState s, NPC n) { }
		protected virtual void Kill(Player p, ArmState s, NPC n) { }
		protected virtual void AfterCharge(Player p, ArmState s, Vector2 aim) { }
		/// <summary>Every tick in your hand.</summary>
		protected virtual void Hold(Player p, ArmState s) { }
		/// <summary>You just took it out.</summary>
		protected virtual void Draw(Player p, ArmState s, float away) { }
		/// <summary>Your life went up or down by 2 or more at once while it was in your hand.</summary>
		protected virtual void LifeMoved(Player p, ArmState s, int change) { }
		/// <summary>You picked up something it dropped.</summary>
		public virtual void Gift(Player p, ArmState s) { }

		public sealed override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (Own(shot)) Bonus(p, S(p), target, shot, ref m);
		}

		public sealed override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (Own(shot)) Hit(p, s, target, shot, hit.Crit, damage);
			else Extra(p, s, target);
			if (target.life <= 0) Kill(p, s, target);
		}

		// count[0] is your life last tick; the numbered timers don't touch it.
		public sealed override void HoldArm(Player p, ArmState s) {
			int change = p.statLife - s.count[0];
			s.count[0] = p.statLife;
			if (Math.Abs(change) >= 2) LifeMoved(p, s, change);
			Hold(p, s);
		}

		public sealed override void SwitchedIn(Player p, ArmState s, float away) {
			s.count[0] = p.statLife;
			Draw(p, s, away);
		}

		/// <summary>What all of them can do is written once; each item's own tooltip is only its passive.</summary>
		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			base.ModifyTooltips(tooltips);
			int at = tooltips.FindIndex(l => l.Name.StartsWith("Tooltip"));
			if (at >= 0) tooltips.Insert(at, new TooltipLine(Mod, "Basic", Terraria.Localization.Language.GetTextValue("Mods.NotOriginal.Elements.Basic." + Grip, Combo)));
		}

		// ------------------------------------------------------------------ helpers

		/// <summary>True at most once every so many seconds. Uses clock 1 unless told otherwise.</summary>
		protected static bool Every(ArmState s, float seconds, int n = 1) {
			if (s.clock[n] > 0) return false;
			s.clock[n] = (int)(seconds * 60f);
			return true;
		}

		/// <summary>One more stack up to max, and all of them last again. Lost when the time runs out.</summary>
		protected static void Stack(ArmState s, int max, float seconds, int n = 2) {
			s.count[n] = Math.Min(max, s.count[n] + 1);
			s.clock[n] = (int)(seconds * 60f);
		}

		/// <summary>Turns the passive on for a while. Shown as a buff.</summary>
		protected static void Start(ArmState s, float seconds) => s.stance = (int)(seconds * 60f);
		protected static bool On(ArmState s) => s.stance > 0;

		protected static void Power(Player p, float share) => p.GetDamage(DamageClass.Generic) += share;
		protected static bool Charge(ElementShot shot) => shot.kind == Attack.Charged;
		protected static bool Plain(ElementShot shot) => shot.kind is Attack.Normal or Attack.Charged;

		/// <summary>A blast around an enemy that was hit.</summary>
		protected static void Pop(Player p, Vector2 at, float tiles, ElementShot shot, float mult) => Arms.Blast(p, at, tiles, shot, mult, Element.None, Attack.Skill, 3f);

		/// <summary>Something falls on an enemy.</summary>
		protected void Drop(Player p, NPC n, float mult, Look look, float burst = 0f) {
			ArmBolt b = Bolt(p, n.Center - new Vector2(Main.rand.NextFloat(-40f, 40f), 300f), Vector2.Zero, burst > 0f ? 0.1f : mult, Attack.Skill, Element.None, look, Fly.Straight, burst, mult);
			b.Projectile.velocity = (n.Center - b.Projectile.Center).SafeNormalize(Vector2.UnitY) * 18f;
			b.Projectile.tileCollide = false;
			b.Projectile.timeLeft = 40;
		}

		/// <summary>Jumps from the enemy that was hit to others near it, or back to it if it is alone.</summary>
		protected static void Chain(Player p, NPC from, ElementShot shot, int count, float mult) {
			List<NPC> near = Near(from.Center, 24f, from.whoAmI);
			if (near.Count == 0) near.Add(from);
			Vector2 last = from.Center;
			for (int i = 0; i < Math.Min(count, near.Count); i++) {
				NPC n = near[i];
				Vector2 start = last;
				last = n.Center;
				Later(p, 6 + i * 7, () => {
					if (!n.active) return;
					for (int k = 0; k < 14; k++) Dust.NewDustPerfect(Vector2.Lerp(start, n.Center, k / 14f), DustID.SilverFlame, Vector2.Zero, 0, default, 1.1f).noGravity = true;
					Pop(p, n.Center, 1.5f, shot, mult);
				});
			}
		}

		/// <summary>Whether the hit landed on the upper third of an enemy: its weak spot.</summary>
		protected static bool WeakSpot(Player p, NPC n) => E(p).hitAt.Y < n.position.Y + n.height * 0.35f;

		static bool Any(NPC n, params int[] buffs) {
			foreach (int b in buffs) if (n.HasBuff(b)) return true;
			return false;
		}
		// Elements count, and so do the ordinary debuffs that mean the same thing.
		protected static bool Hot(NPC n) => ElementNPC.Of(n).Has(Element.Fire) || Any(n, BuffID.OnFire, BuffID.OnFire3, BuffID.CursedInferno, BuffID.ShadowFlame, BuffID.Daybreak);
		protected static bool Soaked(NPC n) => ElementNPC.Of(n).Has(Element.Water) || n.wet || Any(n, BuffID.Wet);
		protected static bool Cold(NPC n) => ElementNPC.Of(n).Has(Element.Ice) || Any(n, BuffID.Frostburn, BuffID.Frostburn2, BuffID.Chilled, BuffID.Frozen);
		protected static bool Shocked(NPC n) => ElementNPC.Of(n).Has(Element.Lightning) || Any(n, BuffID.Electrified);
		/// <summary>Has an element or any debuff.</summary>
		protected static bool Ailing(NPC n) {
			if (ElementNPC.Of(n).aura != Element.None) return true;
			for (int i = 0; i < NPC.maxBuffs; i++) if (n.buffTime[i] > 0 && Main.debuff[n.buffType[i]]) return true;
			return false;
		}

		/// <summary>Other elemental weapons (any star) in your hotbar.</summary>
		protected int Others(Player p) {
			int count = 0;
			for (int i = 0; i < 10; i++) if (p.inventory[i].ModItem is ElementalArm a && a.Type != Type) count++;
			return count;
		}
	}
}
