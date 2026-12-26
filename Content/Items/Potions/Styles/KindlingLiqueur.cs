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
	public class KindlingLiqueur : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Buff => ModContent.BuffType<KindlingLiqueurBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.BeeWax).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 1.5s, releases a fire blast around you, dealing 14 damage within 6 tiles, inflicting 1 Burn.</summary>
	public class KindlingLiqueurBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Nova(p, Kit.Power(p, 2, 0.5f, W5Style.Fire, Affliction.Burn, 1), 6f));
		}
	}
}
