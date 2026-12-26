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
	/// <summary>Hitting an enemy with 12 or more affliction stacks bursts the enemy with ice, dealing 72 damage within 8 tiles, inflicting 3 Frost (CD: 3s).</summary>
	public class BrittleCrystalHeart : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Stacks(target) >= 12 && Kit.Ready(p, this, 0, 3f)) Kit.Blast(p, target, Kit.Power(p, 3, 1.4f, W5Style.Ice, Affliction.Frost, 3), 8f);
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Frost, 2, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.SoulofLight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
