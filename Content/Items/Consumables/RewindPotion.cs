using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class RewindPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<RewindBuff>();
		protected override int Minutes => 8;
		protected override int Rarity => ItemRarityID.Lime;
		protected override Color[] DrinkColors => new[] { new Color(255, 230, 150), new Color(220, 180, 90), new Color(160, 120, 50) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient<ArchiveFragment>().AddTile(TileID.Bottles).Register();
		}
	}

	public class RewindBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.rewind = true;
	}
}
