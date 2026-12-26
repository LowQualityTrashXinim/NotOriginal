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
	/// <summary>Every 1.2s, sends a lightning beam through up to 6 enemies, dealing 45 damage each, inflicting 1 Shock.</summary>
	public class TeslaHeart : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.2f, () => Kit.Chain(p, Kit.Power(p, 4, 0.5f, W5Style.Electric, Affliction.Shock, 1), 6));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.Cog, 15).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
