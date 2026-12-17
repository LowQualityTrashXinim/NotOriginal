using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Items.Placeable;

namespace NotOriginal.Content.Items.Accessories
{
	/// <summary>
	/// Wave 6 accessory base. Boss accessories are Expert-mode items; carrying that boss's trophy wakes a second bonus
	/// (+6% damage and +4 defense), shown in the tooltip with the trophy's icon.
	/// </summary>
	public abstract class W6Accessory : ModItem
	{
		protected virtual int Rarity => ItemRarityID.Expert;
		protected virtual int Value => Item.sellPrice(gold: 2);
		protected virtual bool Expert => false;
		protected virtual int TrophyType => 0;
		protected abstract void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player);

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = Rarity;
			Item.value = Value;
			Item.expert = Expert;
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			Set(player.GetModPlayer<Wave6Player>(), player.GetModPlayer<Wave5Player>(), player.GetModPlayer<AccessoryPlayer>(), player);
			if (TrophyType > 0 && Resonance.Owns(player, TrophyType)) {
				player.GetDamage(DamageClass.Generic) += 0.06f;
				player.statDefense += 4;
			}
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			if (TrophyType > 0) {
				bool on = Resonance.Owns(Main.LocalPlayer, TrophyType);
				tooltips.Add(new TooltipLine(Mod, "TrophyBonus", $"[i:{TrophyType}] " + Language.GetTextValue("Mods.NotOriginal.Misc.TrophyBonus")) {
					OverrideColor = on ? new Color(255, 210, 120) : new Color(130, 130, 140),
				});
			}
		}
	}

	public class HeartwoodSeed : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<RootwardenTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.heartwoodSeed = true; }
	}

	public class SporeSac : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<GloomcapTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.sporeSac = true; }
	}

	public class MatriarchsVeil : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<MatriarchTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.matriarchVeil = true; }
	}

	public class CrackedBell : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<CinderbellTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.crackedBell = true; }
	}

	public class SirensHeart : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<CantorTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.sirensHeart = true; }
	}

	public class PrismCore : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<RefractorTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.prismCore = true; }
	}

	public class FrozenHeart : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<RimeheartTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.frozenHeart = true; }
	}

	public class AnnotatedCodex : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<ArchivistTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.annotatedCodex = true; }
	}

	public class HeraldsFeather : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<HeraldTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.heraldsFeather = true; }
	}

	public class HollowMirror : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<MimesisTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.hollowMirror = true; }
	}

	public class FirstPage : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<OriginalTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.firstPage = true; }
	}

	public class LoamHeart : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<BurrowmotherTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.loamHeart = true; }
	}

	public class KeepersWick : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<LanternkeeperTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.keepersWick = true; }
	}

	public class ColossusBark : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<ColossusTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.colossusBark = true; }
	}

	public class RiposteCharm : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<MirrinTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.riposteCharm = true; }
	}

	public class Mainspring : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<ClockworkTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.mainspring = true; }
	}

	public class BloomSeed : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<HeartbloomTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.bloomSeed = true; }
	}

	public class SovereignsCartouche : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<SovereignTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.sovereignsCartouche = true; }
	}

	public class EclipseScale : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<PenumbraTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.eclipseScale = true; }
	}

	public class CartographersCompass : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<CartographerTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.cartographersCompass = true; }
	}

	public class HaloOfTheForsaken : W6Accessory
	{
		protected override bool Expert => true;
		protected override int TrophyType => ModContent.ItemType<UnwrittenTrophyItem>();
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.halo = true; }
	}

	public class PyromancersKit : W6Accessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.tinderBox = w5.lampOil = true; w6.pyromancer = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TinderBox>().AddIngredient<LampOilFlask>().AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class LivingEcosystem : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { acc.seedlingPouch = acc.antJar = true; w6.ecosystem = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SeedlingPouch>().AddIngredient<AntColonyJar>().AddIngredient<Materials.Thornhide>(6).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class CarillonOfRest : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 5);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { acc.tollingCharm = acc.sirensLullaby = true; w6.carillon = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TollingCharm>().AddIngredient<SirensLullaby>().AddIngredient(ItemID.HallowedBar, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class CometStompers : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.bouncecap = w5.meteorAnklet = true; w6.cometStompers = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Bouncecap>().AddIngredient<MeteorAnklet>().AddIngredient(ItemID.FallenStar, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class WardensChains : W6Accessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.hunterSnare = w5.chainlink = true; w6.wardensChains = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HuntersSnare>().AddIngredient<ChainlinkSash>().AddIngredient(ItemID.SoulofMight, 3).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class ReapersLedger : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 5);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.executionScroll = true; acc.graveLantern = true; w6.reapersLedger = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ExecutionScroll>().AddIngredient<GraveLantern>().AddIngredient(ItemID.SoulofFright, 3).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class DuelistsThornguard : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.duelist = true; acc.thornheart = true; w6.thornguard = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<DuelistsGlove>().AddIngredient<Thornheart>().AddIngredient<Materials.ValorShard>(6).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class GlacialCore : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 5);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.frozenTear = true; acc.pressureValve = true; w6.glacialCore = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FrozenTear>().AddIngredient<PressureValve>().AddIngredient(ItemID.FrostCore).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class VigilOfTwo : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 20);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.watcherEye = w5.twinSoul = true; w6.vigil = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WatchersEye>().AddIngredient<TwinSoul>().AddIngredient<Materials.MirrorEssence>(5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class GrandLedger : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 15);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { acc.echoLedger = acc.marginalia = true; w5.abacus = true; w6.grandLedger = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoLedger>().AddIngredient<MarginaliaBookmark>().AddIngredient<CelestialAbacus>().AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	public class BurrowlingPaw : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.burrowlingPaw = true; }
	}

	public class WispInAJar : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.wispJar = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Materials.WispWax>(8).AddIngredient(ItemID.Bottle).AddTile(TileID.Anvils).Register();
		}
	}

	public class GearworkGauntlet : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.gearworkGauntlet = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Materials.CogAlloy>(10).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class MirageMirrorShard : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.mirageShard = true; }
	}

	public class EchoKnightsCrest : W6Accessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.knightsCrest = true; }
	}

	public class PollenSachet : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.pollenSachet = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Materials.BloomCore>(8).AddIngredient(ItemID.Silk, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SunDiskAmulet : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.sunDisk = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Materials.PharaohsGilt>(8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class MothDustPouch : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Cyan;
		protected override int Value => Item.sellPrice(gold: 10);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.mothDust = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Materials.PenumbralSilk>(8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class AtlasFragment : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 12);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.atlasFragment = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Materials.StarchartVellum>(8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
