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
	/// <summary>Every 2.6s, releases an ice blast around you, dealing 16 damage within 9 tiles, inflicting 2 Frost.</summary>
	public class BlizzardGlobe : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.6f, () => Kit.Nova(p, Kit.Power(p, 2, 0.6f, W5Style.Ice, Affliction.Frost, 2), 9f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IceBlock, 50).AddIngredient(ItemID.JungleSpores, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
