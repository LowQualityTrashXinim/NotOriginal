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
	/// <summary>Every 1.8s, fires 2 piercing leaf bolts at the nearest enemies, dealing 22 damage each.</summary>
	public class TwinBowBrooch : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.8f, () => Kit.Volley(p, Kit.Power(p, 2, 0.8f, W5Style.Leaf), 2, Flight.Straight));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.MeteoriteBar, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
