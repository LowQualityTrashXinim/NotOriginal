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
	public class MoonshineOfTheDead : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<MoonshineOfTheDeadBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.CursedFlame).AddTile(TileID.Bottles).Register();
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.Ichor).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Killing an enemy summons 1 moon spirit that hunts for 4s, dealing 31 damage.</summary>
	public class MoonshineOfTheDeadBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			if (Kit.Night(p)) Kit.Give(p, Stat.Might, 0.15f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spirits(p, Kit.Power(p, 3, 0.6f, W5Style.Lunar), 1, 4f);
		}
	}
}
