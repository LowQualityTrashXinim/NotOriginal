using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public abstract class ModPotion : ModItem
	{
		protected abstract int Buff { get; }
		protected abstract int Minutes { get; }
		protected abstract Color[] DrinkColors { get; }
		protected virtual int Rarity => ItemRarityID.Blue;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 20;
			ItemID.Sets.DrinkParticleColors[Type] = DrinkColors;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 28;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 15;
			Item.useTime = 15;
			Item.useTurn = true;
			Item.UseSound = SoundID.Item3;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.rare = Rarity;
			Item.value = Item.sellPrice(silver: 4);
			Item.buffType = Buff;
			Item.buffTime = Minutes * 60 * 60;
		}
	}

	public class EcholocationPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<EcholocationBuff>();
		protected override int Minutes => 8;
		protected override Color[] DrinkColors => new[] { new Color(120, 210, 255), new Color(70, 150, 220), new Color(30, 90, 160) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class QuakestepPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<QuakestepBuff>();
		protected override int Minutes => 8;
		protected override Color[] DrinkColors => new[] { new Color(190, 150, 100), new Color(140, 100, 60), new Color(90, 60, 30) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.StoneBlock, 10).AddIngredient(ItemID.Fireblossom).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class SporeburstPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<SporeburstBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(120, 180, 255), new Color(60, 110, 220), new Color(30, 50, 140) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.GlowingMushroom, 5).AddIngredient<GlowcapFiber>(2).AddTile(TileID.Bottles).Register();
		}
	}

	public class MirrorglassPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<MirrorglassBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(235, 240, 255), new Color(190, 200, 230), new Color(255, 170, 220) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.CrystalShard).AddIngredient<SirenScale>().AddTile(TileID.Bottles).Register();
		}
	}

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
}
