using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class EncorePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<EncoreBuff>();
		protected override int Minutes => 10;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override Color[] DrinkColors => new[] { new Color(220, 180, 255), new Color(160, 110, 230), new Color(90, 50, 160) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.Ectoplasm).AddIngredient<ArchiveFragment>().AddTile(TileID.Bottles).Register();
		}
	}

	public class EncoreBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.encore = true;
	}
}
