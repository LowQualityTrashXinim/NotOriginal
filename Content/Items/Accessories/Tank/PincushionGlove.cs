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
	/// <summary>Every 5th weapon hit fires 8 steel bolts in every direction, dealing (7 + 75% of your defense) damage each.</summary>
	public class PincushionGlove : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 5)) Kit.Ring(p, Kit.Thorn(p, 2, 0.5f, W5Style.Steel), 8);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
