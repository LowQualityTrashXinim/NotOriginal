using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Common.Players
{
	/// <summary>The one alchemy effect the stat system has no field for: Long Brew Flask halves potion healing.</summary>
	public class AlchemyPlayer : ModPlayer
	{
		public bool longBrew;

		public override void ResetEffects() => longBrew = false;

		public override void GetHealLife(Item item, bool quickHeal, ref int healValue) {
			if (longBrew) healValue /= 2;
		}
	}
}
