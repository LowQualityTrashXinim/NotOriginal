using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class FusePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<FuseBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override Color[] DrinkColors => new[] { new Color(255, 140, 40), new Color(191, 105, 30), new Color(127, 70, 20) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient<PharaohsGilt>().AddTile(TileID.Bottles).Register();
		}
	}

	public class FuseBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.fuse = true;
	}
}
