using System;
using Terraria;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.Elements
{
	/// <summary>
	/// How long an elemental weapon keeps up. All of them start equally strong (see <see cref="ElementalArm.BaseDamage"/>); what
	/// stars decide is how far they grow with the bosses you beat. 3 stars stay as they are, 4 stars grow until Plantera, 5 stars
	/// to the very end. The steps follow the damage of the mod's other weapons, a little below it, because kits, constellations,
	/// artifacts and reactions come on top.
	/// </summary>
	public static class ArmGrowth
	{
		// Start, a mechanical boss, Plantera, Golem, Lunatic Cultist, Moon Lord, The Unwritten.
		static readonly float[] Steps = { 1f, 1.2f, 1.5f, 1.75f, 2.4f, 3.2f, 4.5f };

		/// <summary>The last step a weapon with this many stars reaches.</summary>
		static int Last(int stars) => stars switch { 5 => Steps.Length - 1, 4 => 2, _ => 0 };

		/// <summary>How far this world has come.</summary>
		public static int Step => Wave6Downed.Downed(W6Boss.Unwritten) ? 6 : NPC.downedMoonlord ? 5 : NPC.downedAncientCultist ? 4 : NPC.downedGolemBoss ? 3 : NPC.downedPlantBoss ? 2 : NPC.downedMechBossAny ? 1 : 0;

		/// <summary>Damage multiplier of everything the weapon does, reactions included.</summary>
		public static float Now(int stars) => Steps[Math.Min(Step, Last(stars))];
		public static float Most(int stars) => Steps[Last(stars)];
	}
}
