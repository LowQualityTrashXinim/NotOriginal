using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Common.EchoWell
{
	/// <summary>Once per boss fight: of a pair, only the last one standing counts.</summary>
	public class BossFightWon : IItemDropRuleCondition
	{
		static readonly Conditions.LegacyHack_IsABoss Boss = new();

		public bool CanDrop(DropAttemptInfo info) {
			if (!Boss.CanDrop(info)) return false;
			return info.npc.type switch {
				NPCID.Retinazer => !NPC.AnyNPCs(NPCID.Spazmatism),
				NPCID.Spazmatism => !NPC.AnyNPCs(NPCID.Retinazer),
				_ => info.npc.ModNPC is not ClockworkBase || !PartnerLeft(info.npc),
			};
		}

		static bool PartnerLeft(NPC npc) {
			foreach (NPC o in Main.ActiveNPCs) if (o.whoAmI != npc.whoAmI && o.ModNPC is ClockworkBase) return true;
			return false;
		}

		public bool CanShowItemDropInUI() => true;
		public string GetConditionDescription() => null;
	}

	/// <summary>Every boss drops 1 to 3 Primal Gems.</summary>
	public class PrimalGemDrops : GlobalNPC
	{
		public override void ModifyGlobalLoot(GlobalLoot globalLoot) =>
			globalLoot.Add(ItemDropRule.ByCondition(new BossFightWon(), ModContent.ItemType<PrimalGem>(), 1, 1, 3));
	}
}
