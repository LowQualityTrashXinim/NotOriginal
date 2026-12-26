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
	/// <summary>Every 2.2s, bursts into 6 light rays 16 tiles long, dealing 31 damage each.</summary>
	public class PrismSeed : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.2f, () => Kit.Star(p, Kit.Power(p, 3, 0.6f, W5Style.Light), 6, 16f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.SoulofFlight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
