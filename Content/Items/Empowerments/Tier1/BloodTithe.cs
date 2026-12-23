using Terraria;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier1
{
	/// <summary>Hits heal 1% of the damage dealt (at most once per second).</summary>
	public class BloodTithe : Empowerment
	{
		public override int Cost => 1;

		public override void UpdateEmpowered(Player player) {
			PlayerStatsHandle s = player.ModPlayerStats();
			s.LifeSteal += 0.01f;
			s.LifeSteal.Flat += 0.01f;
		}
	}
}
