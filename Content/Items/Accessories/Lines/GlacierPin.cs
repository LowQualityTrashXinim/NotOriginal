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
	/// <summary>Glacier Pin, made from the Hoarfrost Pin: everything it does, stronger, and more.</summary>
	public class GlacierPin : HoarfrostPin
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 3f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.3f)) Kit.Afflict(p, target, Affliction.Frost, 3, 3);
			if (Kit.Stacks(target) >= 12 && Kit.Ready(p, this, 0, 3f)) Kit.Blast(p, target, Kit.Power(p, 3, 1f, W5Style.Ice, Affliction.Frost, 2), 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HoarfrostPin>().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.SpiderFang, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
