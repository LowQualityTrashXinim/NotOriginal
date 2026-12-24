using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Content.Items.SpellCards;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Where spell cards come from: a packet from every boss (100%, once per boss kill, last segment for worms) and from
	/// ordinary enemies (1%), and a card in 30% of the world's chests at world generation. Also counts days for the
	/// Copyist's rotating stock.
	/// </summary>
	public class SpellCardLoot : GlobalNPC
	{
		public override void ModifyGlobalLoot(GlobalLoot globalLoot) {
			globalLoot.Add(ItemDropRule.ByCondition(new Conditions.LegacyHack_IsABoss(), ModContent.ItemType<SpellCardPacket>()));
			globalLoot.Add(ItemDropRule.ByCondition(new EnemyCondition(), ModContent.ItemType<SpellCardPacket>(), 100));
			// Every boss drops an Empowerment Orb.
			globalLoot.Add(ItemDropRule.ByCondition(new Conditions.LegacyHack_IsABoss(), ModContent.ItemType<Content.Items.Empowerments.EmpowermentOrb>()));
			// Collector's Binder (3x as likely) and Archivist's Binder (an extra packet from bosses).
			globalLoot.Add(ItemDropRule.ByCondition(new GearDropCondition(Content.Items.SpellCards.Gear.Gear.CollectorsBinder, false), ModContent.ItemType<SpellCardPacket>(), 50));
			globalLoot.Add(ItemDropRule.ByCondition(new GearDropCondition(Content.Items.SpellCards.Gear.Gear.ArchivistsBinder, true), ModContent.ItemType<SpellCardPacket>()));
		}

		/// <summary>An ordinary enemy: hostile, not a boss or worm-boss segment, not a critter, not from a statue.</summary>
		public class EnemyCondition : IItemDropRuleCondition
		{
			public bool CanDrop(DropAttemptInfo info) {
				NPC n = info.npc;
				return !n.boss && !n.friendly && !n.townNPC && n.lifeMax > 5 && n.damage > 0 && !n.SpawnedFromStatue && n.catchItem == 0
					&& n.type != NPCID.EaterofWorldsHead && n.type != NPCID.EaterofWorldsBody && n.type != NPCID.EaterofWorldsTail
					&& !NPCID.Sets.CountsAsCritter[n.type];
			}

			public bool CanShowItemDropInUI() => true;
			public string GetConditionDescription() => Language.GetTextValue("Mods.NotOriginal.Misc.CardEnemyDrop");
		}
	}

	public class SpellCardWorld : ModSystem
	{
		/// <summary>Days passed in this world, for the Copyist's stock.</summary>
		public static int Day;
		bool wasDay;

		public override void OnWorldLoad() {
			Day = 0;
			wasDay = Main.dayTime;
		}

		public override void SaveWorldData(TagCompound tag) => tag["cardDay"] = Day;

		public override void LoadWorldData(TagCompound tag) => Day = tag.GetInt("cardDay");

		public override void PostUpdateTime() {
			if (Main.dayTime && !wasDay) {
				Day++;
			}
			wasDay = Main.dayTime;
		}

		public override void PostWorldGen() {
			if (Roguelike.RunSystem.Active) return; // run chests are filled by the run itself
			for (int i = 0; i < Main.maxChests; i++) {
				Chest chest = Main.chest[i];
				if (chest == null || !WorldGen.genRand.NextBool(10, 33)) {
					continue;
				}
				int tile = Main.tile[chest.x, chest.y].TileType;
				if (tile != TileID.Containers && tile != TileID.Containers2) {
					continue;
				}
				for (int s = 0; s < Chest.maxItems; s++) {
					if (chest.item[s] == null || chest.item[s].IsAir) {
						chest.item[s] = new Item();
						chest.item[s].SetDefaults(SpellCardLoader.Random(WorldGen.genRand).ItemType);
						break;
					}
				}
			}
		}
	}
}
