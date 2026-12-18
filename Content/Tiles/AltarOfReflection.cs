using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using NotOriginal;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.NPCs.Mimesis;

namespace NotOriginal.Content.Tiles
{
	/// <summary>
	/// 3x2 altar. At night, after the Moon Lord, right-clicking it with a Mirror Sigil in your inventory summons Mimesis.
	/// </summary>
	public class AltarOfReflection : ModTile
	{
		public static LocalizedText NeedNightText { get; private set; }
		public static LocalizedText NeedMoonLordText { get; private set; }
		public static LocalizedText NeedSigilText { get; private set; }

		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileLighted[Type] = true;
			TileID.Sets.HasOutlines[Type] = false;
			TileID.Sets.DisableSmartCursor[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(170, 180, 220), CreateMapEntryName());
			DustType = DustID.Glass;

			NeedNightText = Mod.GetLocalization("Tiles.AltarOfReflection.NeedNight");
			NeedMoonLordText = Mod.GetLocalization("Tiles.AltarOfReflection.NeedMoonLord");
			NeedSigilText = Mod.GetLocalization("Tiles.AltarOfReflection.NeedSigil");
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 2f);
			r = 0.35f * pulse;
			g = 0.38f * pulse;
			b = 0.6f * pulse;
		}

		public override void MouseOver(int i, int j) {
			Player player = Main.LocalPlayer;
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconID = ModContent.ItemType<MirrorSigil>();
		}

		public override bool RightClick(int i, int j) {
			Player player = Main.LocalPlayer;
			if (NPC.AnyNPCs(ModContent.NPCType<Mimesis>())) {
				return false;
			}
			if (!NPC.downedMoonlord) {
				Main.NewText(NeedMoonLordText.Value, 170, 180, 230);
				return true;
			}
			if (Main.dayTime) {
				Main.NewText(NeedNightText.Value, 170, 180, 230);
				return true;
			}
			int sigil = ModContent.ItemType<MirrorSigil>();
			if (!player.HasItem(sigil)) {
				Main.NewText(NeedSigilText.Value, 170, 180, 230);
				return true;
			}

			player.ConsumeItem(sigil);
			Tile tile = Main.tile[i, j];
			int left = i - tile.TileFrameX % 54 / 18;
			int top = j - tile.TileFrameY % 36 / 18;
			SoundEngine.PlaySound(SoundID.Shatter, new Vector2(left * 16 + 24, top * 16));

			if (Main.netMode == NetmodeID.SinglePlayer) {
				SpawnMimesis(left, top, player.whoAmI);
			}
			else {
				ModPacket packet = Mod.GetPacket();
				packet.Write((byte)NotOriginal.MessageType.SpawnMimesisAtAltar);
				packet.Write(left);
				packet.Write(top);
				packet.Write((byte)player.whoAmI);
				packet.Send();
			}
			return true;
		}

		/// <summary>Server / single player only. Spawns Mimesis above the altar whose top-left tile is (left, top).</summary>
		public static void SpawnMimesis(int left, int top, int playerIndex) {
			int type = ModContent.NPCType<Mimesis>();
			if (NPC.AnyNPCs(type)) {
				return;
			}
			Vector2 spawn = new Vector2(left * 16 + 24, top * 16 - 260);
			int index = NPC.NewNPC(new EntitySource_BossSpawn(Main.player[playerIndex]), (int)spawn.X, (int)spawn.Y, type, 0, 0f, 0f, 0f, 0f, playerIndex);
			if (index >= Main.maxNPCs) {
				return;
			}
			NPC npc = Main.npc[index];
			npc.target = playerIndex;
			if (Main.netMode == NetmodeID.SinglePlayer) {
				Main.NewText(Language.GetTextValue("Announcement.HasAwoken", npc.TypeName), 175, 75, 255);
			}
			else {
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", npc.GetTypeNetName()), new Color(175, 75, 255));
				NetMessage.SendData(MessageID.SyncNPC, number: index);
			}
		}
	}
}
