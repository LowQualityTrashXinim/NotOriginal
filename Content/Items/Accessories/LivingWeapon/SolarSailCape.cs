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
	/// <summary>Every 18 tiles you move, bursts into 8 fire rays 18 tiles long, dealing 72 damage each.</summary>
	public class SolarSailCape : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Speed, 0.08f);
		}

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 18f)) Kit.Star(p, Kit.Power(p, 4, 0.8f, W5Style.Fire), 8, 18f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.Ectoplasm, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
