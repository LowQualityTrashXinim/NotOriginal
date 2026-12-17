using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	/// <summary>Wave 5 accessories. Effects live in <see cref="Wave5Player"/>.</summary>
	public abstract class W5Accessory : ModAccessory
	{
		protected abstract void Set(Wave5Player w5);

		protected override void Apply(AccessoryPlayer acc, Player player) => Set(player.GetModPlayer<Wave5Player>());
	}

	public class TinderBox : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Set(Wave5Player w5) => w5.tinderBox = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(8).AddIngredient(ItemID.Torch, 15).AddIngredient(ItemID.Wood, 10).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class MagpieFeather : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Set(Wave5Player w5) => w5.magpie = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(6).AddIngredient(ItemID.Feather, 5).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class Bouncecap : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Set(Wave5Player w5) => w5.bouncecap = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(10).AddIngredient(ItemID.GlowingMushroom, 20).AddIngredient(ItemID.Gel, 20).AddTile(TileID.Anvils).Register();
		}
	}

	public class HuntersSnare : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Set(Wave5Player w5) => w5.hunterSnare = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(8).AddIngredient(ItemID.Rope, 30).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.Anvils).Register();
		}
	}

	public class ChainlinkSash : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1, silver: 50);
		protected override void Set(Wave5Player w5) => w5.chainlink = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(10).AddIngredient(ItemID.Chain, 6).AddTile(TileID.Anvils).Register();
		}
	}

	public class ExecutionScroll : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Value => Item.sellPrice(gold: 2);
		protected override void Set(Wave5Player w5) => w5.executionScroll = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(8).AddIngredient(ItemID.Book).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Bookcases).Register();
		}
	}

	public class BoneRattle : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Value => Item.sellPrice(gold: 2);
		protected override void Set(Wave5Player w5) => w5.boneRattle = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(6).AddIngredient(ItemID.Bone, 30).AddTile(TileID.Anvils).Register();
		}
	}

	public class DuelistsGlove : W5Accessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Set(Wave5Player w5) => w5.duelist = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(8).AddIngredient(ItemID.Leather, 2).AddTile(TileID.Anvils).Register();
		}
	}

	public class LampOilFlask : W5Accessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Set(Wave5Player w5) => w5.lampOil = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(8).AddIngredient(ItemID.Gel, 30).AddIngredient(ItemID.Bottle).AddTile(TileID.Anvils).Register();
		}
	}

	public class FrozenTear : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Set(Wave5Player w5) => w5.frozenTear = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddIngredient(ItemID.SoulofFright, 4).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class RetributionCoil : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Set(Wave5Player w5) => w5.retribution = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.Wire, 20).AddIngredient(ItemID.SoulofMight, 4).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PuppeteersStrings : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Set(Wave5Player w5) => w5.puppeteer = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(10).AddIngredient(ItemID.Silk, 10).AddIngredient(ItemID.Ectoplasm, 4).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ErrataSlip : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Set(Wave5Player w5) => w5.errata = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class MeteorAnklet : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Set(Wave5Player w5) => w5.meteorAnklet = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(10).AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.BeetleHusk, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class WatchersEye : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Set(Wave5Player w5) => w5.watcherEye = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(10).AddIngredient(ItemID.Lens, 5).AddIngredient(ItemID.LihzahrdPowerCell).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class CelestialAbacus : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 12);
		protected override void Set(Wave5Player w5) => w5.abacus = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 10).AddIngredient(ItemID.FragmentSolar, 5).AddIngredient(ItemID.FragmentVortex, 5).AddIngredient(ItemID.FragmentNebula, 5).AddIngredient(ItemID.FragmentStardust, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class EventHorizon : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 12);
		protected override void Set(Wave5Player w5) => w5.eventHorizon = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 10).AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.FragmentVortex, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class TwinSoul : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 20);
		protected override void Set(Wave5Player w5) => w5.twinSoul = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(12).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class MimicsMask : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 20);
		protected override void Set(Wave5Player w5) => w5.mimicMask = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(12).AddIngredient(ItemID.LunarBar, 6).AddIngredient(ItemID.SoulofNight, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class PointOfOrigin : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 25);
		protected override void Set(Wave5Player w5) => w5.pointOfOrigin = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
