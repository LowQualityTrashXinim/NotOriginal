using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Content.Items.Consumables;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// Whether this character has the Trials on (elite enemies, see <see cref="GlobalNPCs.EliteNPC"/>). Off by default;
	/// switched with the Omen of Trials, which new characters start with. Saved per character.
	/// </summary>
	public class TrialsPlayer : ModPlayer
	{
		public bool on;

		/// <summary>True while any active player in the world has the Trials on.</summary>
		public static bool AnyoneOn {
			get {
				foreach (Player p in Main.ActivePlayers) {
					if (p.GetModPlayer<TrialsPlayer>().on) return true;
				}
				return false;
			}
		}

		public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath) {
			if (mediumCoreDeath) return System.Array.Empty<Item>();
			return new[] { new Item(ModContent.ItemType<OmenOfTrials>()) };
		}

		public override void SaveData(TagCompound tag) {
			if (on) tag["trials"] = true;
		}

		public override void LoadData(TagCompound tag) {
			on = tag.GetBool("trials");
		}

		public override void CopyClientState(ModPlayer targetCopy) => ((TrialsPlayer)targetCopy).on = on;

		public override void SendClientChanges(ModPlayer clientPlayer) {
			if (((TrialsPlayer)clientPlayer).on != on) SyncPlayer(-1, Main.myPlayer, false);
		}

		public override void SyncPlayer(int toWho, int fromWho, bool newPlayer) {
			ModPacket packet = Mod.GetPacket();
			packet.Write((byte)global::NotOriginal.NotOriginal.MessageType.TrialsSync);
			packet.Write((byte)Player.whoAmI);
			packet.Write(on);
			packet.Send(toWho, fromWho);
		}
	}
}
