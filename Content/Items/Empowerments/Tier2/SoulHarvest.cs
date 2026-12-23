using Terraria;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>Kills heal 3 life.</summary>
	public class SoulHarvest : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			player.ModPlayerStats().OnKillHealing.Flat += 3f;
		}
	}
}
