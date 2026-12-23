using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Empowerments.Tier3
{
	/// <summary>Weapons fire one extra shot (stat system shoot request); -25% damage on those weapons.</summary>
	public class TwinEcho : Empowerment
	{
		public override int Cost => 3;

		public override void UpdateEmpowered(Player player) {
			if (GlyphPlayer.Eligible(player.HeldItem)) player.ModPlayerStats().Request_ShootExtra(1, 4f);
		}

		public override void ModifyWeaponDamage(Player player, Item item, ref StatModifier damage) {
			if (GlyphPlayer.Eligible(item)) damage *= 0.75f;
		}
	}
}
