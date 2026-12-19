using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Configs;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Faction bonuses. A weapon made from a key boss's material, or dropped by that boss, deals extra damage to the
	/// creatures of the boss's faction. A creature's faction comes from the biome and event tags of its Bestiary entry.
	/// </summary>
	public class FactionSystem : ModSystem
	{
		/// <summary>Per item type: a bit per <see cref="Key"/> whose faction the item is strong against.</summary>
		static uint[] itemKeys;
		/// <summary>Per NPC type: a bit per <see cref="Key"/> whose faction the creature belongs to. Filled on first use.</summary>
		static uint[] npcKeys;
		static bool[] npcKnown;
		static bool dropsAdded;

		public override void PostAddRecipes() {
			itemKeys = new uint[ItemLoader.ItemCount];
			Dictionary<int, int> keyOfMaterial = new Dictionary<int, int>();
			for (int k = 0; k < (int)Key.Count; k++) {
				keyOfMaterial[ProgressionKeys.Material((Key)k)] = k;
			}
			for (int i = 0; i < Recipe.numRecipes; i++) {
				Recipe r = Main.recipe[i];
				if (r.createItem.damage <= 0) {
					continue;
				}
				foreach (Item req in r.requiredItem) {
					if (keyOfMaterial.TryGetValue(req.type, out int k)) {
						itemKeys[r.createItem.type] |= 1u << k;
					}
				}
			}
		}

		public override void Unload() {
			itemKeys = null;
			npcKeys = null;
			npcKnown = null;
			dropsAdded = false;
		}

		// Drop rules are complete by the time a world loads, so boss drops (and their bags) are added here, once.
		public override void OnWorldLoad() {
			if (dropsAdded) {
				return;
			}
			dropsAdded = true;
			npcKeys = new uint[NPCLoader.NPCCount];
			npcKnown = new bool[NPCLoader.NPCCount];
			for (int k = 0; k < (int)Key.Count; k++) {
				List<int> drops = new List<int>();
				try {
					foreach (int boss in ProgressionKeys.Drops((Key)k)) {
						drops.AddRange(Drops(boss));
					}
				}
				catch (Exception e) {
					// A drop rule that can't report its rates only costs that boss's drop bonuses, so don't break the world load.
					Mod.Logger.Warn($"Could not read drops for {(Key)k}: {e.Message}");
					continue;
				}
				foreach (int item in drops) {
					if (ContentSamples.ItemsByType.TryGetValue(item, out Item sample) && sample.damage > 0) {
						itemKeys[item] |= 1u << k;
					}
				}
			}
		}

		static IEnumerable<int> Drops(int npcType) {
			List<DropRateInfo> rates = new List<DropRateInfo>();
			DropRateInfoChainFeed feed = new DropRateInfoChainFeed(1f);
			foreach (IItemDropRule rule in Main.ItemDropsDB.GetRulesForNPCID(npcType, false)) {
				rule.ReportDroprates(rates, feed);
			}
			int count = rates.Count;
			for (int i = 0; i < count; i++) {
				if (ItemID.Sets.BossBag[rates[i].itemId]) {
					foreach (IItemDropRule rule in Main.ItemDropsDB.GetRulesForItemID(rates[i].itemId)) {
						rule.ReportDroprates(rates, feed);
					}
				}
			}
			foreach (DropRateInfo info in rates) {
				yield return info.itemId;
			}
		}

		public static uint ItemKeys(int itemType) => itemKeys != null && itemType > 0 && itemType < itemKeys.Length ? itemKeys[itemType] : 0;

		public static uint NpcKeys(int npcType) {
			if (npcKeys == null || npcType <= 0 || npcType >= npcKeys.Length) {
				return 0;
			}
			if (!npcKnown[npcType]) {
				npcKnown[npcType] = true;
				npcKeys[npcType] = FromBestiary(npcType);
			}
			return npcKeys[npcType];
		}

		static uint FromBestiary(int npcType) {
			// Segments and parts resolve to the entry of the NPC they count for.
			BestiaryEntry entry = Main.BestiaryDB.FindEntryByNPCID(npcType);
			if (entry?.Info == null) {
				return 0;
			}
			uint keys = 0;
			for (int k = 0; k < (int)Key.Count; k++) {
				foreach (IBestiaryInfoElement tag in ProgressionKeys.FactionTags((Key)k)) {
					if (entry.Info.Contains(tag)) {
						keys |= 1u << k;
						break;
					}
				}
			}
			return keys;
		}

		/// <summary>Damage multiplier for a hit by something from <paramref name="itemType"/> on <paramref name="npc"/>.</summary>
		public static float Multiplier(int itemType, NPC npc) {
			int bonus = ProgressionConfig.Instance.FactionBonus;
			if (bonus <= 0 || (ItemKeys(itemType) & NpcKeys(npc.type)) == 0) {
				return 1f;
			}
			return 1f + bonus / 100f;
		}
	}
}
