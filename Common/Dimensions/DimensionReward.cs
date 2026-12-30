using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using NotOriginal.Common.Roguelike;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>Three items of this mod to choose one from, as strong as the world is far, leaning towards what you already fight with.</summary>
	public static class DimensionReward
	{
		/// <summary>The loot tier of the Roguelike Run that fits this world.</summary>
		public static int Tier => NPC.downedMoonlord ? 9 : NPC.downedAncientCultist ? 8 : NPC.downedGolemBoss ? 7 : NPC.downedPlantBoss ? 6 : NPC.downedMechBossAny ? 5 : Main.hardMode ? 4 : NPC.downedBoss3 ? 3 : 2;

		static readonly DamageClass[] classes = { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon };

		/// <summary>The class of the strongest weapon on the hotbar.</summary>
		static DamageClass Favorite(Player p) {
			Item best = null;
			for (int i = 0; i < 10; i++) {
				Item item = p.inventory[i];
				if (!item.IsAir && item.damage > 0 && item.pick == 0 && item.axe == 0 && item.hammer == 0 && item.ammo == 0 && (best == null || item.damage > best.damage)) best = item;
			}
			return best == null ? null : Array.Find(classes, c => best.CountsAsClass(c));
		}

		public static int[] Roll(Player p, UnifiedRandom rand) {
			int tier = Tier;
			DamageClass like = Favorite(p);
			List<int> picks = new();
			int Find(Func<int> roll, Func<Item, bool> fits) {
				int second = 0;
				for (int i = 0; i < 300; i++) {
					int type = roll();
					if (type <= 0 || ModContent.GetModItem(type)?.Mod is not NotOriginal || picks.Contains(type)) continue;
					second = type;
					if (!p.HasItemInAnyInventory(type) && fits(ContentSamples.ItemsByType[type])) return type;
				}
				return second;
			}
			picks.Add(Find(() => RunLoot.Weapon(tier, rand), i => like == null || i.CountsAsClass(like)));
			picks.Add(Find(() => RunLoot.ArmorOrAccessory(tier, rand), i => i.accessory));
			picks.Add(rand.Next(3) switch {
				0 => Find(() => RunLoot.RuneFor(tier, rand), _ => true),
				1 => Find(() => RunLoot.Empowerment(tier, rand), _ => true),
				_ => Find(() => RunLoot.Card(tier, rand), _ => true),
			});
			return picks.ToArray();
		}
	}
}
