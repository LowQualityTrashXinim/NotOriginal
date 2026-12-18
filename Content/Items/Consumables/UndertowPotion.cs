using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class UndertowPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<UndertowBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(60, 140, 200), new Color(30, 90, 160), new Color(10, 50, 110) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

	public class UndertowBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.undertow = true;
	}
}
