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
	/// <summary>Use: fires 14 bone bolts in every direction, dealing 25 damage each.</summary>
	public class BoneConductorsBaton : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Ring(p, Kit.Power(p, 2, 0.9f, W5Style.Bone), 14);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.4f, () => Kit.Volley(p, Kit.Power(p, 2, 0.6f, W5Style.Bone), 2, Flight.Lob));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.Feather, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
