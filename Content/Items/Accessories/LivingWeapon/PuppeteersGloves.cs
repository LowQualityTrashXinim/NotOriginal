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
	/// <summary>Every 9s, places an ink drone that follows you and fires bolts every 0.75s for 8s, dealing 54 damage.</summary>
	public class PuppeteersGloves : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.12f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 9f, () => Kit.Turret(p, Kit.Power(p, 4, 0.6f, W5Style.Ink), 3, 8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.Cog, 15).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
