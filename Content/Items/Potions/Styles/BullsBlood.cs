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
	public class BullsBlood : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;
		protected override int Buff => ModContent.BuffType<BullsBloodBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.JungleSpores).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Immune to knockback.</summary>
	public class BullsBloodBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			p.noKnockback = true;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Boost(p, Stat.Speed, 0.2f, 4f); Kit.Boost(p, Stat.Damage, 0.08f, 4f);
		}
	}
}
