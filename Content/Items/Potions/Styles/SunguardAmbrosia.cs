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
	public class SunguardAmbrosia : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<SunguardAmbrosiaBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.FragmentStardust).AddIngredient(ItemID.Waterleaf).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Getting hit bursts into 8 fire rays 20 tiles long, dealing (85 + 150% of your defense) damage each, inflicting 3 Burn (CD: 1.5s).</summary>
	public class SunguardAmbrosiaBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Defense, 12f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1.5f)) Kit.Star(p, Kit.Thorn(p, 5, 1f, W5Style.Fire, Affliction.Burn, 3), 8, 20f);
		}
	}
}
