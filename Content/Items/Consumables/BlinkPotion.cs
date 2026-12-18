using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class BlinkPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<BlinkBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(200, 160, 255), new Color(140, 90, 230), new Color(80, 40, 160) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.FallenStar).AddIngredient<EmberBronze>().AddTile(TileID.Bottles).Register();
		}
	}

	public class BlinkBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.blink = true;
	}
}
