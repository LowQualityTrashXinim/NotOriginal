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

		public override void ClearWorld() {
			downedRootwarden = false;
			downedMimesis = false;
		}

		public override void SaveWorldData(TagCompound tag) {
			if (downedRootwarden) {
				tag["downedRootwarden"] = true;
			}
			if (downedMimesis) {
				tag["downedMimesis"] = true;
			}
		}

		public override void LoadWorldData(TagCompound tag) {
			downedRootwarden = tag.ContainsKey("downedRootwarden");
			downedMimesis = tag.ContainsKey("downedMimesis");
		}

		public override void NetSend(BinaryWriter writer) {
			BitsByte flags = new BitsByte();
			flags[0] = downedRootwarden;
			flags[1] = downedMimesis;
			writer.Write(flags);
		}

		public override void NetReceive(BinaryReader reader) {
			BitsByte flags = reader.ReadByte();
			downedRootwarden = flags[0];
			downedMimesis = flags[1];
		}
	}
}
