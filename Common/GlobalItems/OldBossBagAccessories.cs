using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using G = NotOriginal.Content.Items.Weapons.Magic;
using M = NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Accessories;
using NotOriginal.Content.Items.Consumables;
using R = NotOriginal.Content.Items.Weapons.Ranged;
using S = NotOriginal.Content.Items.Weapons.Summon;
using static NotOriginal.Common.Systems.ResonancePerk;

namespace NotOriginal.Common.GlobalItems
{
	/// <summary>Adds the Expert accessories to the treasure bags of the eleven earlier bosses.</summary>
	public class OldBossBagAccessories : GlobalItem
	{
		private static Dictionary<int, int> map;

		public override void ModifyItemLoot(Item item, ItemLoot itemLoot) {
			map ??= new Dictionary<int, int> {
				[ModContent.ItemType<RootwardenBag>()] = ModContent.ItemType<HeartwoodSeed>(),
				[ModContent.ItemType<GloomcapBag>()] = ModContent.ItemType<SporeSac>(),
				[ModContent.ItemType<MatriarchBag>()] = ModContent.ItemType<MatriarchsVeil>(),
				[ModContent.ItemType<CinderbellBag>()] = ModContent.ItemType<CrackedBell>(),
				[ModContent.ItemType<CantorBag>()] = ModContent.ItemType<SirensHeart>(),
				[ModContent.ItemType<RefractorBag>()] = ModContent.ItemType<PrismCore>(),
				[ModContent.ItemType<RimeheartBag>()] = ModContent.ItemType<FrozenHeart>(),
				[ModContent.ItemType<ArchivistBag>()] = ModContent.ItemType<AnnotatedCodex>(),
				[ModContent.ItemType<HeraldBag>()] = ModContent.ItemType<HeraldsFeather>(),
				[ModContent.ItemType<MimesisBag>()] = ModContent.ItemType<HollowMirror>(),
				[ModContent.ItemType<OriginalBag>()] = ModContent.ItemType<FirstPage>(),
			};
			if (map.TryGetValue(item.type, out int accessory)) {
				itemLoot.Add(ItemDropRule.Common(accessory));
			}
		}
	}
}
