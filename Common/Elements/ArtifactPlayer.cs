using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Utils;

namespace NotOriginal.Common.Elements
{
	/// <summary>Counts the artifacts worn, applies their stats and runs the bonuses of their sets.</summary>
	public class ArtifactPlayer : ModPlayer
	{
		class Track
		{
			public int worn, time, stacks, rest;
		}

		readonly Dictionary<ArtifactSet, Track> sets = new();
		float defenseShare;
		int life, lastBond;

		Track Of(ArtifactSet s) {
			if (!sets.TryGetValue(s, out Track t)) sets[s] = t = new Track();
			return t;
		}

		public int Worn(ArtifactSet s) => Of(s).worn;
		public int Time(ArtifactSet s) => Of(s).time;
		public int Stacks(ArtifactSet s) => Of(s).stacks;

		/// <summary>Starts (or refreshes) a set's timed bonus, adding a stack up to max. Stacks are lost when the time runs out.</summary>
		public void Start(ArtifactSet s, float seconds, int max = 1) {
			Track t = Of(s);
			t.time = (int)(seconds * 60f);
			if (t.stacks < max) t.stacks++;
		}

		/// <summary>Like Start, but keeps a number of its own choosing instead of counting stacks.</summary>
		public void Mark(ArtifactSet s, float seconds, int value) {
			Track t = Of(s);
			t.time = (int)(seconds * 60f);
			t.stacks = value;
		}

		/// <summary>Adds an amount up to max. Unlike Start, adding more doesn't refresh the time.</summary>
		public void Fill(ArtifactSet s, float seconds, int amount, int max) {
			Track t = Of(s);
			if (t.time <= 0) t.time = (int)(seconds * 60f);
			t.stacks = System.Math.Min(max, t.stacks + amount);
		}

		/// <summary>True at most once every so many seconds.</summary>
		public bool Rested(ArtifactSet s, float seconds) {
			Track t = Of(s);
			if (t.rest > 0) return false;
			t.rest = (int)(seconds * 60f);
			return true;
		}

		public override void ResetEffects() {
			defenseShare = 0f;
			foreach (Track t in sets.Values) t.worn = 0;
		}

		public void Wear(Artifact a) {
			Of(a.Set).worn++;
			Add(a.main, a.MainValue);
			for (int i = 0; i < 4; i++) Add(a.Sub(i).Stat, a.Sub(i).Value);
		}

		// After every accessory has been counted.
		public override void UpdateEquips() {
			ElementPlayer e = Player.GetModPlayer<ElementPlayer>();
			int change = Player.statLife - life, limit = System.Math.Max(2, Player.statLifeMax2 / 100);
			bool bond = e.bond != lastBond;
			life = Player.statLife;
			lastBond = e.bond;
			foreach (var (set, t) in sets) {
				if (t.worn >= 4) {
					if (System.Math.Abs(change) >= limit) set.OnLife(this, change);
					if (bond) set.OnBond(this);
				}
				if (t.rest > 0) t.rest--;
				if (t.time > 0 && --t.time == 0) {
					if (t.worn >= 4) set.OnEnd(this, t.stacks);
					t.stacks = 0;
				}
				if (t.worn >= 2) set.Two(this, e, Player);
				if (t.worn >= 4) set.Four(this, e, Player);
				else t.time = t.stacks = 0;
			}
			if (defenseShare > 0f) Player.statDefense.FinalMultiplier *= 1f + defenseShare;
		}

		public void Add(ArtStat stat, float v) {
			ElementPlayer e = Player.GetModPlayer<ElementPlayer>();
			switch (stat) {
				case ArtStat.None: break;
				case ArtStat.Life: Player.statLifeMax2 += (int)v; break;
				case ArtStat.LifeShare: Player.statLifeMax2 += (int)(Player.statLifeMax * v / 100f); break;
				case ArtStat.Defense: Player.statDefense += (int)v; break;
				case ArtStat.DefenseShare: defenseShare += v / 100f; break;
				case ArtStat.Damage: Player.GetDamage(DamageClass.Generic) += v / 100f; break;
				case ArtStat.Mastery: e.mastery += v; break;
				case ArtStat.Mana:
					Player.statManaMax2 += (int)v;
					Player.manaRegenBonus += (int)(v / 3f);
					break;
				case ArtStat.Crit: Player.GetCritChance(DamageClass.Generic) += v; break;
				case ArtStat.CritDamage: Player.ModPlayerStats().UpdateCritDamage += v / 100f; break;
				case ArtStat.Healing: e.healing += v / 100f; break;
				default: e.element[stat - ArtStat.Plain] += v / 100f; break;
			}
		}

		// ------------------------------------------------------------------ forwarding to full sets

		public void ModifyHit(NPC n, ElementShot s, ref NPC.HitModifiers m) {
			foreach (var (set, t) in sets) if (t.worn >= 4) set.ModifyHit(this, n, s, ref m);
		}

		public void OnHit(NPC n, ElementShot s) {
			foreach (var (set, t) in sets) if (t.worn >= 4) set.OnHit(this, n, s, n.life <= 0);
		}

		public void OnReaction(Reaction r, Element with, NPC n) {
			foreach (var (set, t) in sets) if (t.worn >= 4) set.OnReaction(this, r, with, n);
		}

		public void OnSkill() {
			foreach (var (set, t) in sets) if (t.worn >= 4) set.OnSkill(this);
		}

		public void OnBurst() {
			foreach (var (set, t) in sets) if (t.worn >= 4) set.OnBurst(this);
		}

		public void OnHeal(int life) {
			foreach (var (set, t) in sets) if (t.worn >= 4) set.OnHeal(this, life);
		}

		public override void OnHurt(Player.HurtInfo info) {
			foreach (var (set, t) in sets) if (t.worn >= 4) set.OnHurt(this);
		}

		public void OnShard(Element e) {
			foreach (var (set, t) in sets) if (t.worn >= 4) set.OnShard(this, e);
		}
	}
}
