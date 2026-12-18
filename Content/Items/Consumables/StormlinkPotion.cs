using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class StormlinkPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<StormlinkBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;
		protected override Color[] DrinkColors => new[] { new Color(170, 240, 255), new Color(90, 200, 255), new Color(40, 120, 200) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.SoulofFlight).AddIngredient<RimeShard>().AddTile(TileID.Bottles).Register();
		}
	}

	public class StormlinkBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.stormlink = true;
	}
}
