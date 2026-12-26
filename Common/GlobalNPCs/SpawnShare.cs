using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Keeps this mod's enemies mixed in with vanilla spawns instead of replacing them. Every enemy has its own small
	/// spawn weight, but the late game has dozens of them in one place, so together they are held to MaxShare of spawns.
	/// They're all scaled by the same amount, so rare ones stay as rare next to the others.
	/// Roguelike runs build their own pool (RunNPC) and aren't affected.
	/// </summary>
	public class SpawnShare : GlobalNPC
	{
		/// <summary>The most of all spawns (0 to 1) this mod's enemies can take from the vanilla ones.</summary>
		public const float MaxShare = 0.4f;

		public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
			if (Roguelike.RunSystem.Active) return;
			// Key 0 is every vanilla spawn. Without it (another mod cleared it) there's nothing to share with.
			if (!pool.TryGetValue(0, out float vanilla) || vanilla <= 0f) return;
			List<int> ours = pool.Keys.Where(t => t > 0 && ModContent.GetModNPC(t) is W6Enemy).ToList();
			float total = ours.Sum(t => pool[t]);
			float most = vanilla * MaxShare / (1f - MaxShare);
			if (total <= most) return;
			foreach (int t in ours) pool[t] *= most / total;
		}
	}
}
