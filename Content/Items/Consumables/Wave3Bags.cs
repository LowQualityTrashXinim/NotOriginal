using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Consumables
{
	public class CinderbellBag : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Purple;
			Item.expert = true;
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<Materials.EmberBronze>(), 1, 22, 30));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ModContent.ItemType<Weapons.Melee.EmberRapier>(),
				ModContent.ItemType<Weapons.Ranged.BellmouthBlunderbuss>(),
				ModContent.ItemType<Weapons.Magic.MoltenChime>(),
				ModContent.ItemType<Weapons.Summon.CinderChimeRod>()));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<NPCs.Cinderbell.Cinderbell>()));
		}
	}

	public class RimeheartBag : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Purple;
			Item.expert = true;
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<Materials.RimeShard>(), 1, 24, 32));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ModContent.ItemType<Weapons.Melee.Rimecleaver>(),
				ModContent.ItemType<Weapons.Ranged.HailstormRepeater>(),
				ModContent.ItemType<Weapons.Magic.ShatterglassWand>(),
				ModContent.ItemType<Weapons.Summon.FrostlingStaff>()));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<NPCs.Rimeheart.Rimeheart>()));
		}
	}

	public class HeraldBag : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Purple;
			Item.expert = true;
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<Materials.StarlitPlume>(), 1, 24, 32));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ModContent.ItemType<Weapons.Melee.Starsplitter>(),
				ModContent.ItemType<Weapons.Ranged.AstrolabeRifle>(),
				ModContent.ItemType<Weapons.Magic.OrreryStaff>(),
				ModContent.ItemType<Weapons.Summon.StarlaceWhip>()));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<NPCs.Herald.StarfallHerald>()));
		}
	}

}
