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
	/// <summary>Survives a killing blow with 50% life and bursts into 16 light rays 30 tiles long, dealing (255 + 450% of your defense) damage each and gives you +20% damage reduction for 6s (CD: 150s, shared by everything that does this).</summary>
	public class AegisOfFinalDawn : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 12f);
		}

		public override bool PreKill(Player p) {
			if (Kit.LastStand(p, 0.5f, 150f)) { Kit.Star(p, Kit.Thorn(p, 5, 3f, W5Style.Light), 16, 30f); Kit.Boost(p, Stat.Resist, 0.2f, 6f); return false; }
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
