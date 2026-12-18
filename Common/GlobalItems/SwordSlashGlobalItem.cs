using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Common.GlobalItems
{
	/// <summary>Spawns a sword's <see cref="SwordSlash"/> at the start of each normal swing (right-click specials don't slash).</summary>
	public class SwordSlashGlobalItem : GlobalItem
	{
		public override bool? UseItem(Item item, Player player) {
			if (player.ItemAnimationJustStarted && player.whoAmI == Main.myPlayer && player.altFunctionUse != 2) {
				int slash = SwordSlash.For(item.type);
				if (slash > 0) {
					SwordSlash.Spawn(player.GetSource_ItemUse(item), player, item, slash, player.GetWeaponDamage(item), player.GetWeaponKnockback(item));
				}
			}
			return null;
		}
	}
}
