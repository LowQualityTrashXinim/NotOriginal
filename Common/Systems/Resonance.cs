using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Resonance: a weapon gains an extra effect while a partner item is in your inventory or equipped.
	/// Inspired by the synergy system of the author's other mod; this is an independent implementation.
	/// </summary>
	public static class Resonance
	{
		public static readonly Dictionary<int, List<(int partner, ResonancePerk perk)>> Table = new Dictionary<int, List<(int, ResonancePerk)>>();

		public static void Add(int weapon, int partner, ResonancePerk perk) {
			if (!Table.TryGetValue(weapon, out var list)) {
				Table[weapon] = list = new List<(int, ResonancePerk)>();
			}
			list.Add((partner, perk));
		}

		public static bool Owns(Player player, int type) {
			Players.EmpowermentPlayer emp = player.GetModPlayer<Players.EmpowermentPlayer>();
			// Harmonic Soul (empowerment): every partner counts as owned.
			if (player.HasItem(type) || emp.Has<Content.Items.Empowerments.Tier3.HarmonicSoul>()) {
				return true;
			}
			// Distant Chord (empowerment): partners in the Piggy Bank and Safe count too.
			if (emp.Has<Content.Items.Empowerments.Tier2.DistantChord>()) {
				foreach (Item it in player.bank.item) {
					if (it.type == type) return true;
				}
				foreach (Item it in player.bank2.item) {
					if (it.type == type) return true;
				}
			}
			for (int i = 0; i < player.armor.Length; i++) {
				if (player.armor[i].type == type) {
					return true;
				}
			}
			return false;
		}

		/// <summary>Whether the weapon has this exact link (partner and effect), owned or not.</summary>
		public static bool Linked(int weapon, int partner, ResonancePerk perk) {
			if (weapon <= 0 || !Table.TryGetValue(weapon, out var list)) {
				return false;
			}
			foreach (var (p, k) in list) {
				if (p == partner && k == perk) return true;
			}
			return false;
		}

		public static bool Active(Player player, int weapon, ResonancePerk perk) {
			if (weapon <= 0 || !Table.TryGetValue(weapon, out var list)) {
				return false;
			}
			foreach (var (partner, p) in list) {
				if (p == perk && Owns(player, partner)) {
					return true;
				}
			}
			return false;
		}
	}
}
