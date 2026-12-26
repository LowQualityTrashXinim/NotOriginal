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
	/// <summary>While 5 or more enemies are within 25 tiles, every 4s, drags non-boss enemies within 30 tiles to you and releases a void blast around you, dealing (127 + 225% of your defense) damage within 8 tiles.</summary>
	public class EventHorizonBelt : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 10f);
			p.noKnockback = true;
		}

		public override void Late(Player p) {
			if (Kit.Swarmed(p)) Kit.Every(p, this, 0, 4f, () => Kit.Pull(p, 30f) | Kit.Nova(p, Kit.Thorn(p, 5, 1.5f, W5Style.Void), 8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
