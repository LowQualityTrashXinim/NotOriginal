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
	/// <summary>Every 3s, drops a brass mine that bursts when an enemy comes near, dealing 57 damage within 7 tiles, inflicting 2 Bleed.</summary>
	public class TrapmastersCoffer : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Mine(p, Kit.Power(p, 3, 1.1f, W5Style.Brass, Affliction.Bleed, 2), 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
