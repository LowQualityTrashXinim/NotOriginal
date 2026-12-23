using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Tiles;

namespace NotOriginal
{
	public class NotOriginal : Mod
	{
		internal enum MessageType : byte
		{
			SpawnMimesisAtAltar,
			TrialsSync,
		}

		public override void HandlePacket(BinaryReader reader, int whoAmI) {
			MessageType type = (MessageType)reader.ReadByte();
			switch (type) {
				case MessageType.SpawnMimesisAtAltar:
					// Client asked the server to summon Mimesis at an altar position.
					int x = reader.ReadInt32();
					int y = reader.ReadInt32();
					int player = reader.ReadByte();
					if (Main.netMode == NetmodeID.Server) {
						AltarOfReflection.SpawnMimesis(x, y, player);
					}
					break;
				case MessageType.TrialsSync: {
					// A player switched the Trials (elite enemies) on or off.
					int who = reader.ReadByte();
					bool on = reader.ReadBoolean();
					Main.player[who].GetModPlayer<Common.Players.TrialsPlayer>().on = on;
					if (Main.netMode == NetmodeID.Server) {
						ModPacket packet = GetPacket();
						packet.Write((byte)MessageType.TrialsSync);
						packet.Write((byte)who);
						packet.Write(on);
						packet.Send(-1, whoAmI);
					}
					break;
				}
			}
		}
	}
}
