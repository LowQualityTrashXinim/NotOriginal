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
	/// <summary>Use: heals 30% of your max life and removes one debuff from you.</summary>
	public class HolyGrail : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Cooldown => 24;

		protected override bool Use(Player p) {
			return Kit.HealShare(p, 0.3f) | Kit.Cleanse(p);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
			Kit.Give(p, Stat.Life, 40f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.TurtleShell).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
