using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Roguelike
{
	/// <summary>
	/// Enemies in a run: the depth's own pool (docs/roguelike/enemies.json) with a small miniboss chance, no spawns in the
	/// spawn room, the shop or the boss room, and no bosses except the depth's boss during its fight.
	/// </summary>
	public class RunNPC : GlobalNPC
	{
		static int cachedDepth = -1;
		static bool cachedCrimson;
		static readonly List<int> normal = new(), minis = new();

		static void Resolve() {
			if (cachedDepth == RunSystem.Depth && cachedCrimson == WorldGen.crimson) return;
			cachedDepth = RunSystem.Depth;
			cachedCrimson = WorldGen.crimson;
			normal.Clear();
			minis.Clear();
			EnemySet set = RunDatabase.EnemiesAt(RunSystem.Depth);
			if (set == null) return;
			foreach (NpcRef r in set.Mod.Concat(set.Vanilla)) {
				int t = r.Type;
				if (t > 0 && !normal.Contains(t)) normal.Add(t);
			}
			foreach (NpcRef r in set.Minibosses) {
				int t = r.Type;
				if (t > 0) minis.Add(t);
			}
		}

		public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
			if (!RunSystem.Active) return;
			if (RunSystem.InSafeRoom(player) || RunSystem.InArena(player) || RunSystem.State == RunSystem.BossState.Fighting) {
				maxSpawns = 0;
				return;
			}
			spawnRate = (int)(spawnRate * RunDatabase.SpawnRateMult);
			maxSpawns += RunDatabase.MaxSpawnsBonus;
		}

		public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
			if (!RunSystem.Active) return;
			Resolve();
			pool.Clear();
			if (normal.Count == 0) return;
			foreach (int t in normal) pool[t] = 1f;
			if (minis.Count > 0) {
				float each = RunDatabase.MinibossChance * normal.Count / minis.Count;
				foreach (int t in minis) pool[t] = each;
			}
		}

		public override void OnSpawn(NPC npc, IEntitySource source) {
			if (!RunSystem.Active || Main.netMode == NetmodeID.MultiplayerClient) return;
			bool fighting = RunSystem.State == RunSystem.BossState.Fighting;
			bool strayBoss = npc.boss && !fighting;
			bool wrongVanillaBoss = fighting && npc.boss && npc.type < NPCID.Count && !RunSystem.AllowedBoss(npc.type);
			if (strayBoss || wrongVanillaBoss || npc.type == NPCID.DungeonGuardian) {
				npc.active = false;
				npc.netUpdate = true;
			}
		}

		public override void OnKill(NPC npc) {
			if (RunSystem.Active && RunSystem.Boss.AllTypes().Contains(npc.type)) RunSystem.NoteKill(npc.type);
		}
	}

	/// <summary>The dungeon can't be dug, built on or blown up. Torches can be placed; torches, pots and plants can be broken.</summary>
	public class RunTiles : GlobalTile
	{
		static bool Breakable(int type) => type == TileID.Torches || type == TileID.Pots || Main.tileCut[type];

		public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged) => !RunSystem.Active || Breakable(type);
		public override bool CanExplode(int i, int j, int type) => !RunSystem.Active || Breakable(type);
		public override bool CanPlace(int i, int j, int type) => !RunSystem.Active || type == TileID.Torches;
		public override bool Slope(int i, int j, int type) => !RunSystem.Active;
		public override bool CanReplace(int i, int j, int type, int tileTypeBeingPlaced) => !RunSystem.Active;
	}

	public class RunWalls : GlobalWall
	{
		public override bool CanExplode(int i, int j, int type) => !RunSystem.Active;
		public override void KillWall(int i, int j, int type, ref bool fail) {
			if (RunSystem.Active) fail = true;
		}
		public override bool CanPlace(int i, int j, int type) => !RunSystem.Active;
	}
}
