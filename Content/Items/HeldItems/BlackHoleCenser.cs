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
	/// <summary>Use: drags non-boss enemies within 45 tiles to you and releases a void blast around you, dealing (255 + 450% of your defense) damage within 14 tiles.</summary>
	public class BlackHoleCenser : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;
		protected override int Cooldown => 16;

		protected override bool Use(Player p) {
			return Kit.Pull(p, 45f) | Kit.Nova(p, Kit.Thorn(p, 5, 3f, W5Style.Void), 14f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 10f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Pull(p, 20f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.Cog, 20).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
