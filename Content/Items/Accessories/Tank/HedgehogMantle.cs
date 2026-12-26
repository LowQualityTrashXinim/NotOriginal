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
	/// <summary>Getting hit fires 8 leaf bolts in every direction, dealing (8 + 90% of your defense) damage each (CD: 2s).</summary>
	public class HedgehogMantle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 3f);
			Kit.Give(p, Stat.Thorns, 0.1f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Ring(p, Kit.Thorn(p, 2, 0.6f, W5Style.Leaf), 8);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.Obsidian, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
