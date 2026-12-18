using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class QuakestepPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<QuakestepBuff>();
		protected override int Minutes => 8;
		protected override Color[] DrinkColors => new[] { new Color(190, 150, 100), new Color(140, 100, 60), new Color(90, 60, 30) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.StoneBlock, 10).AddIngredient(ItemID.Fireblossom).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class QuakestepBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) {
			potions.quakestep = true;
			player.noFallDmg = true;
		}
	}
}
