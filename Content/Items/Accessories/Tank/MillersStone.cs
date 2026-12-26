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
	public class MillersStone : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 3f);
			Kit.Give(p, Stat.Speed, -0.05f);
			p.noKnockback = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.Shackle).AddTile(TileID.Anvils).Register();
		}
	}
}
