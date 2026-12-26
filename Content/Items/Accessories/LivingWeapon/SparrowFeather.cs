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
	/// <summary>Every 1.6s, fires 2 homing steel bolts at the nearest enemies, dealing 7 damage each.</summary>
	public class SparrowFeather : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Speed, 0.05f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.6f, () => Kit.Volley(p, Kit.Power(p, 1, 0.5f, W5Style.Steel), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Gel, 20).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Gel, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
