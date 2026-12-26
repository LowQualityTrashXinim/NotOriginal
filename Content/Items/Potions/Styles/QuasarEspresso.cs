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
	public class QuasarEspresso : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<QuasarEspressoBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.FragmentSolar).AddIngredient(ItemID.Deathweed).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+30% Tempo.</summary>
	public class QuasarEspressoBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Tempo, 0.3f);
			Kit.Give(p, Stat.Might, 0.1f);
		}
	}
}
