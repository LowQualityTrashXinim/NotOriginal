using Terraria;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier1
{
	/// <summary>Overheal up to 20 (healing past full life becomes temporary life).</summary>
	public class BrimmingHeart : Empowerment
	{
		public override int Cost => 1;

		public override void UpdateEmpowered(Player player) {
			AegisPlayer a = player.GetModPlayer<AegisPlayer>();
			a.overhealCap = System.Math.Max(a.overhealCap, 20);
		}
	}
}
