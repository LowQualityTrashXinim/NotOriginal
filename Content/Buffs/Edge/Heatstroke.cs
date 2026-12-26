using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Buffs.Edge
{
	/// <summary>The heat has you: weaker attacks, and mana comes back slowly. The life drain is in EdgeHazardPlayer.</summary>
	public class Heatstroke : EdgeDebuff
	{
		protected override bool ShowTime => false;

		public override void Update(Player player, ref int buffIndex) {
			player.GetDamage(DamageClass.Generic) -= 0.15f;
			player.manaRegenDelay = System.Math.Max(player.manaRegenDelay, 30);
		}
	}
}
