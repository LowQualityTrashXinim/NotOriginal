using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Buffs.Gear
{
	/// <summary>No held item can be used again yet (holding them still works).</summary>
	public class ToolCooldown : GearCooldown { }

	/// <summary>Nothing can block another hit yet.</summary>
	public class GuardBroken : GearCooldown { }

	/// <summary>A style item can't save you again yet.</summary>
	public class LastStandCooldown : GearCooldown { }
}
