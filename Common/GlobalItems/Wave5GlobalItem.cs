using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.GlobalItems
{
	/// <summary>Magpie Feather hook: coin pickups.</summary>
	public class Wave5GlobalItem : GlobalItem
	{
		public override bool OnPickup(Item item, Player player) {
			if (item.IsACoin) {
				player.GetModPlayer<Wave5Player>().PickedUpCoins(item.type);
			}
			return true;
		}
	}
}
