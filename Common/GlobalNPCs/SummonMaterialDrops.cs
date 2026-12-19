using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Enemies;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Creatures that live where a key boss is summoned drop the material for its summon item, nudging the player
	/// toward that boss. This mod's own creatures of the area drop it more often than vanilla ones.
	/// </summary>
	public class SummonMaterialDrops : GlobalNPC
	{
		const int ModChance = 5;
		const int VanillaChance = 10;

		static Dictionary<int, (int item, int chance)> drops;

		static void Add(int item, int chance, params int[] npcs) {
			foreach (int n in npcs) {
				drops[n] = (item, chance);
			}
		}

		public override void SetStaticDefaults() {
			drops = new Dictionary<int, (int, int)>();
			Add(ModContent.ItemType<Rootknot>(), ModChance, ModContent.NPCType<MossbackBeetle>(), ModContent.NPCType<SaplingSprite>());
			Add(ModContent.ItemType<BurrowTuft>(), ModChance, ModContent.NPCType<Burrowling>(), ModContent.NPCType<CobbleCrawler>());
			Add(ModContent.ItemType<BurrowTuft>(), VanillaChance, NPCID.GiantWormHead);
			Add(ItemID.AntlionMandible, 4, ModContent.NPCType<MirageJackal>(), ModContent.NPCType<DuneSkipper>());
			Add(ModContent.ItemType<WispCinder>(), ModChance, ModContent.NPCType<LampWisp>(), ModContent.NPCType<Candlewick>());
			Add(ModContent.ItemType<PrismMote>(), ModChance, ModContent.NPCType<PrismMoth>());
			Add(ModContent.ItemType<PrismMote>(), VanillaChance, NPCID.Pixie, NPCID.Unicorn);
			Add(ModContent.ItemType<TarnishedCrest>(), ModChance, ModContent.NPCType<EchoKnight>(), ModContent.NPCType<EchoArcher>());
			Add(ModContent.ItemType<RimeSplinter>(), ModChance, ModContent.NPCType<FrostRevenant>(), ModContent.NPCType<RimeElemental>());
			Add(ModContent.ItemType<RimeSplinter>(), VanillaChance, NPCID.Wolf);
			Add(ModContent.ItemType<WitheredPetal>(), ModChance, ModContent.NPCType<BloomMantis>(), ModContent.NPCType<PollenDrifter>());
			Add(ModContent.ItemType<WitheredPetal>(), VanillaChance, NPCID.Derpling);
			Add(ModContent.ItemType<Starshard>(), ModChance, ModContent.NPCType<StarHound>());
			Add(ModContent.ItemType<Starshard>(), 2, NPCID.WyvernHead);
		}

		public override void Unload() => drops = null;

		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) {
			if (drops != null && drops.TryGetValue(npc.type, out var d)) {
				npcLoot.Add(ItemDropRule.Common(d.item, d.chance, 1, 2));
			}
		}
	}
}
