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
	public class BarkmailTonic : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<BarkmailTonicBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.Gel, 3).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Getting hit strikes the attacker or the nearest enemy for (5 + 120% of your defense) damage.</summary>
	public class BarkmailTonicBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 1, 0.8f, W5Style.Leaf));
		}
	}
}
