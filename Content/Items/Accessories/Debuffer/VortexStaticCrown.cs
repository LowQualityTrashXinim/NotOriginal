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
	/// <summary>Critical hits inflict 4 Shock and burst the enemy with lightning, dealing 102 damage within 8 tiles, inflicting 2 Shock (CD: 0.5s).</summary>
	public class VortexStaticCrown : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Crit, 5f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (hit.Crit && Kit.Ready(p, this, 0, 0.5f)) { Kit.Afflict(p, target, Affliction.Shock, 4, 5); Kit.Blast(p, target, Kit.Power(p, 5, 0.6f, W5Style.Electric, Affliction.Shock, 2), 8f); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentVortex, 10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
