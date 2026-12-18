using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.GlobalItems
{
	/// <summary>Equilibrium Potion: hearts restore mana too, and mana stars heal.</summary>
	public class EquilibriumGlobalItem : GlobalItem
	{
		public override bool OnPickup(Item item, Player player) {
			if (!player.GetModPlayer<PotionPlayer>().equilibrium) {
				return true;
			}
			if (item.type == ItemID.Heart || item.type == ItemID.CandyApple || item.type == ItemID.CandyCane) {
				int mana = System.Math.Min(20, player.statManaMax2 - player.statMana);
				player.statMana += mana;
				if (mana > 0 && player.whoAmI == Main.myPlayer) {
					player.ManaEffect(mana);
				}
			}
			else if (item.type == ItemID.Star || item.type == ItemID.SoulCake || item.type == ItemID.SugarPlum) {
				player.Heal(10);
			}
			return true;
		}
	}
}
