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
	/// <summary>Every 1s, releases a fire blast around you, dealing 18 damage within 7 tiles, inflicting 1 Burn.</summary>
	public class EverburningCandle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.015f * Math.Min(8, Kit.Near(p.Center, 25f).Count));
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1f, () => Kit.Nova(p, Kit.Power(p, 3, 0.35f, W5Style.Fire, Affliction.Burn, 1), 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LivingFireBlock, 15).AddIngredient(ItemID.PixieDust, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
