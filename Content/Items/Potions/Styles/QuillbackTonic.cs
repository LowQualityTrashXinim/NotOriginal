using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Potions.Styles
{
	public class QuillbackTonic : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;
		protected override int Buff => ModContent.BuffType<QuillbackTonicBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.Obsidian, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Getting hit fires 8 bone bolts in every direction, dealing (9 + 105% of your defense) damage each (CD: 1s).</summary>
	public class QuillbackTonicBuff : StylePotionBuff
	{
		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1f)) Kit.Ring(p, Kit.Thorn(p, 2, 0.7f, W5Style.Bone), 8);
		}
	}
}
