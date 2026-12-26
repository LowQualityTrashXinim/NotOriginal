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
	public class DrownedAnchor : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Speed, -0.08f);
			p.noKnockback = true;
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 5f, () => Kit.Pull(p, 20f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
