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
	/// <summary>Every 2s, releases a leaf blast around you, dealing (76 + 135% of your defense) damage within 12 tiles, inflicting 2 Bleed.</summary>
	public class ThroneOfThornsCrown : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
			Kit.Give(p, Stat.Thorns, 0.4f);
			Kit.Give(p, Stat.Defense, 3f * Math.Min(8, Kit.Near(p.Center, 25f).Count));
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Nova(p, Kit.Thorn(p, 5, 0.9f, W5Style.Leaf, Affliction.Bleed, 2), 12f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
