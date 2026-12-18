using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories
{
	public class BurrowlingPaw : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.burrowlingPaw = true; }
	}
}
