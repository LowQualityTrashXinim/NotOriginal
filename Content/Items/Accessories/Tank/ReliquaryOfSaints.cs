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
	/// <summary>Survives a killing blow with 30% life and releases a light blast around you, dealing (90 + 300% of your defense) damage within 14 tiles (CD: 180s, shared by everything that does this).</summary>
	public class ReliquaryOfSaints : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Life, 40f);
		}

		public override bool PreKill(Player p) {
			if (Kit.LastStand(p, 0.3f, 180f)) { Kit.Nova(p, Kit.Thorn(p, 4, 2f, W5Style.Light), 14f); return false; }
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.TurtleShell).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
