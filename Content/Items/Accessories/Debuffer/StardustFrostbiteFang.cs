using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>Your weapon hits have a 40% chance to inflict 4 Frost.</summary>
	public class StardustFrostbiteFang : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.React(p, Affliction.Frost, Affliction.Bleed, Kit.Power(p, 5, 1.6f, W5Style.Ice), 8f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.4f)) Kit.Afflict(p, target, Affliction.Frost, 4, 5);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
