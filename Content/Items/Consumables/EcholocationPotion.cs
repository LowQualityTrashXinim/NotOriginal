using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class EcholocationPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<EcholocationBuff>();
		protected override int Minutes => 8;
		protected override Color[] DrinkColors => new[] { new Color(120, 210, 255), new Color(70, 150, 220), new Color(30, 90, 160) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class EcholocationBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.echolocation = true;
	}
}
