using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Tells the world, once, when a key boss can first be summoned (like vanilla's "You feel an evil presence watching
	/// you"). Bosses already beaten when this is first checked are marked as announced without a message.
	/// </summary>
	public class BossAnnouncements : ModSystem
	{
		public static readonly Color Color = new Color(150, 200, 255);

		/// <summary>The bosses with an abandoned structure (the ones that open gates, plus Gloomcap), and Cinderbell, who starts the Resonant Line.</summary>
		static readonly Key[] Announced = {
			Key.Rootwarden, Key.Burrowmother, Key.Gloomcap, Key.Matriarch, Key.Lanternkeeper, Key.Cinderbell,
			Key.Refractor, Key.Mirrin, Key.Rimeheart, Key.Heartbloom, Key.Herald
		};

		static bool[] done = new bool[(int)Key.Count];
		static int ticks;

		static bool Available(Key key) => key switch {
			Key.Rootwarden => true,
			Key.Burrowmother => NPC.downedSlimeKing,
			Key.Gloomcap => NPC.downedBoss1,
			Key.Matriarch or Key.Lanternkeeper => NPC.downedBoss2,
			Key.Cinderbell => NPC.downedBoss3,
			Key.Refractor or Key.Mirrin or Key.Rimeheart => Main.hardMode,
			Key.Heartbloom => NPC.downedPlantBoss,
			Key.Herald => NPC.downedGolemBoss,
			_ => false
		};

		/// <summary>Shows a localized line to everyone (single player or server).</summary>
		public static void Broadcast(string key, Color color) {
			if (Main.netMode == NetmodeID.SinglePlayer) {
				Main.NewText(Language.GetTextValue(key), color);
			}
			else if (Main.netMode == NetmodeID.Server) {
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
			}
		}

		public override void ClearWorld() {
			Array.Clear(done);
			ticks = 0;
		}

		public override void PostUpdateWorld() {
			// Give a new world a few seconds so the first line isn't lost under the join messages.
			if (++ticks < 300 || ticks % 60 != 0) {
				return;
			}
			foreach (Key key in Announced) {
				if (done[(int)key]) {
					continue;
				}
				if (ProgressionKeys.Downed(key)) {
					done[(int)key] = true;
				}
				else if (Available(key)) {
					done[(int)key] = true;
					Broadcast("Mods.NotOriginal.Progression.Available." + key, Color);
				}
			}
		}

		public override void SaveWorldData(TagCompound tag) {
			List<string> names = new List<string>();
			for (int i = 0; i < done.Length; i++) {
				if (done[i]) {
					names.Add(((Key)i).ToString());
				}
			}
			tag["announced"] = names;
		}

		public override void LoadWorldData(TagCompound tag) {
			Array.Clear(done);
			foreach (string name in tag.GetList<string>("announced")) {
				if (Enum.TryParse(name, out Key key) && key < Key.Count) {
					done[(int)key] = true;
				}
			}
		}
	}
}
