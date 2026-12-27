using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Empowerments;
using NotOriginal.Content.Items.SpellCards;

namespace NotOriginal.Common.Roguelike
{
	/// <summary>
	/// Run loot. Weapon, armor and accessory pools are built from every loaded item (vanilla, this mod, other mods) and
	/// split by rarity; each loot tier in docs/roguelike/loot.json takes a rarity range. Cards go by card rarity,
	/// Empowerments by cost.
	/// </summary>
	public static class RunLoot
	{
		static List<int>[] weapons, armor, accessories;
		static List<int>[] cards;
		static List<int>[] empowerments;
		static List<int>[] runes;
		static Dictionary<int, List<int>> ammo;

		const int Rarities = 12;

		static void Build() {
			if (weapons != null) return;
			weapons = NewBuckets(Rarities);
			armor = NewBuckets(Rarities);
			accessories = NewBuckets(Rarities);
			cards = NewBuckets(4);
			empowerments = NewBuckets(4);
			runes = NewBuckets(6);
			ammo = new Dictionary<int, List<int>>();
			for (int type = 1; type < ItemLoader.ItemCount; type++) {
				if (!ContentSamples.ItemsByType.TryGetValue(type, out Item item) || item.IsAir) continue;
				if (ItemID.Sets.Deprecated[type] || ItemID.Sets.ItemsThatShouldNotBeInInventory[type]) continue;
				if (item.ModItem is SpellCard sc) {
					cards[Math.Clamp(sc.Def.Rarity, 0, 3)].Add(type);
					continue;
				}
				if (item.ModItem is Empowerment emp) {
					empowerments[Math.Clamp(emp.Cost, 1, 3)].Add(type);
					continue;
				}
				if (item.ModItem is Rune rune) {
					runes[Math.Clamp(rune.Tier, 1, 5)].Add(type);
					continue;
				}
				if (item.ModItem is RelicWeapon or Elements.ElementalArm || item.ModItem?.GetType().Namespace?.Contains("Roguelike") == true) continue;
				if (item.ammo > 0 && item.consumable && item.damage > 0 && item.rare >= 0) {
					if (!ammo.TryGetValue(item.ammo, out List<int> a)) ammo[item.ammo] = a = new List<int>();
					a.Add(type);
					continue;
				}
				if (item.rare < 0 || item.vanity || item.questItem || item.mountType >= 0 || item.makeNPC > 0) continue;
				int rare = Math.Clamp(item.rare, 0, Rarities - 1);
				if (item.accessory || item.ModItem is HeldTool) {
					accessories[rare].Add(type);
				}
				else if ((item.headSlot >= 0 || item.bodySlot >= 0 || item.legSlot >= 0) && item.defense > 0) {
					armor[rare].Add(type);
				}
				else if (item.damage > 0 && item.useStyle != ItemUseStyleID.None && !item.consumable && item.ammo == AmmoID.None
					&& item.pick == 0 && item.axe == 0 && item.hammer == 0 && item.fishingPole == 0 && item.createTile < 0 && item.createWall < 0) {
					weapons[rare].Add(type);
				}
			}
		}

		static List<int>[] NewBuckets(int n) => Enumerable.Range(0, n).Select(_ => new List<int>()).ToArray();

		/// <summary>A random item from the buckets in the tier's rarity range, widening the range if it is empty.</summary>
		static int FromRange(List<int>[] buckets, LootTier tier, UnifiedRandom rand) {
			for (int widen = 0; widen < Rarities; widen++) {
				var pool = new List<int>();
				for (int r = Math.Max(0, tier.RarityMin - widen); r <= Math.Min(Rarities - 1, tier.RarityMax + widen); r++) pool.AddRange(buckets[r]);
				if (pool.Count > 0) return pool[rand.Next(pool.Count)];
			}
			return ItemID.None;
		}

		static int Weighted(int[] weights, UnifiedRandom rand) {
			int total = weights.Sum();
			if (total <= 0) return 0;
			int roll = rand.Next(total);
			for (int i = 0; i < weights.Length; i++) {
				roll -= weights[i];
				if (roll < 0) return i;
			}
			return 0;
		}

