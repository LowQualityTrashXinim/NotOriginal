using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Materials for the vanilla bosses that have no material of their own. Outside Expert they drop from the boss;
	/// in Expert and Master they come in the treasure bag. The Lunatic Cultist has no bag, so it always drops its own.
	/// </summary>
	public class VanillaBossMaterials : GlobalNPC
	{
		/// <summary>(material, min, max) for a boss NPC or bag item, or null.</summary>
		public static (int item, int min, int max)? For(int npcType) => npcType switch {
			NPCID.KingSlime => (ModContent.ItemType<CrownedGel>(), 8, 12),
			NPCID.EyeofCthulhu => (ModContent.ItemType<WatchersIris>(), 8, 12),
			NPCID.SkeletronHead => (ModContent.ItemType<CursedMarrow>(), 8, 12),
			NPCID.Deerclops => (ModContent.ItemType<ShadowAntler>(), 8, 12),
			NPCID.WallofFlesh => (ModContent.ItemType<FleshboundSinew>(), 10, 14),
			NPCID.QueenSlimeBoss => (ModContent.ItemType<RoyalGelatin>(), 10, 14),
			NPCID.Plantera => (ModContent.ItemType<BulbPetal>(), 10, 14),
			NPCID.DukeFishron => (ModContent.ItemType<TempestFin>(), 10, 14),
			NPCID.HallowBoss => (ModContent.ItemType<RadiantWingscale>(), 10, 14),
			NPCID.CultistBoss => (ModContent.ItemType<EldritchSigil>(), 18, 22),
			_ => null
		};

		public static int BagOf(int npcType) => npcType switch {
			NPCID.KingSlime => ItemID.KingSlimeBossBag,
			NPCID.EyeofCthulhu => ItemID.EyeOfCthulhuBossBag,
			NPCID.SkeletronHead => ItemID.SkeletronBossBag,
			NPCID.Deerclops => ItemID.DeerclopsBossBag,
			NPCID.WallofFlesh => ItemID.WallOfFleshBossBag,
			NPCID.QueenSlimeBoss => ItemID.QueenSlimeBossBag,
			NPCID.Plantera => ItemID.PlanteraBossBag,
			NPCID.DukeFishron => ItemID.FishronBossBag,
			NPCID.HallowBoss => ItemID.FairyQueenBossBag,
			_ => 0
		};

		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) {
			if (For(npc.type) is not (int item, int min, int max)) {
				return;
			}
			if (BagOf(npc.type) == 0) {
				npcLoot.Add(ItemDropRule.Common(item, 1, min, max));
			}
			else {
				npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), item, 1, min, max));
			}
		}
	}

	/// <summary>Puts the boss materials into the matching vanilla treasure bags.</summary>
	public class VanillaBossBagMaterials : GlobalItem
	{
		public override void ModifyItemLoot(Item item, ItemLoot itemLoot) {
			foreach (int boss in new[] { NPCID.KingSlime, NPCID.EyeofCthulhu, NPCID.SkeletronHead, NPCID.Deerclops, NPCID.WallofFlesh,
				NPCID.QueenSlimeBoss, NPCID.Plantera, NPCID.DukeFishron, NPCID.HallowBoss }) {
				if (VanillaBossMaterials.BagOf(boss) == item.type && VanillaBossMaterials.For(boss) is (int mat, int min, int max)) {
					itemLoot.Add(ItemDropRule.Common(mat, 1, min, max));
				}
			}
		}
	}
}
