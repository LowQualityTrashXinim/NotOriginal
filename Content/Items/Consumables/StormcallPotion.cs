using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class StormcallPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<StormcallBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(120, 170, 255), new Color(90, 127, 191), new Color(60, 85, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

	public class StormcallBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.stormcall = true;
	}
}
