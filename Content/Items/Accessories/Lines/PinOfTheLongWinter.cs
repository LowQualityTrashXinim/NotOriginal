using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Pin of the Long Winter, made from the Frost Queen's Pin: everything it does, stronger, and more.</summary>
	public class PinOfTheLongWinter : FrostQueensPin
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 7f);
			Kit.Give(p, Stat.Resist, 0.015f * Math.Min(6, Kit.Afflicted(p, 40f)));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.35f)) Kit.Afflict(p, target, Affliction.Frost, 5, 5);
			if (Kit.Stacks(target) >= 15 && Kit.Ready(p, this, 0, 3f)) Kit.Blast(p, target, Kit.Power(p, 5, 1.8f, W5Style.Ice, Affliction.Frost, 2), 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FrostQueensPin>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.Cog, 20).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
