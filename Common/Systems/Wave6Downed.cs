using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NotOriginal.Common.Systems
{
	/// <summary>Defeated flags for the ten wave 6 bosses.</summary>
	public class Wave6Downed : ModSystem
	{
		public static bool[] downed = new bool[(int)W6Boss.Count];

		public static bool Downed(W6Boss boss) => downed[(int)boss];

		public static void Mark(W6Boss boss) => NPC.SetEventFlagCleared(ref downed[(int)boss], -1);

		public override void ClearWorld() => Array.Clear(downed);

		public override void SaveWorldData(TagCompound tag) {
			List<string> names = new List<string>();
			for (int i = 0; i < downed.Length; i++) {
				if (downed[i]) {
					names.Add(((W6Boss)i).ToString());
				}
			}
			tag["w6downed"] = names;
		}

		public override void LoadWorldData(TagCompound tag) {
			Array.Clear(downed);
			foreach (string name in tag.GetList<string>("w6downed")) {
				if (Enum.TryParse(name, out W6Boss boss) && boss < W6Boss.Count) {
					downed[(int)boss] = true;
				}
			}
		}

		public override void NetSend(BinaryWriter writer) {
			BitsByte a = new BitsByte();
			BitsByte b = new BitsByte();
			for (int i = 0; i < downed.Length; i++) {
				if (i < 8) {
					a[i] = downed[i];
				}
				else {
					b[i - 8] = downed[i];
				}
			}
			writer.Write(a);
			writer.Write(b);
		}

		public override void NetReceive(BinaryReader reader) {
			BitsByte a = reader.ReadByte();
			BitsByte b = reader.ReadByte();
			for (int i = 0; i < downed.Length; i++) {
				downed[i] = i < 8 ? a[i] : b[i - 8];
			}
		}
	}
}
