using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class SporeburstPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<SporeburstBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(120, 180, 255), new Color(60, 110, 220), new Color(30, 50, 140) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.GlowingMushroom, 5).AddIngredient<GlowcapFiber>(2).AddTile(TileID.Bottles).Register();
		}
	}

	public class SporeburstBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.sporeburst = true;
	}
}
