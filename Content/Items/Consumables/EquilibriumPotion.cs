using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Consumables
{
	public class EquilibriumPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<EquilibriumBuff>();
		protected override int Minutes => 8;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(255, 120, 160), new Color(120, 140, 255), new Color(200, 130, 220) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.FallenStar).AddTile(TileID.Bottles).Register();
		}
	}

	public class EquilibriumBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.equilibrium = true;
	}
}
