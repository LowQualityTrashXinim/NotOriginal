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
	public class EchoKnightsCrest : W6Accessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.knightsCrest = true; }
	}
}
