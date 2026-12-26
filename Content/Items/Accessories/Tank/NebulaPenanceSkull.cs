using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>Getting hit fires 6 homing petal bolts at the nearest enemies, dealing (76 + 135% of your defense) damage each (CD: 1s).</summary>
	public class NebulaPenanceSkull : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1f)) Kit.Volley(p, Kit.Thorn(p, 5, 0.9f, W5Style.Petal), 6);
			if (Kit.Suffered(p, this, 1, info.Damage, 0.15f)) Kit.HealShare(p, 0.08f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
