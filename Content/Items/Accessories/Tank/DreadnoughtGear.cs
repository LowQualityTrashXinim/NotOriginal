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
	/// <summary>Immune to knockback.</summary>
	public class DreadnoughtGear : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 10f);
			Kit.Give(p, Stat.Speed, -0.08f);
			Kit.Give(p, Stat.Thorns, 0.04f * (Kit.Style(p).defense / 10));
			p.noKnockback = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.BeetleHusk, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
