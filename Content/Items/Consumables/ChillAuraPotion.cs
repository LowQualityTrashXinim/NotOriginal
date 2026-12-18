using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class ChillAuraPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<ChillAuraBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;
		protected override Color[] DrinkColors => new[] { new Color(160, 220, 255), new Color(120, 165, 191), new Color(80, 110, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn).AddIngredient<RimeShard>().AddTile(TileID.Bottles).Register();
		}
	}

	public class ChillAuraBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.chillAura = true;
	}
}
