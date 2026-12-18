using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class HomingPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<HomingBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;
		protected override Color[] DrinkColors => new[] { new Color(170, 140, 255), new Color(127, 105, 191), new Color(85, 70, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient<EchoCrystal>().AddTile(TileID.Bottles).Register();
		}
	}

	public class HomingBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.homing = true;
	}
}
