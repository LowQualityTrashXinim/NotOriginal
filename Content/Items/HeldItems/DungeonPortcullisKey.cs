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
	/// <summary>Use: raises a steel wall on the nearest enemy's side for 7s that destroys enemy projectiles, dealing (67 + 225% of your defense) damage to what touches it.</summary>
	public class DungeonPortcullisKey : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Wall(p, Kit.Thorn(p, 4, 1.5f, W5Style.Steel), 7f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 3f)) Kit.Root(p, 8f, 1.5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.TurtleShell).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
