using Terraria;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>Debuffs you inflict last 40% longer.</summary>
	public class LingeringPain : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			player.ModPlayerStats().DebuffTime += 0.4f;
		}
	}
}
