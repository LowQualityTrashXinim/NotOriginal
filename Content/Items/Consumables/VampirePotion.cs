using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class VampirePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<VampireBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(180, 30, 50), new Color(135, 22, 37), new Color(90, 15, 25) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

	public class VampireBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.vampire = true;
	}
}
