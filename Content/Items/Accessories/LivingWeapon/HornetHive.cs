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
	/// <summary>Every 4s, summons 2 brass spirits that hunt for 4s, dealing 14 damage, inflicting 1 Toxin.</summary>
	public class HornetHive : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Spirits(p, Kit.Power(p, 2, 0.5f, W5Style.Brass, Affliction.Toxin, 1), 2, 4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
