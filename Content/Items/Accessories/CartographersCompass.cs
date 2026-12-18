using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Placeable;

namespace NotOriginal.Content.Items.Accessories
{
	public class CartographersCompass : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<CartographerTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.cartographersCompass = true; }
	}
}
