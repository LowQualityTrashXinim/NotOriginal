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
	public class RimeguardElixir : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<RimeguardElixirBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Shiverthorn).AddIngredient(ItemID.SoulofFlight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Getting hit releases an ice blast around you, dealing (20 + 120% of your defense) damage within 10 tiles, inflicting 3 Frost (CD: 2s).</summary>
	public class RimeguardElixirBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Nova(p, Kit.Thorn(p, 3, 0.8f, W5Style.Ice, Affliction.Frost, 3), 10f);
		}
	}
}
