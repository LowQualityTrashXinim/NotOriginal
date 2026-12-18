using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class RecoilPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<RecoilBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(255, 170, 80), new Color(220, 110, 40), new Color(150, 60, 20) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.ExplosivePowder).AddIngredient<EmberBronze>().AddTile(TileID.Bottles).Register();
		}
	}

	public class RecoilBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.recoil = true;
	}
}
