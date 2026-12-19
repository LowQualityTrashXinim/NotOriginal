using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Line bosses always drop their line item, in every mode (not only in the bag): a key for the next boss, or the
	/// line's core from the last boss (two cores; Tick and Tock drop one each).
	/// </summary>
	public class LineDrops : GlobalNPC
	{
		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) {
			for (int k = 0; k < (int)Key.Count; k++) {
				Key key = (Key)k;
				if (System.Array.IndexOf(ProgressionKeys.Drops(key), npc.type) < 0) {
					continue;
				}
				int item = ProgressionLines.DropOf(key, out Line line, out int stage);
				if (item < 0) {
					return;
				}
				bool core = item == ProgressionLines.Core(line);
				int count = core ? (key == Key.Clockwork ? 1 : 2) : 1;
				npcLoot.Add(ItemDropRule.Common(item, 1, count, count));
				return;
			}
		}
	}
}