		public static int Weapon(int tier, UnifiedRandom rand) {
			Build();
			return FromRange(weapons, RunDatabase.Tiers[tier], rand);
		}

		public static int ArmorOrAccessory(int tier, UnifiedRandom rand) {
			Build();
			return FromRange(rand.NextBool() ? armor : accessories, RunDatabase.Tiers[tier], rand);
		}

		public static int Card(int tier, UnifiedRandom rand) {
			Build();
			int r = Weighted(RunDatabase.Tiers[tier].CardWeights, rand);
			for (int i = r; i >= 0; i--) {
				if (cards[i].Count > 0) return cards[i][rand.Next(cards[i].Count)];
			}
			return ItemID.None;
		}

		public static int HealPotion(int tier, UnifiedRandom rand) => RunDatabase.HealPotions[Weighted(RunDatabase.Tiers[tier].PotionWeights, rand)];
		public static int ManaPotion(int tier, UnifiedRandom rand) => RunDatabase.ManaPotions[Weighted(RunDatabase.Tiers[tier].PotionWeights, rand)];

		public static int BuffPotion(int tier, UnifiedRandom rand) {
			var pool = RunDatabase.BuffPotions.Where(b => b.item > 0 && b.minTier <= tier).ToList();
			return pool.Count == 0 ? ItemID.IronskinPotion : pool[rand.Next(pool.Count)].item;
		}

		/// <summary>The best ammo for a weapon up to the tier's rarity, or 0 if it takes none.</summary>
		public static int AmmoFor(int weapon, int tier, UnifiedRandom rand) {
			Build();
			Item w = ContentSamples.ItemsByType[weapon];
			if (w.useAmmo <= 0 || !ammo.TryGetValue(w.useAmmo, out List<int> list)) return 0;
			int maxRare = RunDatabase.Tiers[tier].RarityMax;
			var fit = list.Where(t => ContentSamples.ItemsByType[t].rare <= maxRare).OrderByDescending(t => ContentSamples.ItemsByType[t].rare).Take(3).ToList();
			if (fit.Count == 0) fit = list.OrderBy(t => ContentSamples.ItemsByType[t].rare).Take(1).ToList();
			return fit[rand.Next(fit.Count)];
		}

		public static int Empowerment(int tier, UnifiedRandom rand) {
			Build();
			int maxCost = tier < 4 ? 1 : tier < 7 ? 2 : 3;
			int cost = rand.Next(1, maxCost + 1);
			for (int c = cost; c >= 1; c--) {
				if (empowerments[c].Count > 0) return empowerments[c][rand.Next(empowerments[c].Count)];
			}
			return ItemID.None;
		}

		/// <summary>A rune for the shop: any rune up to the tier the depth allows (runes never appear in chests).</summary>
		public static int RuneFor(int tier, UnifiedRandom rand) {
			Build();
			int max = RunDatabase.RuneMaxTier[Math.Clamp(tier, 0, RunDatabase.RuneMaxTier.Length - 1)];
			var pool = new List<int>();
			for (int t = 1; t <= max; t++) pool.AddRange(runes[t]);
			return pool.Count == 0 ? ItemID.None : pool[rand.Next(pool.Count)];
		}

		static int Stack(int[] range, UnifiedRandom rand) => rand.Next(range[0], range[1] + 1);

