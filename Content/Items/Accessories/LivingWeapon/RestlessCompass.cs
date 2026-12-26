using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>While moving fast: +20% Might.</summary>
	public class RestlessCompass : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Speed, 0.06f);
			if (Kit.Moving(p)) Kit.Give(p, Stat.Might, 0.2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.Wire, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
