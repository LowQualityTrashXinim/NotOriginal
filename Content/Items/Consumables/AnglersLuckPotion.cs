using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class AnglersLuckPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<AnglersLuckBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Blue;
		protected override Color[] DrinkColors => new[] { new Color(90, 200, 230), new Color(67, 150, 172), new Color(45, 100, 115) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class AnglersLuckBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.anglersLuck = true;
	}
}
