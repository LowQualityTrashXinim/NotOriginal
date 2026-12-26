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
	public class ThunderheadTonic : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<ThunderheadTonicBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.ChlorophyteOre, 3).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 1.5s, drops 3 lightning beams from the sky on random enemies, dealing 54 damage each, inflicting 1 Shock.</summary>
	public class ThunderheadTonicBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Skyfall(p, Kit.Power(p, 4, 0.6f, W5Style.Electric, Affliction.Shock, 1), 3));
		}
	}
}
