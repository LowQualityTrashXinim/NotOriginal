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
	/// <summary>While standing still: +10 defense, +20% Thorns.</summary>
	public class BastionBoots : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
			if (Kit.Still(p)) { Kit.Give(p, Stat.Defense, 10f); Kit.Give(p, Stat.Thorns, 0.2f); }
		}

		public override void Late(Player p) {
			if (Kit.Still(p)) Kit.Every(p, this, 0, 2f, () => Kit.Nova(p, Kit.Thorn(p, 3, 0.6f, W5Style.Steel), 8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.UnicornHorn).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.UnicornHorn).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
