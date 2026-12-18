using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.ItemDropRules
{
	/// <summary>Drops only when the other half of a boss pair is gone.</summary>
	public class LastOfPairCondition : IItemDropRuleCondition
	{
		private readonly int other;

		public LastOfPairCondition(int other) {
			this.other = other;
		}

		public bool CanDrop(DropAttemptInfo info) => !NPC.AnyNPCs(other);
		public bool CanShowItemDropInUI() => true;
		public string GetConditionDescription() => null;
	}
}
