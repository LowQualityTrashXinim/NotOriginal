using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class RicochetPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<RicochetBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;
		protected override Color[] DrinkColors => new[] { new Color(190, 230, 255), new Color(120, 180, 230), new Color(60, 110, 180) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn).AddIngredient<RimeShard>().AddTile(TileID.Bottles).Register();
		}
	}

	public class RicochetBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.ricochet = true;
	}
}
