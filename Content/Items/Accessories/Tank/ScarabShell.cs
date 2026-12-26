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
	/// <summary>Blocks a hit completely and fires 10 sand bolts in every direction, dealing (11 + 120% of your defense) damage each (CD: 22s, shared by everything that blocks).</summary>
	public class ScarabShell : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
		}

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 22f)) { Kit.Ring(p, Kit.Thorn(p, 2, 0.8f, W5Style.Sand), 10); return true; }
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FossilOre, 10).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.FossilOre, 10).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
