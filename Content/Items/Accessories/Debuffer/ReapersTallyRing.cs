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
	/// <summary>Hitting an enemy with 25 or more affliction stacks bursts the enemy with void, dealing 425 damage within 10 tiles, inflicting 4 Hex (CD: 3s).</summary>
	public class ReapersTallyRing : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.1f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Stacks(target) >= 25 && Kit.Ready(p, this, 0, 3f)) Kit.Blast(p, target, Kit.Power(p, 5, 2.5f, W5Style.Void, Affliction.Hex, 4), 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
