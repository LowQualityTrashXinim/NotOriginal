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
	public class PandemicDraught : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<PandemicDraughtBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.SoulofFright).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Killing an enemy spreads 100% of its afflictions to enemies within 20 tiles.</summary>
	public class PandemicDraughtBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Lasting, 0.1f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 20f, 1f);
		}
	}
}
