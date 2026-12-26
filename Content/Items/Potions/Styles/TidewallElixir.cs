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
	public class TidewallElixir : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<TidewallElixirBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Shiverthorn).AddIngredient(ItemID.SoulofFright).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>For every 20% of your max life lost to hits, releases a water blast around you, dealing (81 + 270% of your defense) damage within 16 tiles and throwing enemies back and heals 4% of your max life.</summary>
	public class TidewallElixirBuff : StylePotionBuff
	{
		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.2f)) { Kit.Nova(p, Kit.Thorn(p, 4, 1.8f, W5Style.Water), 16f, 8f); Kit.HealShare(p, 0.04f); }
		}
	}
}
