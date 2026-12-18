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
	public class RipplePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<RippleBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(140, 220, 255), new Color(70, 160, 220), new Color(30, 100, 170) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

	public class RippleBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.ripple = true;
	}
}
