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
	public class OverkillPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<OverkillBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(255, 120, 60), new Color(200, 60, 30), new Color(120, 20, 10) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient<EmberBronze>().AddTile(TileID.Bottles).Register();
		}
	}

	public class OverkillBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.overkill = true;
	}
}
