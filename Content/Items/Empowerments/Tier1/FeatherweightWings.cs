using Terraria;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier1
{
	/// <summary>+25% wing flight time.</summary>
	public class FeatherweightWings : Empowerment
	{
		public override int Cost => 1;

		public override void UpdateEmpowered(Player player) {
			player.ModPlayerStats().WingUpTime += 0.25f;
		}
	}
}
