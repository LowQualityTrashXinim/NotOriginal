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
	/// <summary>Every 12 tiles you move, releases a sand blast around you, dealing (102 + 180% of your defense) damage within 10 tiles and throwing enemies back.</summary>
	public class ColossusTreads : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 14f);
			Kit.Give(p, Stat.Speed, -0.05f);
			p.noKnockback = true;
		}

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 12f)) Kit.Nova(p, Kit.Thorn(p, 5, 1.2f, W5Style.Sand), 10f, 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.LunarTabletFragment, 8).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
