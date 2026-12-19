using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Content.Items.Lines;

namespace NotOriginal.Common.Systems
{
	/// <summary>The three optional progression lines.</summary>
	public enum Line { Resonant, Recorded, Wild, Count }

	/// <summary>
	/// The optional progression lines. Each line is a chain of bosses: every boss but the last drops a key item, and the
	/// next boss's summon can only be crafted with that key in your inventory (it isn't used up). The last boss of a line
	/// needs no key, and drops the line's core, which crafts the line's weapons and its Attunement.
	/// </summary>
	public static class ProgressionLines
	{
		public static Key[] Bosses(Line line) => line switch {
			Line.Resonant => new[] { Key.Cinderbell, Key.Cantor, Key.Rimeheart, Key.Clockwork },
			Line.Recorded => new[] { Key.Matriarch, Key.Archivist, Key.Sovereign, Key.Cartographer },
			Line.Wild => new[] { Key.Gloomcap, Key.Colossus, Key.Penumbra },
			_ => Array.Empty<Key>()
		};

		/// <summary>The keys of a line, in order (one fewer than its bosses).</summary>
		public static int[] Keys(Line line) => line switch {
			Line.Resonant => new[] { ModContent.ItemType<EmberTuningFork>(), ModContent.ItemType<DrownedHymnal>(), ModContent.ItemType<FrozenEcho>() },
			Line.Recorded => new[] { ModContent.ItemType<MiragePage>(), ModContent.ItemType<AnnotatedIndex>(), ModContent.ItemType<RoyalSeal>() },
			Line.Wild => new[] { ModContent.ItemType<SporeHeart>(), ModContent.ItemType<MossHeartstone>() },
			_ => Array.Empty<int>()
		};

		public static int Core(Line line) => line switch {
			Line.Resonant => ModContent.ItemType<PerfectPitch>(),
			Line.Recorded => ModContent.ItemType<LastPage>(),
			Line.Wild => ModContent.ItemType<WildHeart>(),
			_ => -1
		};

		/// <summary>The item a boss drops for its line (a key, or the core for the last boss), or -1.</summary>
		public static int DropOf(Key boss, out Line line, out int stage) {
			for (int l = 0; l < (int)Line.Count; l++) {
				Key[] bosses = Bosses((Line)l);
				for (int s = 0; s < bosses.Length; s++) {
					if (bosses[s] == boss) {
						line = (Line)l;
						stage = s;
						return s < bosses.Length - 1 ? Keys(line)[s] : Core(line);
					}
				}
			}
			line = Line.Count;
			stage = -1;
			return -1;
		}

		/// <summary>A recipe condition: the item must be in the crafting player's inventory. It isn't used up.</summary>
		public static Condition Holding(int itemType) => new Condition(
			Language.GetText("Mods.NotOriginal.Progression.Lines.Holding").WithFormatArgs(Lang.GetItemName(itemType)),
			() => Main.LocalPlayer.HasItem(itemType));

		/// <summary>A recipe condition: every key of the line must be in the crafting player's inventory.</summary>
		public static Condition HoldingAllKeys(Line line) => new Condition(
			Language.GetText("Mods.NotOriginal.Progression.Lines.HoldingAll").WithFormatArgs(Language.GetText("Mods.NotOriginal.Progression.Lines." + line + ".Name")),
			() => {
				foreach (int key in Keys(line)) {
					if (!Main.LocalPlayer.HasItem(key)) {
						return false;
					}
				}
				return true;
			});

		/// <summary>Recipe for a line reward: one core and the given extras, with every key of the line held.</summary>
		public static Recipe Reward(ModItem result, Line line, int material, int materialCount) {
			int station = line == Line.Resonant ? TileID.MythrilAnvil : TileID.LunarCraftingStation;
			return result.CreateRecipe()
				.AddIngredient(Core(line))
				.AddIngredient(material, materialCount)
				.AddCondition(HoldingAllKeys(line))
				.AddTile(station);
		}
	}

	/// <summary>
	/// After each line boss falls for the first time, tells the world what comes next in its line (once per world).
	/// </summary>
	public class LineAnnouncements : ModSystem
	{
		static bool[] done = new bool[(int)Key.Count];
		static bool initialized;
		static int ticks;

		public override void ClearWorld() {
			Array.Clear(done);
			initialized = false;
			ticks = 0;
		}

		public override void PostUpdateWorld() {
			if (++ticks < 300 || ticks % 60 != 0) {
				return;
			}
			if (!initialized) {
				// A world from before the lines existed: what's already beaten gets no announcement.
				initialized = true;
				for (int k = 0; k < (int)Key.Count; k++) {
					done[k] = ProgressionKeys.Downed((Key)k);
				}
				return;
			}
			for (int l = 0; l < (int)Line.Count; l++) {
				foreach (Key boss in ProgressionLines.Bosses((Line)l)) {
					if (!done[(int)boss] && ProgressionKeys.Downed(boss)) {
						done[(int)boss] = true;
						BossAnnouncements.Broadcast("Mods.NotOriginal.Progression.Lines.After." + boss, LineColor((Line)l));
					}
				}
			}
		}

		public static Color LineColor(Line line) => line switch {
			Line.Resonant => new Color(255, 170, 90),
			Line.Recorded => new Color(200, 180, 255),
			_ => new Color(140, 230, 120)
		};

		public override void SaveWorldData(TagCompound tag) {
			List<string> names = new List<string>();
			for (int i = 0; i < done.Length; i++) {
				if (done[i]) {
					names.Add(((Key)i).ToString());
				}
			}
			tag["lineAnnounced"] = names;
			tag["lineInit"] = initialized;
		}

		public override void LoadWorldData(TagCompound tag) {
			Array.Clear(done);
			initialized = tag.GetBool("lineInit");
			foreach (string name in tag.GetList<string>("lineAnnounced")) {
				if (Enum.TryParse(name, out Key key) && key < Key.Count) {
					done[(int)key] = true;
				}
			}
		}
	}
}
