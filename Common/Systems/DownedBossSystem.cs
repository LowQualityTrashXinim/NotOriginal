using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NotOriginal.Common.Systems
{
	/// <summary>Tracks which of this mod's bosses have been defeated in the current world.</summary>
	public class DownedBossSystem : ModSystem
	{
		public static bool downedRootwarden;
		public static bool downedMimesis;
		public static bool downedGloomcap;
		public static bool downedCantor;
		public static bool downedArchivist;

		public override void ClearWorld() {
			downedRootwarden = false;
			downedMimesis = false;
			downedGloomcap = false;
			downedCantor = false;
			downedArchivist = false;
		}

		public override void SaveWorldData(TagCompound tag) {
			if (downedRootwarden) {
				tag["downedRootwarden"] = true;
			}
			if (downedMimesis) {
				tag["downedMimesis"] = true;
			}
			if (downedGloomcap) {
				tag["downedGloomcap"] = true;
			}
			if (downedCantor) {
				tag["downedCantor"] = true;
			}
			if (downedArchivist) {
				tag["downedArchivist"] = true;
			}
		}

		public override void LoadWorldData(TagCompound tag) {
			downedRootwarden = tag.ContainsKey("downedRootwarden");
			downedMimesis = tag.ContainsKey("downedMimesis");
			downedGloomcap = tag.ContainsKey("downedGloomcap");
			downedCantor = tag.ContainsKey("downedCantor");
			downedArchivist = tag.ContainsKey("downedArchivist");
		}

		public override void NetSend(BinaryWriter writer) {
			BitsByte flags = new BitsByte();
			flags[0] = downedRootwarden;
			flags[1] = downedMimesis;
			flags[2] = downedGloomcap;
			flags[3] = downedCantor;
			flags[4] = downedArchivist;
			writer.Write(flags);
		}

		public override void NetReceive(BinaryReader reader) {
			BitsByte flags = reader.ReadByte();
			downedRootwarden = flags[0];
			downedMimesis = flags[1];
			downedGloomcap = flags[2];
			downedCantor = flags[3];
			downedArchivist = flags[4];
		}
	}
}
