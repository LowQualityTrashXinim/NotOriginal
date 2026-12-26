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
	/// <summary>While standing still: +10% damage reduction, +30% Thorns.</summary>
	public class WeepingAngelDoll : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			if (Kit.Still(p)) { Kit.Give(p, Stat.Resist, 0.1f); Kit.Give(p, Stat.Thorns, 0.3f); }
		}

		public override void Late(Player p) {
			if (Kit.Still(p)) Kit.Every(p, this, 0, 4f, () => Kit.Stasis(p, 12f, 3f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
