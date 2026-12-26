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
	/// <summary>Use: places a brass turret that fires bolts every 0.75s for 8s, dealing 31 damage and places a brass prism that fires beams every 0.75s for 8s, dealing 31 damage.</summary>
	public class ClockworkCommandRod : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Cooldown => 16;

		protected override bool Use(Player p) {
			return Kit.Turret(p, Kit.Power(p, 3, 0.6f, W5Style.Brass), 0, 8f) | Kit.Turret(p, Kit.Power(p, 3, 0.6f, W5Style.Brass), 2, 8f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Tempo, 0.15f);
			Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.SoulofFlight, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.SoulofFlight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
