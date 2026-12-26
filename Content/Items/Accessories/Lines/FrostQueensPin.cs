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
	/// <summary>Frost Queen's Pin, made from the Glacier Pin: everything it does, stronger, and more.</summary>
	public class FrostQueensPin : GlacierPin
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Resist, 0.01f * Math.Min(6, Kit.Afflicted(p, 40f)));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.3f)) Kit.Afflict(p, target, Affliction.Frost, 3, 4);
			if (Kit.Stacks(target) >= 12 && Kit.Ready(p, this, 0, 3f)) Kit.Blast(p, target, Kit.Power(p, 4, 1.2f, W5Style.Ice, Affliction.Frost, 2), 8f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlacierPin>().AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.SpectreBar, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
