using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class BreadcrumbPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<BreadcrumbBuff>();
		protected override int Minutes => 10;
		protected override Color[] DrinkColors => new[] { new Color(240, 210, 150), new Color(200, 160, 100), new Color(150, 110, 60) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.Torch, 3).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class ShroudPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<ShroudBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(120, 110, 140), new Color(80, 70, 100), new Color(40, 30, 60) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient<MirageSilk>().AddTile(TileID.Bottles).Register();
		}
	}

	public class OverkillPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<OverkillBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(255, 120, 60), new Color(200, 60, 30), new Color(120, 20, 10) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient<EmberBronze>().AddTile(TileID.Bottles).Register();
		}
	}

	public class RipplePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<RippleBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(140, 220, 255), new Color(70, 160, 220), new Color(30, 100, 170) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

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
}
