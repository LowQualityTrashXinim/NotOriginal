using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Buffs.Edge
{
	/// <summary>The cold has you: frozen fingers and heavy legs. The life drain is in EdgeHazardPlayer.</summary>
	public class Frostbitten : EdgeDebuff
	{
		protected override bool ShowTime => false;

		public override void Update(Player player, ref int buffIndex) {
			player.moveSpeed -= 0.35f;
			player.GetAttackSpeed(DamageClass.Generic) -= 0.15f;
		}
	}
}
