using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Buffs.Edge
{
	/// <summary>Lungs full of spores: potions heal less (EdgePlayer) and life drains (EdgeHazardPlayer).</summary>
	public class Choking : EdgeDebuff
	{
		protected override bool ShowTime => false;

		public override void Update(Player player, ref int buffIndex) {
			player.jumpSpeedBoost -= 1f;
		}
	}
}
