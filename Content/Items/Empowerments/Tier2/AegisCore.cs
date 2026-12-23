using Terraria;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>+35 barrier.</summary>
	public class AegisCore : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			player.GetModPlayer<AegisPlayer>().barrierMax += 35f;
		}
	}
}
