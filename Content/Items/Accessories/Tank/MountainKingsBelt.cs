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
	public class MountainKingsBelt : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
			Kit.Give(p, Stat.Life, 5f * (Kit.Style(p).defense / 10));
			p.noKnockback = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
