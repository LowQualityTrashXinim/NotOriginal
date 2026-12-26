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
	/// <summary>Use: fires 12 piercing light bolts at the nearest enemies, dealing 62 damage each.</summary>
	public class HallowedArmoryScroll : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Volley(p, Kit.Power(p, 4, 0.7f, W5Style.Light), 12, Flight.Straight);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.2f, () => Kit.Volley(p, Kit.Power(p, 4, 0.7f, W5Style.Light), 2, Flight.Straight));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.Cog, 15).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
