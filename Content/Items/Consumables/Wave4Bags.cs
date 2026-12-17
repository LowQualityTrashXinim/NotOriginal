using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Consumables
{
	public class MatriarchBag : ModItem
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
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<Materials.MirageSilk>(), 1, 22, 30));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ModContent.ItemType<Weapons.Melee.MirageKhopesh>(),
				ModContent.ItemType<Weapons.Ranged.MirageLongbow>(),
				ModContent.ItemType<Weapons.Magic.DuneTome>(),
				ModContent.ItemType<Weapons.Summon.ScarabStaff>()));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<NPCs.Matriarch.MirageMatriarch>()));
		}
	}

	public class RefractorBag : ModItem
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
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<Materials.PrismShard>(), 1, 24, 32));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ModContent.ItemType<Weapons.Melee.PrismLance>(),
				ModContent.ItemType<Weapons.Ranged.SpectrumRepeater>(),
				ModContent.ItemType<Weapons.Magic.RefractionStaff>(),
				ModContent.ItemType<Weapons.Summon.PrismWhip>()));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<NPCs.Refractor.Refractor>()));
		}
	}

	public class OriginalBag : ModItem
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
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<Materials.OriginFragment>(), 1, 28, 36));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ModContent.ItemType<Weapons.Melee.TheFirstBlade>(),
				ModContent.ItemType<Weapons.Ranged.PrimordialBow>(),
				ModContent.ItemType<Weapons.Magic.CodexOfFirsts>(),
				ModContent.ItemType<Weapons.Summon.FirstSummoning>()));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<NPCs.Original.TheOriginal>()));
		}
	}

}
