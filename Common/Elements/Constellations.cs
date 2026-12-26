using System.Collections.Generic;
using Terraria;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.Elements
{
	/// <summary>
	/// Constellations are Resonance for elemental weapons: each of the six has its own partner item and works on its own, in any order.
	/// The list of partners is in <see cref="ConstellationLinks"/>; what they do is in the weapons (<see cref="ElementalArm.C"/>).
	/// </summary>
	public static class Constellations
	{
		/// <summary>Weapon to its six partners, C1 first.</summary>
		public static readonly Dictionary<int, int[]> Table = new();

		/// <summary>Like a Resonance partner, and an open Void Bag counts too: six partners would fill an inventory quickly.</summary>
		public static bool Owns(Player p, int type) => Resonance.Owns(p, type) || p.HasItemInInventoryOrOpenVoidBag(type);
	}
}
