using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class PinataPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<PinataBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Blue;
		protected override Color[] DrinkColors => new[] { new Color(255, 170, 60), new Color(191, 127, 45), new Color(127, 85, 30) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class PinataBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.pinata = true;
	}
}
