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
	/// <summary>Godbreaker Knuckle, made from the Warlord's Knuckle: everything it does, stronger, and more.</summary>
	public class GodbreakerKnuckle : WarlordsKnuckle
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
			Kit.Give(p, Stat.Damage, 0.015f * (Kit.Style(p).defense / 10));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 4)) { Kit.Boost(p, Stat.Defense, 12f, 4f); Kit.Nova(p, Kit.Thorn(p, 5, 1.3f, W5Style.Brass), 10f); }
			if (Kit.Chance(0.2f) && Kit.Ready(p, this, 1, 1f)) Kit.Heal(p, 8);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WarlordsKnuckle>().AddIngredient(ItemID.FragmentVortex, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
