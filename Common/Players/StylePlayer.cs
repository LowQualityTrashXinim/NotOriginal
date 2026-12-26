using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utils;

namespace NotOriginal.Common.Players
{
	/// <summary>Everything a playstyle item can raise. Shares are fractions (0.1 = 10%).</summary>
	public enum Stat
	{
		// Tank
		Defense, Resist, Thorns, Barrier, Life, Regen,
		// Living Weapon
		Might, Tempo, Reach, Amount,
		// Debuffer
		Potency, Lasting, Stacks,
		// Anyone
		Damage, Crit, Speed, AttackSpeed,
	}

	/// <summary>
	/// The three playstyles. Tank: thorns, scaled by defense. Living Weapon: passive attacks with their own damage (Might),
	/// rate (Tempo), size (Reach) and number (Amount). Debuffer: afflictions (see <see cref="GlobalNPCs.AfflictionNPC"/>), raised by
	/// Potency, Lasting and Stacks. Also keeps the timers, counters and temporary boosts of the items that use them.
	/// </summary>
	public class StylePlayer : ModPlayer
	{
		/// <summary>Caps on what stacking can reach: full damage reduction would be immortality, and Amount and Tempo multiply each other.</summary>
		public const float MaxResist = 0.4f, MaxTempo = 1.5f;
		public const int MaxAmount = 6;

		float resist;
		public float thorns, might, tempo, reach, potency, lasting;
		public int amount, stacks;
		/// <summary>Ticks since the player last attacked.</summary>
		public int idle;
		/// <summary>Defense and max life at the end of the last tick, when everything was added up.</summary>
		public int defense, life;
		/// <summary>Tiles moved since the last tick.</summary>
		public float moved;

		readonly Dictionary<(Type, int), uint> ready = new();
		readonly Dictionary<(Type, int), float> tally = new();
		readonly List<(Stat stat, float amount, uint until)> boosts = new();
		readonly List<(float perTick, uint until)> mends = new();
		float mended;

		public IReadOnlyList<(Stat stat, float amount, uint until)> Boosts => boosts;

		public override void ResetEffects() {
			resist = thorns = might = tempo = reach = potency = lasting = 0f;
			amount = stacks = 0;
		}

		public override void PreUpdate() {
			idle = Player.ItemAnimationActive && Player.HeldItem.damage > 0 ? 0 : idle + 1;
			moved = Math.Min(4f, Player.velocity.Length() / 16f);
		}

		// Boosts count like equipment, so they apply before anything reads the stats.
		public override void UpdateEquips() {
			boosts.RemoveAll(b => b.until <= Main.GameUpdateCount);
			foreach (var (stat, amount, _) in boosts) Add(stat, amount);
			if (boosts.Count > 0) Player.AddBuff(ModContent.BuffType<Content.Buffs.Gear.Boosted>(), 2);
		}

		// Vanilla thorns (Thorns potion, turtle armor...) grow with the stat too.
		public override void PostUpdateEquips() {
			if (Player.thorns > 0f) Player.thorns *= 1f + thorns;
		}

		int sickness;

		public override void PostUpdate() {
			// Potion Sickness jumping up means a healing potion was drunk, by hand or by quick heal.
			int at = Player.FindBuffIndex(BuffID.PotionSickness);
			int now = at >= 0 ? Player.buffTime[at] : 0;
			if (now > sickness + 60 && Player.whoAmI == Main.myPlayer) Player.GetModPlayer<GearPlayer>().Drink();
			sickness = now;
			defense = Player.statDefense;
			life = Player.statLifeMax2;
			mends.RemoveAll(m => m.until <= Main.GameUpdateCount);
			foreach (var (perTick, _) in mends) mended += perTick;
			if (mended < 1f) return;
			int heal = (int)mended;
			mended -= heal;
			if (Player.statLife < Player.statLifeMax2 && !Player.dead) Player.statLife = Math.Min(Player.statLifeMax2, Player.statLife + heal);
		}

		public override void UpdateDead() {
			boosts.Clear();
			mends.Clear();
		}

		public void Add(Stat stat, float value) {
			switch (stat) {
				case Stat.Defense: Player.statDefense += (int)value; break;
				case Stat.Resist:
					value = Math.Min(value, MaxResist - resist);
					resist += value;
					Player.endurance += value;
					break;
				case Stat.Thorns: thorns += value; break;
				case Stat.Barrier: Player.GetModPlayer<AegisPlayer>().barrierMax += value; break;
				case Stat.Life: Player.statLifeMax2 += (int)value; break;
				case Stat.Regen: Player.lifeRegen += (int)(value * 2f); break;
				case Stat.Might: might += value; break;
				case Stat.Tempo: tempo = Math.Min(MaxTempo, tempo + value); break;
				case Stat.Reach: reach += value; break;
				case Stat.Amount: amount = Math.Min(MaxAmount, amount + (int)value); break;
				case Stat.Potency: potency += value; break;
				case Stat.Lasting: lasting += value; break;
				case Stat.Stacks: stacks += (int)value; break;
				case Stat.Damage: Player.GetDamage(DamageClass.Generic) += value; break;
				case Stat.Crit: Player.GetCritChance(DamageClass.Generic) += value; break;
				case Stat.Speed: Player.moveSpeed += value; break;
				case Stat.AttackSpeed: Player.GetAttackSpeed(DamageClass.Generic) += value; break;
			}
		}

		/// <summary>A boost for some seconds. The same amount of the same stat refreshes instead of stacking.</summary>
		public void Boost(Stat stat, float value, float seconds) {
			boosts.RemoveAll(b => b.stat == stat && b.amount == value);
			boosts.Add((stat, value, Main.GameUpdateCount + (uint)(seconds * 60f)));
		}

		/// <summary>Heals an amount spread over some seconds.</summary>
		public void Mend(float life, float seconds) => mends.Add((life / (seconds * 60f), Main.GameUpdateCount + (uint)(seconds * 60f)));

		public bool Due(Type key, int slot) => !ready.TryGetValue((key, slot), out uint at) || Main.GameUpdateCount >= at;
		public void Rest(Type key, int slot, float seconds) => ready[(key, slot)] = Main.GameUpdateCount + (uint)Math.Max(1f, seconds * 60f);

		/// <summary>Adds to a counter; true (and back to zero) once it reaches need.</summary>
		public bool Tally(Type key, int slot, float add, float need) {
			tally.TryGetValue((key, slot), out float now);
			now += add;
			bool done = now >= need;
			tally[(key, slot)] = done ? 0f : now;
			return done;
		}
	}
}
