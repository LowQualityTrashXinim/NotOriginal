using Terraria;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>+30% invincibility time after being hit.</summary>
	public class LongGrace : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			player.ModPlayerStats().Iframe += 0.3f;
		}
	}
}
