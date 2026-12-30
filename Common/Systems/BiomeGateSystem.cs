using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.Configs;

namespace NotOriginal.Common.Systems
{
	/// <summary>Biomes that reject the player until the boss holding their key is beaten.</summary>
	public enum Gate
	{
		Evil, Underworld, UndergroundDesert, UndergroundJungle, UndergroundHallow, UndergroundEvil, UndergroundSnow, Temple, Pillars, Count
	}

	/// <summary>
	/// Which gates are open in this world. A gate opens when its boss is defeated. Worlds that were already past a gate
	/// when they were first loaded with gates (judged by vanilla progress) keep it open, so old saves aren't locked out.
	/// </summary>
	public class BiomeGateSystem : ModSystem
	{
		public static bool[] legacyOpen = new bool[(int)Gate.Count];
		public static bool checkedLegacy;

		public static Key KeyOf(Gate gate) => gate switch {
			Gate.Evil => Key.Rootwarden,
			Gate.Underworld => Key.Burrowmother,
			Gate.UndergroundDesert => Key.Matriarch,
			Gate.UndergroundJungle => Key.Lanternkeeper,
			Gate.UndergroundHallow => Key.Refractor,
			Gate.UndergroundEvil => Key.Mirrin,
			Gate.UndergroundSnow => Key.Rimeheart,
			Gate.Temple => Key.Heartbloom,
			Gate.Pillars => Key.Herald,
			_ => throw new ArgumentOutOfRangeException(nameof(gate))
		};

		static bool Below(Player p) => p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight;

		/// <summary>Whether the player stands in the gate's biome.</summary>
		public static bool InZone(Gate gate, Player p) => gate switch {
			Gate.Evil => p.ZoneCorrupt || p.ZoneCrimson,
			Gate.Underworld => p.ZoneUnderworldHeight,
			Gate.UndergroundDesert => p.ZoneUndergroundDesert,
			Gate.UndergroundJungle => p.ZoneJungle && Below(p),
			Gate.UndergroundHallow => Main.hardMode && p.ZoneHallow && Below(p),
			Gate.UndergroundEvil => Main.hardMode && (p.ZoneCorrupt || p.ZoneCrimson) && Below(p),
			Gate.UndergroundSnow => Main.hardMode && p.ZoneSnow && Below(p),
			Gate.Temple => p.ZoneLihzhardTemple,
			Gate.Pillars => p.ZoneTowerSolar || p.ZoneTowerVortex || p.ZoneTowerNebula || p.ZoneTowerStardust,
			_ => false
		};

		/// <summary>Vanilla progress that shows an existing world already went through the gate.</summary>
		static bool PastAlready(Gate gate) => gate switch {
			Gate.Evil => NPC.downedBoss2 || Main.hardMode,
			Gate.Underworld => Main.hardMode,
			Gate.UndergroundDesert => NPC.downedBoss3 || Main.hardMode,
			Gate.UndergroundJungle => NPC.downedQueenBee || NPC.downedBoss3 || Main.hardMode,
			Gate.UndergroundHallow or Gate.UndergroundEvil or Gate.UndergroundSnow => NPC.downedMechBossAny,
			Gate.Temple => NPC.downedGolemBoss,
			Gate.Pillars => NPC.downedAncientCultist,
			_ => false
		};

		public static bool Open(Gate gate) => ProgressionKeys.Downed(KeyOf(gate)) || legacyOpen[(int)gate];

		/// <summary>The first closed gate whose biome the player is in, or null.</summary>
		public static Gate? ClosedGateAt(Player p) {
			// Gates belong to the real world: the Mirage Hall counts as Underground Desert, which only opens once she is beaten.
			if (!ProgressionConfig.Instance.BiomeGates || Roguelike.RunSystem.Active || SubworldLibrary.SubworldSystem.AnyActive()) {
				return null;
			}
			for (int i = 0; i < (int)Gate.Count; i++) {
				Gate gate = (Gate)i;
				if (!Open(gate) && InZone(gate, p)) {
					return gate;
				}
			}
			return null;
		}

		public override void ClearWorld() {
			Array.Clear(legacyOpen);
			checkedLegacy = false;
		}

		// Runs on the first world tick, after the save is loaded (OnWorldLoad comes before LoadWorldData).
		public override void PostUpdateWorld() {
			if (checkedLegacy) {
				return;
			}
			for (int i = 0; i < (int)Gate.Count; i++) {
				legacyOpen[i] = PastAlready((Gate)i);
			}
			checkedLegacy = true;
			if (Main.netMode == NetmodeID.Server) {
				NetMessage.SendData(MessageID.WorldData);
			}
		}

		public override void SaveWorldData(TagCompound tag) {
			tag["gatesChecked"] = checkedLegacy;
			List<string> open = new List<string>();
			for (int i = 0; i < legacyOpen.Length; i++) {
				if (legacyOpen[i]) {
					open.Add(((Gate)i).ToString());
				}
			}
			tag["gatesLegacyOpen"] = open;
		}

		public override void LoadWorldData(TagCompound tag) {
			checkedLegacy = tag.GetBool("gatesChecked");
			Array.Clear(legacyOpen);
			foreach (string name in tag.GetList<string>("gatesLegacyOpen")) {
				if (Enum.TryParse(name, out Gate gate) && gate < Gate.Count) {
					legacyOpen[(int)gate] = true;
				}
			}
		}

		public override void NetSend(BinaryWriter writer) {
			BitsByte a = new BitsByte();
			for (int i = 0; i < 8; i++) {
				a[i] = legacyOpen[i];
			}
			writer.Write(a);
			writer.Write(legacyOpen[8]);
		}

		public override void NetReceive(BinaryReader reader) {
			BitsByte a = reader.ReadByte();
			for (int i = 0; i < 8; i++) {
				legacyOpen[i] = a[i];
			}
			legacyOpen[8] = reader.ReadBoolean();
		}
	}
}
