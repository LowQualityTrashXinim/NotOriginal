using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: places a steel turret that fires bolts every 0.75s for 8s, dealing 8 damage.</summary>
	public class TinSoldierBox : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;
		protected override int Cooldown => 16;

		protected override bool Use(Player p) {
			return Kit.Turret(p, Kit.Power(p, 1, 0.6f, W5Style.Steel), 0, 8f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Might, 0.08f);
			Kit.Give(p, Stat.Tempo, 0.08f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.GoldBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.PlatinumBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.GoldBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.PlatinumBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
