using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Roguelike
{
	/// <summary>An NPC by vanilla id, or by this mod's class name (resolved after loading).</summary>
	public readonly struct NpcRef
	{
		public readonly int Vanilla;
		public readonly string ModName;
		public NpcRef(int vanilla, string modName) {
			Vanilla = vanilla;
			ModName = modName;
		}

		/// <summary>The NPC type, or 0 if a mod NPC of that name doesn't exist.</summary>
		public int Type => ModName == null ? Vanilla : (ModContent.TryFind("NotOriginal", ModName, out ModNPC n) ? n.Type : 0);
	}

	public record ThemeDef(string Name, int Block, int Accent, int Grass, int Wall, int PlatformStyle, int TorchStyle, int ChestStyle);

	public class BossDef
	{
		public string Key;
		public NpcRef Npc;
		public NpcRef[] Parts;
		/// <summary>onplayer | center | wof</summary>
		public string Spawn;
		public int Theme;
		/// <summary>any | top | bottom | edge</summary>
		public string Place;
		/// <summary>day | night | any</summary>
		public string Time;
		/// <summary>surface | underground</summary>
		public string Layer;
		public int Tier;
		public int ArenaWidth, ArenaHeight;
		public bool Hardmode;
		/// <summary>Used instead of this entry in crimson worlds.</summary>
		public BossDef Alt;

		public ThemeDef ThemeDef => RunDatabase.Themes[Theme];
		public LootTier LootTier => RunDatabase.Tiers[Tier];

		/// <summary>The boss and its parts: any of these alive means the fight is on.</summary>
		public IEnumerable<int> AllTypes() {
			int t = Npc.Type;
			if (t > 0) yield return t;
			foreach (NpcRef p in Parts) {
				int pt = p.Type;
				if (pt > 0) yield return pt;
			}
		}
	}

	public class EnemySet
	{
		public NpcRef[] Mod, Vanilla, Minibosses;
	}

	public class LootTier
	{
		public int RarityMin, RarityMax;
		public int[] CardWeights;
		/// <summary>Lesser, normal, Greater, Super; used for healing and mana potions.</summary>
		public int[] PotionWeights;
		public int BuffMin, BuffMax;
		public float ShopPrice;
	}

	public record RoomTemplate(string Name, string Kind, int Weight, string[] Rows);

	/// <summary>
	/// The roguelike run database. The data lives in docs/roguelike/*.json and is turned into
	/// RunDatabase.Generated.cs by tools/roguelike_db.py; this half holds the lookups.
	/// </summary>
	public static partial class RunDatabase
	{
		static NpcRef V(int type) => new NpcRef(type, null);
		static NpcRef M(string name) => new NpcRef(0, name);
		/// <summary>This mod's item by class name, or 0.</summary>
		static int MI(string name) => ModContent.TryFind("NotOriginal", name, out ModItem i) ? i.Type : 0;
		static (int item, int minTier)[] buffPotions;

		public static int LastDepth => Bosses.Length - 1;

		/// <summary>The boss of a depth, using the crimson alternative where the world is crimson.</summary>
		public static BossDef BossAt(int depth) {
			BossDef b = Bosses[System.Math.Clamp(depth, 0, LastDepth)];
			return b.Alt != null && WorldGen.crimson ? b.Alt : b;
		}

		public static EnemySet EnemiesAt(int depth) => Enemies.TryGetValue(BossAt(depth).Key, out EnemySet e) ? e : null;

		public static int ThemeIndex(string name) => System.Array.FindIndex(Themes, t => t.Name == name);
	}
}
