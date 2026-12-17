using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public abstract class ModAccessory : ModItem
	{
		protected abstract int Rarity { get; }
		protected abstract int Value { get; }
		protected abstract void Apply(AccessoryPlayer acc, Player player);

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = Rarity;
			Item.value = Value;
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			Apply(player.GetModPlayer<AccessoryPlayer>(), player);
		}
	}

	public class SeedlingPouch : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.seedlingPouch = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddIngredient(ItemID.Acorn, 10).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class MycelialLocket : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.mycelialLocket = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(10).AddIngredient(ItemID.GlowingMushroom, 10).AddIngredient(ItemID.Chain).AddTile(TileID.Anvils).Register();
		}
	}

	public class TollingCharm : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Value => Item.sellPrice(gold: 2);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.tollingCharm = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddIngredient(ItemID.Chain).AddTile(TileID.Hellforge).Register();
		}
	}

	public class SirensLullaby : ModAccessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.sirensLullaby = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(12).AddIngredient(ItemID.Seashell, 2).AddTile(TileID.Anvils).Register();
		}
	}

	public class ResonantTuningFork : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.tuningFork = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(10).AddIngredient(ItemID.HallowedBar, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class FrostbiteSpurs : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.frostbiteSpurs = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddIngredient(ItemID.IceBlock, 20).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class MarginaliaBookmark : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.marginalia = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(10).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class CometTail : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.cometTail = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddIngredient(ItemID.FallenStar, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class DeferredHourglass : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 12);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.deferredHourglass = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 8).AddIngredient<EchoCrystal>(10).AddIngredient<StarlitPlume>(6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class FracturedSelf : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 20);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.fracturedSelf = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(12).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
