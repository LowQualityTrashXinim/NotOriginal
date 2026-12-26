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
	/// <summary>Every 4s, releases a light blast around you, dealing (4 + 90% of your defense) damage within 7 tiles.</summary>
	public class WatchmansLantern : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Nova(p, Kit.Thorn(p, 1, 0.6f, W5Style.Light), 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Daybloom, 5).AddIngredient(ItemID.Cactus, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