		/// <summary>
		/// Chest contents: healing potions, mana potions, one spell card, 1 to 3 combat buff potions, one weapon (and its ammo)
		/// and an armor piece or an accessory, all from the tier of the boss you are about to fight.
		/// </summary>
		public static void FillChest(Chest chest, int tier, UnifiedRandom rand) {
			if (chest == null) return;
			var items = new List<(int type, int stack)> {
				(HealPotion(tier, rand), Stack(RunDatabase.HealStack, rand)),
				(ManaPotion(tier, rand), Stack(RunDatabase.ManaStack, rand)),
				(Card(tier, rand), 1),
			};
			LootTier t = RunDatabase.Tiers[tier];
			int buffs = rand.Next(t.BuffMin, t.BuffMax + 1);
			for (int i = 0; i < buffs; i++) items.Add((BuffPotion(tier, rand), Stack(RunDatabase.BuffStack, rand)));
			int weapon = Weapon(tier, rand);
			items.Add((weapon, 1));
			int ammoType = weapon > 0 ? AmmoFor(weapon, tier, rand) : 0;
			if (ammoType > 0) items.Add((ammoType, Stack(RunDatabase.AmmoStack, rand)));
			items.Add((ArmorOrAccessory(tier, rand), 1));
			// Max life and mana only come from chests in a run (no world to dig crystals out of).
			items.Add((tier >= RunDatabase.ChestLifeFruitFromTier ? ItemID.LifeFruit : ItemID.LifeCrystal, RunDatabase.ChestLifeCrystals));
			items.Add((ItemID.ManaCrystal, RunDatabase.ChestManaCrystals));

			int slot = 0;
			foreach (var (type, stack) in items) {
				if (type <= 0 || slot >= Chest.maxItems) continue;
				Item item = new Item(type);
				item.stack = Math.Min(stack, item.maxStack);
				if (item.maxStack == 1) item.Prefix(-1);
				chest.item[slot++] = item;
			}
			for (; slot < Chest.maxItems; slot++) chest.item[slot] = new Item();
		}

		static int Price(int type, int tier) {
			Item sample = ContentSamples.ItemsByType[type];
			int floor = (int)(RunDatabase.MinGoldPerTier[Math.Clamp(tier, 0, RunDatabase.MinGoldPerTier.Length - 1)] * Item.gold);
			return (int)(Math.Max(sample.value, floor) * RunDatabase.Tiers[tier].ShopPrice);
		}

		/// <summary>The Wandering Peddler's stock for one depth. Everything is sold once, except ammo for the weapons on sale.</summary>
		public static List<ShopEntry> RollShop(int tier, UnifiedRandom rand) {
			var stock = new List<ShopEntry>();
			void Add(int type, bool once = true, int price = -1) {
				if (type <= 0) return;
				stock.Add(new ShopEntry { Type = type, Price = price >= 0 ? price : Price(type, tier), Once = once });
			}
			for (int i = 0; i < RunDatabase.ShopWeapons; i++) {
				int w = Weapon(tier, rand);
				Add(w);
				int a = w > 0 ? AmmoFor(w, tier, rand) : 0;
				if (a > 0 && stock.All(e => e.Type != a)) Add(a, false, Math.Max(1, ContentSamples.ItemsByType[a].value));
			}
			for (int i = 0; i < RunDatabase.ShopArmorOrAccessory; i++) Add(ArmorOrAccessory(tier, rand));
			for (int i = 0; i < RunDatabase.ShopCards; i++) Add(Card(tier, rand));
			for (int i = 0; i < RunDatabase.ShopPotions; i++) {
				int roll = rand.Next(3);
				int p = roll == 0 ? HealPotion(tier, rand) : roll == 1 ? ManaPotion(tier, rand) : BuffPotion(tier, rand);
				Add(p, true, Math.Max(ContentSamples.ItemsByType[p].value * 2, Item.silver * 50));
			}
			for (int i = 0; i < RunDatabase.ShopRunes; i++) {
				int r = RuneFor(tier, rand);
				if (r <= 0 || stock.Exists(e => e.Type == r)) continue;
				int rt = Math.Clamp(((Rune)ContentSamples.ItemsByType[r].ModItem).Tier, 1, 5);
				Add(r, true, (int)(RunDatabase.RuneGold[rt - 1] * Item.gold * RunDatabase.Tiers[tier].ShopPrice));
			}
			// The chisel lets you swap runes; always for sale, never sold out.
			Add(ModContent.ItemType<Content.Items.Runes.RunebreakerChisel>(), false, RunDatabase.ChiselSilver * Item.silver);
			if (rand.NextFloat() < RunDatabase.EmpowermentChance) {
				int e = Empowerment(tier, rand);
				if (e > 0) {
					int cost = Math.Clamp(((Empowerment)ContentSamples.ItemsByType[e].ModItem).Cost, 1, 3);
					Add(e, true, (RunDatabase.EmpowermentGold[cost - 1] + RunDatabase.EmpowermentGoldPerTier * tier) * Item.gold);
				}
			}
			return stock;
		}
	}
}
