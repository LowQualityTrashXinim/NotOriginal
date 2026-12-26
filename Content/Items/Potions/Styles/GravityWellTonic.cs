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
	public class GravityWellTonic : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<GravityWellTonicBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Blinkroot).AddIngredient(ItemID.FragmentVortex).AddIngredient(ItemID.Fireblossom).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>While 5 or more enemies are within 25 tiles, every 4s, drags non-boss enemies within 28 tiles to you and releases a void blast around you, dealing (102 + 180% of your defense) damage within 8 tiles.</summary>
	public class GravityWellTonicBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
		}

		public override void Late(Player p) {
			if (Kit.Swarmed(p)) Kit.Every(p, this, 0, 4f, () => Kit.Pull(p, 28f) | Kit.Nova(p, Kit.Thorn(p, 5, 1.2f, W5Style.Void), 8f));
		}
	}
}
