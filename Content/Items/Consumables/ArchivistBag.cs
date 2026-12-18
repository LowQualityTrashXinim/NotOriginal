using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.NPCs.Archivist;

namespace NotOriginal.Content.Items.Consumables
{
	public class ArchivistBag : ModItem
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
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<ArchiveFragment>(), 1, 24, 32));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1,
				ModContent.ItemType<LexiconGlaive>(),
				ModContent.ItemType<QuillRepeater>(),
				ModContent.ItemType<UnfinishedManuscript>(),
				ModContent.ItemType<Erratum>()));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<Archivist>()));
		}
	}
}
