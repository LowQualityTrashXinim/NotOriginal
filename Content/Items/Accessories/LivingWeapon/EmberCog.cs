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
	/// <summary>Every 9s, places a fire turret that fires bolts every 0.75s for 6s, dealing 14 damage.</summary>
	public class EmberCog : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 9f, () => Kit.Turret(p, Kit.Power(p, 2, 0.5f, W5Style.Fire), 0, 6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.MeteoriteBar, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
