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
	/// <summary>Every 1.6s, fires 3 lobbed bone bolts at the nearest enemies, dealing 12 damage each.</summary>
	public class RestlessBoneBracelet : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.6f, () => Kit.Volley(p, Kit.Power(p, 2, 0.45f, W5Style.Bone), 3, Flight.Lob));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.Wire, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
