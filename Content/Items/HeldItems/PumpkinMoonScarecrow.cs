using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: drags non-boss enemies within 35 tiles to you and releases a fire blast around you, dealing (108 + 360% of your defense) damage within 12 tiles and throwing enemies back.</summary>
	public class PumpkinMoonScarecrow : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Pull(p, 35f) | Kit.Nova(p, Kit.Thorn(p, 4, 2.4f, W5Style.Fire), 12f, 9f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
			Kit.Give(p, Stat.Thorns, 0.3f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.TurtleShell).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
