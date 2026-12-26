using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>While 5 or more enemies are within 25 tiles, every 3s, releases a sound blast around you, dealing (9 + 105% of your defense) damage within 9 tiles and throwing enemies back.</summary>
	public class TurtleDrum : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 3f);
		}

		public override void Late(Player p) {
			if (Kit.Swarmed(p)) Kit.Every(p, this, 0, 3f, () => Kit.Nova(p, Kit.Thorn(p, 2, 0.7f, W5Style.Music), 9f, 5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.FossilOre, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.FossilOre, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
