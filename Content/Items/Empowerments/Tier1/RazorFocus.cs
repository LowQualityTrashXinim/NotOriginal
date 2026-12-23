using Terraria;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier1
{
	/// <summary>+20% critical strike damage.</summary>
	public class RazorFocus : Empowerment
	{
		public override int Cost => 1;

		public override void UpdateEmpowered(Player player) {
			player.ModPlayerStats().UpdateCritDamage += 0.2f;
		}
	}
}
