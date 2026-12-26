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
	/// <summary>Use: summons 2 petal spirits that hunt for 6s, dealing 8 damage.</summary>
	public class BirdWhistleFlute : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Spirits(p, Kit.Power(p, 1, 0.6f, W5Style.Petal), 2, 6f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Tempo, 0.12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Daybloom, 6).AddIngredient(ItemID.Gel, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
