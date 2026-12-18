using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class ProspectorPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<ProspectorBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(200, 150, 80), new Color(150, 112, 60), new Color(100, 75, 40) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient<Loamhide>().AddTile(TileID.Bottles).Register();
		}
	}

	public class ProspectorBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.prospector = true;
	}
}
