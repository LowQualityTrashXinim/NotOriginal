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
	/// <summary>Use: fires 6 homing steel bolts at the nearest enemies, dealing 26 damage each, inflicting 3 Bleed.</summary>
	public class ScalpelCase : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Cooldown => 10;

		protected override bool Use(Player p) {
			return Kit.Volley(p, Kit.Power(p, 3, 0.5f, W5Style.Steel, Affliction.Bleed, 3), 6);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Crit, 5f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (hit.Crit) Kit.Afflict(p, target, Affliction.Bleed, 2, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.SpiderFang, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.SpiderFang, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
