using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class EchoPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<EchoBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;
		protected override Color[] DrinkColors => new[] { new Color(190, 170, 255), new Color(142, 127, 191), new Color(95, 85, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient<CogAlloy>().AddTile(TileID.Bottles).Register();
		}
	}

	public class EchoBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.echo = true;
	}
}
