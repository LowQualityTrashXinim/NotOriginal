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

	public class AntColonyJar : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.antJar = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bottle).AddIngredient<Heartwood>(6).AddIngredient(ItemID.DirtBlock, 20).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class AmbushersVeil : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.ambushVeil = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(10).AddIngredient(ItemID.Silk, 5).AddTile(TileID.Loom).Register();
		}
	}

	public class GraveLantern : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Value => Item.sellPrice(gold: 2);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.graveLantern = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.WaterCandle).AddIngredient<EmberBronze>(4).AddTile(TileID.Anvils).Register();
		}
	}

	public class RefractingLens : ModAccessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.refractingLens = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(12).AddIngredient(ItemID.Lens, 2).AddTile(TileID.Anvils).Register();
		}
	}

	public class AppraisersMonocle : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.appraiserMonocle = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(8).AddIngredient(ItemID.Lens).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PressureValve : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.pressureValve = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SoulofMight, 5).AddIngredient<EmberBronze>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Thornheart : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.thornheart = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.LifeFruit).AddIngredient<Heartwood>(10).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Gyroscope : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.gyroscope = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BeetleHusk, 4).AddIngredient<StarlitPlume>(8).AddIngredient<EchoCrystal>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class EchoLedger : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 12);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.echoLedger = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 8).AddIngredient<ArchiveFragment>(10).AddIngredient<EchoCrystal>(10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class PolymathsSpark : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 25);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.polymathSpark = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(10).AddIngredient(ItemID.FragmentSolar, 3).AddIngredient(ItemID.FragmentVortex, 3)
				.AddIngredient(ItemID.FragmentNebula, 3).AddIngredient(ItemID.FragmentStardust, 3).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
