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
	public class BreadcrumbPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<BreadcrumbBuff>();
		protected override int Minutes => 10;
		protected override Color[] DrinkColors => new[] { new Color(240, 210, 150), new Color(200, 160, 100), new Color(150, 110, 60) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.Torch, 3).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class BreadcrumbBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.breadcrumb = true;
	}
}
