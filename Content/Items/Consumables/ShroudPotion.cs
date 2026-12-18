using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class ShroudPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<ShroudBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(120, 110, 140), new Color(80, 70, 100), new Color(40, 30, 60) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient<MirageSilk>().AddTile(TileID.Bottles).Register();
		}
	}

	public class ShroudBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.shroud = true;
	}
}
